using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WorldMap.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddRolePermissionAuditFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "CreatedAtUtc",
                table: "RolePermissions",
                type: "datetimeoffset",
                nullable: false,
                defaultValue: new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)));

            migrationBuilder.AddColumn<Guid>(
                name: "CreatedByAccountId",
                table: "RolePermissions",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "DeletedAtUtc",
                table: "RolePermissions",
                type: "datetimeoffset",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "DeletedByAccountId",
                table: "RolePermissions",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "UpdatedAtUtc",
                table: "RolePermissions",
                type: "datetimeoffset",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "UpdatedByAccountId",
                table: "RolePermissions",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "RolePermissions",
                keyColumns: new[] { "PermissionId", "RoleId" },
                keyValues: new object[] { new Guid("ac15b942-df71-4d2a-ad42-15e875b76813"), new Guid("7ff12563-8c13-456b-9f91-b77d4ee43b81") },
                columns: new[] { "CreatedAtUtc", "CreatedByAccountId", "DeletedAtUtc", "DeletedByAccountId", "UpdatedAtUtc", "UpdatedByAccountId" },
                values: new object[] { new DateTimeOffset(new DateTime(1970, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, null, null, null });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CreatedAtUtc",
                table: "RolePermissions");

            migrationBuilder.DropColumn(
                name: "CreatedByAccountId",
                table: "RolePermissions");

            migrationBuilder.DropColumn(
                name: "DeletedAtUtc",
                table: "RolePermissions");

            migrationBuilder.DropColumn(
                name: "DeletedByAccountId",
                table: "RolePermissions");

            migrationBuilder.DropColumn(
                name: "UpdatedAtUtc",
                table: "RolePermissions");

            migrationBuilder.DropColumn(
                name: "UpdatedByAccountId",
                table: "RolePermissions");
        }
    }
}
