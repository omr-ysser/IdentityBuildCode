using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WorldMap.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddAccountRoleAuditFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "CreatedAtUtc",
                table: "AccountRoles",
                type: "datetimeoffset(7)",
                precision: 7,
                nullable: false,
                defaultValueSql: "SYSUTCDATETIME()");

            migrationBuilder.AddColumn<Guid>(
                name: "CreatedByAccountId",
                table: "AccountRoles",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "DeletedAtUtc",
                table: "AccountRoles",
                type: "datetimeoffset(7)",
                precision: 7,
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "DeletedByAccountId",
                table: "AccountRoles",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "UpdatedAtUtc",
                table: "AccountRoles",
                type: "datetimeoffset(7)",
                precision: 7,
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "UpdatedByAccountId",
                table: "AccountRoles",
                type: "uniqueidentifier",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CreatedAtUtc",
                table: "AccountRoles");

            migrationBuilder.DropColumn(
                name: "CreatedByAccountId",
                table: "AccountRoles");

            migrationBuilder.DropColumn(
                name: "DeletedAtUtc",
                table: "AccountRoles");

            migrationBuilder.DropColumn(
                name: "DeletedByAccountId",
                table: "AccountRoles");

            migrationBuilder.DropColumn(
                name: "UpdatedAtUtc",
                table: "AccountRoles");

            migrationBuilder.DropColumn(
                name: "UpdatedByAccountId",
                table: "AccountRoles");
        }
    }
}
