using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ACL.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreateWithInvoices : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Invoice",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedAt", "DueDate", "InvoiceDate", "UpdatedAt" },
                values: new object[] { new DateTime(2024, 1, 1, 12, 0, 0, 0, DateTimeKind.Local), new DateTime(2024, 2, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2024, 1, 21, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2024, 1, 1, 12, 0, 0, 0, DateTimeKind.Local) });

            migrationBuilder.UpdateData(
                table: "Invoice",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedAt", "DueDate", "InvoiceDate", "UpdatedAt" },
                values: new object[] { new DateTime(2024, 1, 1, 12, 0, 0, 0, DateTimeKind.Local), new DateTime(2024, 3, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2024, 2, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2024, 1, 1, 12, 0, 0, 0, DateTimeKind.Local) });

            migrationBuilder.UpdateData(
                table: "Invoice",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedAt", "DueDate", "InvoiceDate", "UpdatedAt" },
                values: new object[] { new DateTime(2024, 1, 1, 12, 0, 0, 0, DateTimeKind.Local), new DateTime(2024, 4, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2024, 3, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2024, 1, 1, 12, 0, 0, 0, DateTimeKind.Local) });

            migrationBuilder.UpdateData(
                table: "PermissionGroupPermissions",
                keyColumns: new[] { "PermissionGroupId", "PermissionId" },
                keyValues: new object[] { 1, 1 },
                column: "AssignedAt",
                value: new DateTime(2024, 1, 1, 12, 0, 0, 0, DateTimeKind.Local));

            migrationBuilder.UpdateData(
                table: "PermissionGroupPermissions",
                keyColumns: new[] { "PermissionGroupId", "PermissionId" },
                keyValues: new object[] { 1, 2 },
                column: "AssignedAt",
                value: new DateTime(2024, 1, 1, 12, 0, 0, 0, DateTimeKind.Local));

            migrationBuilder.UpdateData(
                table: "PermissionGroupPermissions",
                keyColumns: new[] { "PermissionGroupId", "PermissionId" },
                keyValues: new object[] { 1, 3 },
                column: "AssignedAt",
                value: new DateTime(2024, 1, 1, 12, 0, 0, 0, DateTimeKind.Local));

            migrationBuilder.UpdateData(
                table: "PermissionGroupPermissions",
                keyColumns: new[] { "PermissionGroupId", "PermissionId" },
                keyValues: new object[] { 2, 4 },
                column: "AssignedAt",
                value: new DateTime(2024, 1, 1, 12, 0, 0, 0, DateTimeKind.Local));

            migrationBuilder.UpdateData(
                table: "PermissionGroupPermissions",
                keyColumns: new[] { "PermissionGroupId", "PermissionId" },
                keyValues: new object[] { 2, 5 },
                column: "AssignedAt",
                value: new DateTime(2024, 1, 1, 12, 0, 0, 0, DateTimeKind.Local));

            migrationBuilder.UpdateData(
                table: "PermissionGroupPermissions",
                keyColumns: new[] { "PermissionGroupId", "PermissionId" },
                keyValues: new object[] { 2, 6 },
                column: "AssignedAt",
                value: new DateTime(2024, 1, 1, 12, 0, 0, 0, DateTimeKind.Local));

            migrationBuilder.UpdateData(
                table: "PermissionGroupPermissions",
                keyColumns: new[] { "PermissionGroupId", "PermissionId" },
                keyValues: new object[] { 3, 1 },
                column: "AssignedAt",
                value: new DateTime(2024, 1, 1, 12, 0, 0, 0, DateTimeKind.Local));

            migrationBuilder.UpdateData(
                table: "PermissionGroupPermissions",
                keyColumns: new[] { "PermissionGroupId", "PermissionId" },
                keyValues: new object[] { 3, 2 },
                column: "AssignedAt",
                value: new DateTime(2024, 1, 1, 12, 0, 0, 0, DateTimeKind.Local));

            migrationBuilder.UpdateData(
                table: "PermissionGroupPermissions",
                keyColumns: new[] { "PermissionGroupId", "PermissionId" },
                keyValues: new object[] { 3, 3 },
                column: "AssignedAt",
                value: new DateTime(2024, 1, 1, 12, 0, 0, 0, DateTimeKind.Local));

            migrationBuilder.UpdateData(
                table: "PermissionGroupPermissions",
                keyColumns: new[] { "PermissionGroupId", "PermissionId" },
                keyValues: new object[] { 3, 4 },
                column: "AssignedAt",
                value: new DateTime(2024, 1, 1, 12, 0, 0, 0, DateTimeKind.Local));

            migrationBuilder.UpdateData(
                table: "PermissionGroupPermissions",
                keyColumns: new[] { "PermissionGroupId", "PermissionId" },
                keyValues: new object[] { 3, 5 },
                column: "AssignedAt",
                value: new DateTime(2024, 1, 1, 12, 0, 0, 0, DateTimeKind.Local));

            migrationBuilder.UpdateData(
                table: "PermissionGroupPermissions",
                keyColumns: new[] { "PermissionGroupId", "PermissionId" },
                keyValues: new object[] { 3, 6 },
                column: "AssignedAt",
                value: new DateTime(2024, 1, 1, 12, 0, 0, 0, DateTimeKind.Local));

            migrationBuilder.UpdateData(
                table: "PermissionGroupPermissions",
                keyColumns: new[] { "PermissionGroupId", "PermissionId" },
                keyValues: new object[] { 3, 7 },
                column: "AssignedAt",
                value: new DateTime(2024, 1, 1, 12, 0, 0, 0, DateTimeKind.Local));

            migrationBuilder.UpdateData(
                table: "PermissionGroupPermissions",
                keyColumns: new[] { "PermissionGroupId", "PermissionId" },
                keyValues: new object[] { 3, 8 },
                column: "AssignedAt",
                value: new DateTime(2024, 1, 1, 12, 0, 0, 0, DateTimeKind.Local));

            migrationBuilder.UpdateData(
                table: "PermissionGroups",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2024, 1, 1, 12, 0, 0, 0, DateTimeKind.Local), new DateTime(2024, 1, 1, 12, 0, 0, 0, DateTimeKind.Local) });

            migrationBuilder.UpdateData(
                table: "PermissionGroups",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2024, 1, 1, 12, 0, 0, 0, DateTimeKind.Local), new DateTime(2024, 1, 1, 12, 0, 0, 0, DateTimeKind.Local) });

            migrationBuilder.UpdateData(
                table: "PermissionGroups",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2024, 1, 1, 12, 0, 0, 0, DateTimeKind.Local), new DateTime(2024, 1, 1, 12, 0, 0, 0, DateTimeKind.Local) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2024, 1, 1, 12, 0, 0, 0, DateTimeKind.Local), new DateTime(2024, 1, 1, 12, 0, 0, 0, DateTimeKind.Local) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2024, 1, 1, 12, 0, 0, 0, DateTimeKind.Local), new DateTime(2024, 1, 1, 12, 0, 0, 0, DateTimeKind.Local) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2024, 1, 1, 12, 0, 0, 0, DateTimeKind.Local), new DateTime(2024, 1, 1, 12, 0, 0, 0, DateTimeKind.Local) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2024, 1, 1, 12, 0, 0, 0, DateTimeKind.Local), new DateTime(2024, 1, 1, 12, 0, 0, 0, DateTimeKind.Local) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2024, 1, 1, 12, 0, 0, 0, DateTimeKind.Local), new DateTime(2024, 1, 1, 12, 0, 0, 0, DateTimeKind.Local) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2024, 1, 1, 12, 0, 0, 0, DateTimeKind.Local), new DateTime(2024, 1, 1, 12, 0, 0, 0, DateTimeKind.Local) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2024, 1, 1, 12, 0, 0, 0, DateTimeKind.Local), new DateTime(2024, 1, 1, 12, 0, 0, 0, DateTimeKind.Local) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2024, 1, 1, 12, 0, 0, 0, DateTimeKind.Local), new DateTime(2024, 1, 1, 12, 0, 0, 0, DateTimeKind.Local) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2024, 1, 1, 12, 0, 0, 0, DateTimeKind.Local), new DateTime(2024, 1, 1, 12, 0, 0, 0, DateTimeKind.Local) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2024, 1, 1, 12, 0, 0, 0, DateTimeKind.Local), new DateTime(2024, 1, 1, 12, 0, 0, 0, DateTimeKind.Local) });

            migrationBuilder.UpdateData(
                table: "UserGroupPermissionGroups",
                keyColumns: new[] { "PermissionGroupId", "UserGroupId" },
                keyValues: new object[] { 3, 1 },
                column: "AssignedAt",
                value: new DateTime(2024, 1, 1, 12, 0, 0, 0, DateTimeKind.Local));

            migrationBuilder.UpdateData(
                table: "UserGroupPermissionGroups",
                keyColumns: new[] { "PermissionGroupId", "UserGroupId" },
                keyValues: new object[] { 1, 2 },
                column: "AssignedAt",
                value: new DateTime(2024, 1, 1, 12, 0, 0, 0, DateTimeKind.Local));

            migrationBuilder.UpdateData(
                table: "UserGroupPermissionGroups",
                keyColumns: new[] { "PermissionGroupId", "UserGroupId" },
                keyValues: new object[] { 2, 2 },
                column: "AssignedAt",
                value: new DateTime(2024, 1, 1, 12, 0, 0, 0, DateTimeKind.Local));

            migrationBuilder.UpdateData(
                table: "UserGroups",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2024, 1, 1, 12, 0, 0, 0, DateTimeKind.Local), new DateTime(2024, 1, 1, 12, 0, 0, 0, DateTimeKind.Local) });

            migrationBuilder.UpdateData(
                table: "UserGroups",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2024, 1, 1, 12, 0, 0, 0, DateTimeKind.Local), new DateTime(2024, 1, 1, 12, 0, 0, 0, DateTimeKind.Local) });

            migrationBuilder.UpdateData(
                table: "UserGroups",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2024, 1, 1, 12, 0, 0, 0, DateTimeKind.Local), new DateTime(2024, 1, 1, 12, 0, 0, 0, DateTimeKind.Local) });

            migrationBuilder.UpdateData(
                table: "UserUserGroups",
                keyColumns: new[] { "UserGroupId", "UserId" },
                keyValues: new object[] { 1, 1 },
                column: "AssignedAt",
                value: new DateTime(2024, 1, 1, 12, 0, 0, 0, DateTimeKind.Local));

            migrationBuilder.UpdateData(
                table: "UserUserGroups",
                keyColumns: new[] { "UserGroupId", "UserId" },
                keyValues: new object[] { 2, 2 },
                column: "AssignedAt",
                value: new DateTime(2024, 1, 1, 12, 0, 0, 0, DateTimeKind.Local));

            migrationBuilder.UpdateData(
                table: "UserUserGroups",
                keyColumns: new[] { "UserGroupId", "UserId" },
                keyValues: new object[] { 3, 3 },
                column: "AssignedAt",
                value: new DateTime(2024, 1, 1, 12, 0, 0, 0, DateTimeKind.Local));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2024, 1, 1, 12, 0, 0, 0, DateTimeKind.Local), new DateTime(2024, 1, 1, 12, 0, 0, 0, DateTimeKind.Local) });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2024, 1, 1, 12, 0, 0, 0, DateTimeKind.Local), new DateTime(2024, 1, 1, 12, 0, 0, 0, DateTimeKind.Local) });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2024, 1, 1, 12, 0, 0, 0, DateTimeKind.Local), new DateTime(2024, 1, 1, 12, 0, 0, 0, DateTimeKind.Local) });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Invoice",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedAt", "DueDate", "InvoiceDate", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 8, 22, 19, 1, 58, 935, DateTimeKind.Utc).AddTicks(4702), new DateTime(2025, 9, 11, 22, 1, 58, 935, DateTimeKind.Local).AddTicks(4029), new DateTime(2025, 8, 12, 22, 1, 58, 933, DateTimeKind.Local).AddTicks(5953), new DateTime(2025, 8, 22, 19, 1, 58, 935, DateTimeKind.Utc).AddTicks(4896) });

            migrationBuilder.UpdateData(
                table: "Invoice",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedAt", "DueDate", "InvoiceDate", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 8, 22, 19, 1, 58, 935, DateTimeKind.Utc).AddTicks(5314), new DateTime(2025, 9, 16, 22, 1, 58, 935, DateTimeKind.Local).AddTicks(5312), new DateTime(2025, 8, 17, 22, 1, 58, 935, DateTimeKind.Local).AddTicks(5304), new DateTime(2025, 8, 22, 19, 1, 58, 935, DateTimeKind.Utc).AddTicks(5315) });

            migrationBuilder.UpdateData(
                table: "Invoice",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedAt", "DueDate", "InvoiceDate", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 8, 22, 19, 1, 58, 935, DateTimeKind.Utc).AddTicks(5320), new DateTime(2025, 9, 6, 22, 1, 58, 935, DateTimeKind.Local).AddTicks(5318), new DateTime(2025, 8, 7, 22, 1, 58, 935, DateTimeKind.Local).AddTicks(5317), new DateTime(2025, 8, 22, 19, 1, 58, 935, DateTimeKind.Utc).AddTicks(5320) });

            migrationBuilder.UpdateData(
                table: "PermissionGroupPermissions",
                keyColumns: new[] { "PermissionGroupId", "PermissionId" },
                keyValues: new object[] { 1, 1 },
                column: "AssignedAt",
                value: new DateTime(2025, 8, 22, 19, 1, 58, 933, DateTimeKind.Utc).AddTicks(637));

            migrationBuilder.UpdateData(
                table: "PermissionGroupPermissions",
                keyColumns: new[] { "PermissionGroupId", "PermissionId" },
                keyValues: new object[] { 1, 2 },
                column: "AssignedAt",
                value: new DateTime(2025, 8, 22, 19, 1, 58, 933, DateTimeKind.Utc).AddTicks(1112));

            migrationBuilder.UpdateData(
                table: "PermissionGroupPermissions",
                keyColumns: new[] { "PermissionGroupId", "PermissionId" },
                keyValues: new object[] { 1, 3 },
                column: "AssignedAt",
                value: new DateTime(2025, 8, 22, 19, 1, 58, 933, DateTimeKind.Utc).AddTicks(1114));

            migrationBuilder.UpdateData(
                table: "PermissionGroupPermissions",
                keyColumns: new[] { "PermissionGroupId", "PermissionId" },
                keyValues: new object[] { 2, 4 },
                column: "AssignedAt",
                value: new DateTime(2025, 8, 22, 19, 1, 58, 933, DateTimeKind.Utc).AddTicks(1115));

            migrationBuilder.UpdateData(
                table: "PermissionGroupPermissions",
                keyColumns: new[] { "PermissionGroupId", "PermissionId" },
                keyValues: new object[] { 2, 5 },
                column: "AssignedAt",
                value: new DateTime(2025, 8, 22, 19, 1, 58, 933, DateTimeKind.Utc).AddTicks(1116));

            migrationBuilder.UpdateData(
                table: "PermissionGroupPermissions",
                keyColumns: new[] { "PermissionGroupId", "PermissionId" },
                keyValues: new object[] { 2, 6 },
                column: "AssignedAt",
                value: new DateTime(2025, 8, 22, 19, 1, 58, 933, DateTimeKind.Utc).AddTicks(1116));

            migrationBuilder.UpdateData(
                table: "PermissionGroupPermissions",
                keyColumns: new[] { "PermissionGroupId", "PermissionId" },
                keyValues: new object[] { 3, 1 },
                column: "AssignedAt",
                value: new DateTime(2025, 8, 22, 19, 1, 58, 933, DateTimeKind.Utc).AddTicks(1117));

            migrationBuilder.UpdateData(
                table: "PermissionGroupPermissions",
                keyColumns: new[] { "PermissionGroupId", "PermissionId" },
                keyValues: new object[] { 3, 2 },
                column: "AssignedAt",
                value: new DateTime(2025, 8, 22, 19, 1, 58, 933, DateTimeKind.Utc).AddTicks(1118));

            migrationBuilder.UpdateData(
                table: "PermissionGroupPermissions",
                keyColumns: new[] { "PermissionGroupId", "PermissionId" },
                keyValues: new object[] { 3, 3 },
                column: "AssignedAt",
                value: new DateTime(2025, 8, 22, 19, 1, 58, 933, DateTimeKind.Utc).AddTicks(1119));

            migrationBuilder.UpdateData(
                table: "PermissionGroupPermissions",
                keyColumns: new[] { "PermissionGroupId", "PermissionId" },
                keyValues: new object[] { 3, 4 },
                column: "AssignedAt",
                value: new DateTime(2025, 8, 22, 19, 1, 58, 933, DateTimeKind.Utc).AddTicks(1120));

            migrationBuilder.UpdateData(
                table: "PermissionGroupPermissions",
                keyColumns: new[] { "PermissionGroupId", "PermissionId" },
                keyValues: new object[] { 3, 5 },
                column: "AssignedAt",
                value: new DateTime(2025, 8, 22, 19, 1, 58, 933, DateTimeKind.Utc).AddTicks(1121));

            migrationBuilder.UpdateData(
                table: "PermissionGroupPermissions",
                keyColumns: new[] { "PermissionGroupId", "PermissionId" },
                keyValues: new object[] { 3, 6 },
                column: "AssignedAt",
                value: new DateTime(2025, 8, 22, 19, 1, 58, 933, DateTimeKind.Utc).AddTicks(1122));

            migrationBuilder.UpdateData(
                table: "PermissionGroupPermissions",
                keyColumns: new[] { "PermissionGroupId", "PermissionId" },
                keyValues: new object[] { 3, 7 },
                column: "AssignedAt",
                value: new DateTime(2025, 8, 22, 19, 1, 58, 933, DateTimeKind.Utc).AddTicks(1123));

            migrationBuilder.UpdateData(
                table: "PermissionGroupPermissions",
                keyColumns: new[] { "PermissionGroupId", "PermissionId" },
                keyValues: new object[] { 3, 8 },
                column: "AssignedAt",
                value: new DateTime(2025, 8, 22, 19, 1, 58, 933, DateTimeKind.Utc).AddTicks(1124));

            migrationBuilder.UpdateData(
                table: "PermissionGroups",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 8, 22, 19, 1, 58, 932, DateTimeKind.Utc).AddTicks(4391), new DateTime(2025, 8, 22, 19, 1, 58, 932, DateTimeKind.Utc).AddTicks(4604) });

            migrationBuilder.UpdateData(
                table: "PermissionGroups",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 8, 22, 19, 1, 58, 932, DateTimeKind.Utc).AddTicks(5005), new DateTime(2025, 8, 22, 19, 1, 58, 932, DateTimeKind.Utc).AddTicks(5005) });

            migrationBuilder.UpdateData(
                table: "PermissionGroups",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 8, 22, 19, 1, 58, 932, DateTimeKind.Utc).AddTicks(5007), new DateTime(2025, 8, 22, 19, 1, 58, 932, DateTimeKind.Utc).AddTicks(5007) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 8, 22, 19, 1, 58, 931, DateTimeKind.Utc).AddTicks(6707), new DateTime(2025, 8, 22, 19, 1, 58, 931, DateTimeKind.Utc).AddTicks(6963) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 8, 22, 19, 1, 58, 931, DateTimeKind.Utc).AddTicks(7174), new DateTime(2025, 8, 22, 19, 1, 58, 931, DateTimeKind.Utc).AddTicks(7174) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 8, 22, 19, 1, 58, 931, DateTimeKind.Utc).AddTicks(7176), new DateTime(2025, 8, 22, 19, 1, 58, 931, DateTimeKind.Utc).AddTicks(7176) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 8, 22, 19, 1, 58, 931, DateTimeKind.Utc).AddTicks(7178), new DateTime(2025, 8, 22, 19, 1, 58, 931, DateTimeKind.Utc).AddTicks(7178) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 8, 22, 19, 1, 58, 931, DateTimeKind.Utc).AddTicks(7180), new DateTime(2025, 8, 22, 19, 1, 58, 931, DateTimeKind.Utc).AddTicks(7180) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 8, 22, 19, 1, 58, 931, DateTimeKind.Utc).AddTicks(7182), new DateTime(2025, 8, 22, 19, 1, 58, 931, DateTimeKind.Utc).AddTicks(7182) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 8, 22, 19, 1, 58, 931, DateTimeKind.Utc).AddTicks(7183), new DateTime(2025, 8, 22, 19, 1, 58, 931, DateTimeKind.Utc).AddTicks(7184) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 8, 22, 19, 1, 58, 931, DateTimeKind.Utc).AddTicks(7185), new DateTime(2025, 8, 22, 19, 1, 58, 931, DateTimeKind.Utc).AddTicks(7186) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 8, 22, 19, 1, 58, 931, DateTimeKind.Utc).AddTicks(7187), new DateTime(2025, 8, 22, 19, 1, 58, 931, DateTimeKind.Utc).AddTicks(7188) });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 8, 22, 19, 1, 58, 931, DateTimeKind.Utc).AddTicks(7189), new DateTime(2025, 8, 22, 19, 1, 58, 931, DateTimeKind.Utc).AddTicks(7189) });

            migrationBuilder.UpdateData(
                table: "UserGroupPermissionGroups",
                keyColumns: new[] { "PermissionGroupId", "UserGroupId" },
                keyValues: new object[] { 3, 1 },
                column: "AssignedAt",
                value: new DateTime(2025, 8, 22, 19, 1, 58, 933, DateTimeKind.Utc).AddTicks(3985));

            migrationBuilder.UpdateData(
                table: "UserGroupPermissionGroups",
                keyColumns: new[] { "PermissionGroupId", "UserGroupId" },
                keyValues: new object[] { 1, 2 },
                column: "AssignedAt",
                value: new DateTime(2025, 8, 22, 19, 1, 58, 933, DateTimeKind.Utc).AddTicks(4178));

            migrationBuilder.UpdateData(
                table: "UserGroupPermissionGroups",
                keyColumns: new[] { "PermissionGroupId", "UserGroupId" },
                keyValues: new object[] { 2, 2 },
                column: "AssignedAt",
                value: new DateTime(2025, 8, 22, 19, 1, 58, 933, DateTimeKind.Utc).AddTicks(4179));

            migrationBuilder.UpdateData(
                table: "UserGroups",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 8, 22, 19, 1, 58, 932, DateTimeKind.Utc).AddTicks(7019), new DateTime(2025, 8, 22, 19, 1, 58, 932, DateTimeKind.Utc).AddTicks(7215) });

            migrationBuilder.UpdateData(
                table: "UserGroups",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 8, 22, 19, 1, 58, 932, DateTimeKind.Utc).AddTicks(7404), new DateTime(2025, 8, 22, 19, 1, 58, 932, DateTimeKind.Utc).AddTicks(7405) });

            migrationBuilder.UpdateData(
                table: "UserGroups",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 8, 22, 19, 1, 58, 932, DateTimeKind.Utc).AddTicks(7406), new DateTime(2025, 8, 22, 19, 1, 58, 932, DateTimeKind.Utc).AddTicks(7407) });

            migrationBuilder.UpdateData(
                table: "UserUserGroups",
                keyColumns: new[] { "UserGroupId", "UserId" },
                keyValues: new object[] { 1, 1 },
                column: "AssignedAt",
                value: new DateTime(2025, 8, 22, 19, 1, 58, 933, DateTimeKind.Utc).AddTicks(2941));

            migrationBuilder.UpdateData(
                table: "UserUserGroups",
                keyColumns: new[] { "UserGroupId", "UserId" },
                keyValues: new object[] { 2, 2 },
                column: "AssignedAt",
                value: new DateTime(2025, 8, 22, 19, 1, 58, 933, DateTimeKind.Utc).AddTicks(3158));

            migrationBuilder.UpdateData(
                table: "UserUserGroups",
                keyColumns: new[] { "UserGroupId", "UserId" },
                keyValues: new object[] { 3, 3 },
                column: "AssignedAt",
                value: new DateTime(2025, 8, 22, 19, 1, 58, 933, DateTimeKind.Utc).AddTicks(3159));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 8, 22, 19, 1, 58, 932, DateTimeKind.Utc).AddTicks(9273), new DateTime(2025, 8, 22, 19, 1, 58, 932, DateTimeKind.Utc).AddTicks(9466) });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 8, 22, 19, 1, 58, 932, DateTimeKind.Utc).AddTicks(9672), new DateTime(2025, 8, 22, 19, 1, 58, 932, DateTimeKind.Utc).AddTicks(9673) });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 8, 22, 19, 1, 58, 932, DateTimeKind.Utc).AddTicks(9675), new DateTime(2025, 8, 22, 19, 1, 58, 932, DateTimeKind.Utc).AddTicks(9675) });
        }
    }
}
