using System;
using System.Collections.Generic;
using System.Text;

using Microsoft.EntityFrameworkCore;

namespace WorldMap.Application.Features.Accounts.Queries.GetById;

public sealed record GetAccountByIdResult(
    bool Forbidden,
    AccountResponse? Account);

public sealed class GetAccountByIdHandler(
    AccountReadScope accountReadScope,
    AccountResponseReader responseReader)
{
    public async Task<GetAccountByIdResult> HandleAsync(
        Guid actorAccountId,
        GetAccountByIdQuery query,
        CancellationToken cancellationToken)
    {
        var accounts = await accountReadScope.GetVisibleAccountsAsync(
            actorAccountId, cancellationToken);

        if (accounts is null)
        {
            return new GetAccountByIdResult(Forbidden: true, Account: null);
        }

        var account = await accounts
            .Where(item => item.Id == query.AccountId)
            .Select(item => new AccountResponse(
                item.Id,
                item.Email,
                item.Enabled,
                item.Verified,
                item.CreatedAtUtc,
                item.UpdatedAtUtc,
                null,
                null))
            .SingleOrDefaultAsync(cancellationToken);

        if (account is null)
        {
            return new GetAccountByIdResult(Forbidden: false, Account: null);
        }

        var items = await responseReader.IncludeAsync(
            [account], query.Include, cancellationToken);

        return new GetAccountByIdResult(Forbidden: false, Account: items[0]);
    }
}