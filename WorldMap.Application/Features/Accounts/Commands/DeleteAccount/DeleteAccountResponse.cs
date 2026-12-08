namespace WorldMap.Application.Features.Accounts.Commands.DeleteAccount;

public enum DeleteAccountStatus
{
    Deleted,
    NotFound,
    Forbidden,
    Conflict
}

public sealed record DeleteAccountResponse(DeleteAccountStatus Status);
