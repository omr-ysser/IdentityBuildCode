namespace WorldMap.Application.Features.Accounts.Commands.UpdateAccount;

public enum UpdateAccountStatus
{
    Updated,
    NotFound,
    Forbidden,
    Conflict
}

public sealed record UpdateAccountResponse(UpdateAccountStatus Status);
