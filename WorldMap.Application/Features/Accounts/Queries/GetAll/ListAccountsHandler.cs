using System;
using System.Collections.Generic;
using System.Text;

using Microsoft.EntityFrameworkCore;
using WorldMap.Application.Abstractions.Persistence;
using WorldMap.Domain.Entities;

namespace WorldMap.Application.Features.Accounts.Queries.GetAll;

public sealed class ListAccountsHandler(
    IAppDbContext db,
    AccountReadScope accountReadScope,
    AccountResponseReader responseReader)
{
    public async Task<ListAccountsResponse?> HandleAsync(
        Guid actorAccountId,
        ListAccountsQuery query,
        CancellationToken cancellationToken)
    {
        var accounts = await accountReadScope.GetVisibleAccountsAsync(
            actorAccountId, cancellationToken);

        if (accounts is null)
        {
            return null;
        }

        var search = query.Search?.Trim().ToUpperInvariant();

        if (!string.IsNullOrEmpty(search))
        {
            accounts = accounts.Where(account =>
                account.NormalizedEmail.Contains(search));
        }

        if (query.Enabled is bool enabled)
        {
            accounts = accounts.Where(account => account.Enabled == enabled);
        }

        if (query.Verified is bool verified)
        {
            accounts = accounts.Where(account => account.Verified == verified);
        }

        var roleKey = query.RoleKey?.Trim();

        if (!string.IsNullOrEmpty(roleKey))
        {
            var matchingAccountIds =
                from link in db.AccountRoles
                join role in db.Roles on link.RoleId equals role.Id
                where role.Key == roleKey
                select link.AccountId;

            accounts = accounts.Where(account =>
                matchingAccountIds.Contains(account.Id));
        }

        var totalCount = await accounts.CountAsync(cancellationToken);
        var offset = ((long)query.Page - 1) * query.PageSize;

        if (offset >= totalCount)
        {
            return new ListAccountsResponse(
                [], query.Page, query.PageSize, totalCount);
        }

        var items = await Sort(accounts, query.SortBy, query.SortDirection)
            .ThenBy(account => account.Id)
            .Skip((int)offset)
            .Take(query.PageSize)
            .Select(account => new AccountResponse(
                account.Id,
                account.Email,
                account.Enabled,
                account.Verified,
                account.CreatedAtUtc,
                account.UpdatedAtUtc,
                null,
                null))
            .ToArrayAsync(cancellationToken);

        items = await responseReader.IncludeAsync(
            items, query.Include, cancellationToken);

        return new ListAccountsResponse(
            items, query.Page, query.PageSize, totalCount);
    }

    private static IOrderedQueryable<Account> Sort(
        IQueryable<Account> accounts,
        AccountSortBy sortBy,
        AccountSortDirection direction) =>
        (sortBy, direction) switch
        {
            (AccountSortBy.Email, AccountSortDirection.Asc) =>
                accounts.OrderBy(account => account.NormalizedEmail),

            (AccountSortBy.Email, AccountSortDirection.Desc) =>
                accounts.OrderByDescending(account => account.NormalizedEmail),

            (AccountSortBy.CreatedAt, AccountSortDirection.Asc) =>
                accounts.OrderBy(account => account.CreatedAtUtc),

            _ => accounts.OrderByDescending(account => account.CreatedAtUtc)
        };
}
