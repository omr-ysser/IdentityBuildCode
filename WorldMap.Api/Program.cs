using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi;
using Serilog;
using WorldMap.Api.Authentication;
using WorldMap.Api.Interceptors;
using WorldMap.Application;
using WorldMap.Application.Abstractions.Persistence;
using WorldMap.Application.Abstractions.Security;
using WorldMap.Infrastructure.Persistence.Seeding;
using WorldMap.Infrastructure.Security;
using WorldMapDbContext = WorldMap.Infrastructure.Persistence.DbContext;

const string SeedArgument = "--seed";

var seedRequested = args.Contains(SeedArgument, StringComparer.Ordinal);

var hostArgs = args
    .Where(arg => !string.Equals(arg, SeedArgument, StringComparison.Ordinal))
    .ToArray();

var builder = WebApplication.CreateBuilder(hostArgs);
var isDevelopment = builder.Environment.IsDevelopment();

var connectionString = builder.Configuration.GetConnectionString("WorldMap")
    ?? throw new InvalidOperationException(
        "Connection string 'WorldMap' is missing from configuration.");

builder.Services.AddSerilog((_, logger) =>
{
    logger
        .ReadFrom.Configuration(builder.Configuration)
        .Enrich.FromLogContext()
        .Enrich.WithProperty("Application", "WorldMap.Api")
        .Enrich.WithProperty("Environment", builder.Environment.EnvironmentName)
        .WriteTo.Console();

    var seqUrl = builder.Configuration["Seq:ServerUrl"];

    if (!string.IsNullOrWhiteSpace(seqUrl))
    {
        logger.WriteTo.Seq(
            seqUrl,
            apiKey: builder.Configuration["Seq:ApiKey"]);
    }
});

builder.Services.AddControllers();

builder.Services.AddOpenApi(options =>
{
    const string bearerScheme = "Bearer";

    options.AddDocumentTransformer((document, _, _) =>
    {
        var tagComparer = Comparer<OpenApiTag>.Create((left, right) =>
        {
            var leftName = left?.Name;
            var rightName = right?.Name;

            var order = GetSwaggerTagOrder(leftName)
                .CompareTo(GetSwaggerTagOrder(rightName));

            return order != 0
                ? order
                : StringComparer.Ordinal.Compare(leftName, rightName);
        });

        var tags = new SortedSet<OpenApiTag>(tagComparer);

        if (document.Tags is { } existingTags)
        {
            tags.UnionWith(existingTags);
        }

        tags.Add(new OpenApiTag { Name = "Auth" });
        tags.Add(new OpenApiTag { Name = "Accounts" });
        document.Tags = tags;

        document.Components ??= new OpenApiComponents();
        document.Components.SecuritySchemes ??=
            new Dictionary<string, IOpenApiSecurityScheme>();

        document.Components.SecuritySchemes[bearerScheme] =
            new OpenApiSecurityScheme
            {
                Type = SecuritySchemeType.Http,
                Scheme = "bearer",
                BearerFormat = "JWT"
            };

        return Task.CompletedTask;
    });

    options.AddOperationTransformer((operation, context, _) =>
    {
        var metadata = context.Description.ActionDescriptor.EndpointMetadata;

        if (metadata.OfType<IAllowAnonymous>().Any() ||
            !metadata.OfType<IAuthorizeData>().Any())
        {
            return Task.CompletedTask;
        }

        operation.Security ??= [];
        operation.Security.Add(new OpenApiSecurityRequirement
        {
            [new OpenApiSecuritySchemeReference(
                bearerScheme, context.Document)] = []
        });

        return Task.CompletedTask;
    });
});

builder.Services.AddApplication();

builder.Services.AddHttpContextAccessor();
builder.Services.AddSingleton<TimeProvider>(TimeProvider.System);
builder.Services.AddScoped<AuditableInterceptor>();

builder.Services.AddDbContext<WorldMapDbContext>((services, options) =>
{
    options.UseSqlServer(connectionString);
    options.AddInterceptors(
        services.GetRequiredService<AuditableInterceptor>());
});

builder.Services.AddScoped<IAppDbContext>(services =>
    services.GetRequiredService<WorldMapDbContext>());

builder.Services.AddSingleton<IPasswordHasher, PasswordHasher>();
builder.Services.AddScoped<AuthDataSeeder>();

builder.Services.AddWorldMapSessions(builder.Configuration);

var emailChange = builder.Configuration.GetSection("EmailChange");
string? pickupDirectory = null;

if (isDevelopment)
{
    pickupDirectory = emailChange["PickupDirectory"];

    if (string.IsNullOrWhiteSpace(pickupDirectory))
    {
        pickupDirectory = @"C:\Temp\WorldMap-Mail";
    }
}

builder.Services.AddSingleton(new EmailChangeMailSettings(
    From: emailChange["From"] ?? "no-reply@worldmap.test",
    Host: emailChange["Host"],
    Port: emailChange.GetValue("Port", 587),
    Username: emailChange["Username"],
    Password: emailChange["Password"],
    PickupDirectory: pickupDirectory));

builder.Services.AddScoped<IEmailChangeSender, SmtpEmailChangeSender>();

await using var app = builder.Build();

app.Logger.LogInformation(
    "Email delivery: Environment={Environment}, PickupDirectory={PickupDirectory}",
    app.Environment.EnvironmentName,
    pickupDirectory ?? "(not set)");

if (isDevelopment || seedRequested)
{
    await using var scope = app.Services.CreateAsyncScope();

    if (isDevelopment)
    {
        var db = scope.ServiceProvider.GetRequiredService<WorldMapDbContext>();

        app.Logger.LogInformation("Applying pending database migrations.");
        await db.Database.MigrateAsync();
    }

    var accountSettings = app.Configuration
        .GetSection("Seed:DevelopmentAccounts");

    IReadOnlyCollection<DevelopmentAccountSeed>? developmentAccounts = null;

    if (isDevelopment && accountSettings.GetValue<bool>("Enabled"))
    {
        developmentAccounts = accountSettings
            .GetSection("ByRole")
            .GetChildren()
            .Select(role => new DevelopmentAccountSeed(
                role.Key,
                role["Email"],
                role["Password"]))
            .ToArray();
    }

    var seeder = scope.ServiceProvider.GetRequiredService<AuthDataSeeder>();
    var savedEntries = await seeder.SeedAsync(developmentAccounts);

    app.Logger.LogInformation(
        "Auth seeding completed. {SavedEntries} entries saved.",
        savedEntries);
}

if (seedRequested)
{
    return;
}

app.UseSerilogRequestLogging();
app.UseHttpsRedirection();

if (isDevelopment)
{
    app.MapOpenApi();

    app.UseSwaggerUi(options =>
    {
        options.Path = "/swagger";
        options.DocumentPath = "/openapi/v1.json";
        options.TagsSorter = "none";
    });
}

app.UseRouting();
app.UseRateLimiter();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

await app.RunAsync();

static int GetSwaggerTagOrder(string? name) => name switch
{
    "Auth" => 0,
    "Accounts" => 1,
    _ => 2
};