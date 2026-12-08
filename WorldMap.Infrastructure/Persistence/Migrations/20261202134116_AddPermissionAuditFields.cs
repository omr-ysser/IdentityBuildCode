using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WorldMap.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddPermissionAuditFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "CreatedAtUtc",
                table: "Permissions",
                type: "datetimeoffset",
                nullable: false,
                defaultValue: new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)));

            migrationBuilder.AddColumn<Guid>(
                name: "CreatedByAccountId",
                table: "Permissions",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "UpdatedAtUtc",
                table: "Permissions",
                type: "datetimeoffset",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "UpdatedByAccountId",
                table: "Permissions",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: new Guid("ac15b942-df71-4d2a-ad42-15e875b76813"),
                columns: new[] { "CreatedAtUtc", "CreatedByAccountId", "UpdatedAtUtc", "UpdatedByAccountId" },
                values: new object[] { new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, null });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CreatedAtUtc",
                table: "Permissions");

            migrationBuilder.DropColumn(
                name: "CreatedByAccountId",
                table: "Permissions");

            migrationBuilder.DropColumn(
                name: "UpdatedAtUtc",
                table: "Permissions");

            migrationBuilder.DropColumn(
                name: "UpdatedByAccountId",
                table: "Permissions");
        }
    }
}
