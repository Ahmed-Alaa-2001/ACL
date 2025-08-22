using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace ACL.Migrations
{
    /// <inheritdoc />
    public partial class Invoices : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "PermissionGroups",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PermissionGroups", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Permissions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Permissions", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "UserGroups",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserGroups", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Username = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    FirstName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    LastName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PermissionGroupPermissions",
                columns: table => new
                {
                    PermissionGroupId = table.Column<int>(type: "int", nullable: false),
                    PermissionId = table.Column<int>(type: "int", nullable: false),
                    AssignedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PermissionGroupPermissions", x => new { x.PermissionGroupId, x.PermissionId });
                    table.ForeignKey(
                        name: "FK_PermissionGroupPermissions_PermissionGroups_PermissionGroupId",
                        column: x => x.PermissionGroupId,
                        principalTable: "PermissionGroups",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PermissionGroupPermissions_Permissions_PermissionId",
                        column: x => x.PermissionId,
                        principalTable: "Permissions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "UserGroupPermissionGroups",
                columns: table => new
                {
                    UserGroupId = table.Column<int>(type: "int", nullable: false),
                    PermissionGroupId = table.Column<int>(type: "int", nullable: false),
                    AssignedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserGroupPermissionGroups", x => new { x.UserGroupId, x.PermissionGroupId });
                    table.ForeignKey(
                        name: "FK_UserGroupPermissionGroups_PermissionGroups_PermissionGroupId",
                        column: x => x.PermissionGroupId,
                        principalTable: "PermissionGroups",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_UserGroupPermissionGroups_UserGroups_UserGroupId",
                        column: x => x.UserGroupId,
                        principalTable: "UserGroups",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "UserGroupPermissions",
                columns: table => new
                {
                    UserGroupId = table.Column<int>(type: "int", nullable: false),
                    PermissionId = table.Column<int>(type: "int", nullable: false),
                    AssignedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserGroupPermissions", x => new { x.UserGroupId, x.PermissionId });
                    table.ForeignKey(
                        name: "FK_UserGroupPermissions_Permissions_PermissionId",
                        column: x => x.PermissionId,
                        principalTable: "Permissions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_UserGroupPermissions_UserGroups_UserGroupId",
                        column: x => x.UserGroupId,
                        principalTable: "UserGroups",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Invoice",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    InvoiceNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    CustomerId = table.Column<int>(type: "int", nullable: false),
                    CustomerName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    Amount = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    InvoiceDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DueDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    CreatedByUserId = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Invoice", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Invoice_Users_CreatedByUserId",
                        column: x => x.CreatedByUserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "UserPermissionGroups",
                columns: table => new
                {
                    UserId = table.Column<int>(type: "int", nullable: false),
                    PermissionGroupId = table.Column<int>(type: "int", nullable: false),
                    AssignedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserPermissionGroups", x => new { x.UserId, x.PermissionGroupId });
                    table.ForeignKey(
                        name: "FK_UserPermissionGroups_PermissionGroups_PermissionGroupId",
                        column: x => x.PermissionGroupId,
                        principalTable: "PermissionGroups",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_UserPermissionGroups_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "UserPermissionIndexes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    PermissionId = table.Column<int>(type: "int", nullable: false),
                    PermissionName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    ComputedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserPermissionIndexes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_UserPermissionIndexes_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "UserPermissions",
                columns: table => new
                {
                    UserId = table.Column<int>(type: "int", nullable: false),
                    PermissionId = table.Column<int>(type: "int", nullable: false),
                    AssignedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserPermissions", x => new { x.UserId, x.PermissionId });
                    table.ForeignKey(
                        name: "FK_UserPermissions_Permissions_PermissionId",
                        column: x => x.PermissionId,
                        principalTable: "Permissions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_UserPermissions_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "UserUserGroups",
                columns: table => new
                {
                    UserId = table.Column<int>(type: "int", nullable: false),
                    UserGroupId = table.Column<int>(type: "int", nullable: false),
                    AssignedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserUserGroups", x => new { x.UserId, x.UserGroupId });
                    table.ForeignKey(
                        name: "FK_UserUserGroups_UserGroups_UserGroupId",
                        column: x => x.UserGroupId,
                        principalTable: "UserGroups",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_UserUserGroups_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "PermissionGroups",
                columns: new[] { "Id", "CreatedAt", "Description", "Name", "UpdatedAt" },
                values: new object[,]
                {
                    { 1, new DateTime(2025, 8, 22, 19, 1, 58, 932, DateTimeKind.Utc).AddTicks(4391), "User CRUD operations", "User Management", new DateTime(2025, 8, 22, 19, 1, 58, 932, DateTimeKind.Utc).AddTicks(4604) },
                    { 2, new DateTime(2025, 8, 22, 19, 1, 58, 932, DateTimeKind.Utc).AddTicks(5005), "Invoice CRUD operations", "Invoice Management", new DateTime(2025, 8, 22, 19, 1, 58, 932, DateTimeKind.Utc).AddTicks(5005) },
                    { 3, new DateTime(2025, 8, 22, 19, 1, 58, 932, DateTimeKind.Utc).AddTicks(5007), "Full system access", "Admin Full Access", new DateTime(2025, 8, 22, 19, 1, 58, 932, DateTimeKind.Utc).AddTicks(5007) }
                });

            migrationBuilder.InsertData(
                table: "Permissions",
                columns: new[] { "Id", "CreatedAt", "Description", "Name", "UpdatedAt" },
                values: new object[,]
                {
                    { 1, new DateTime(2025, 8, 22, 19, 1, 58, 931, DateTimeKind.Utc).AddTicks(6707), "Read user information", "user.read", new DateTime(2025, 8, 22, 19, 1, 58, 931, DateTimeKind.Utc).AddTicks(6963) },
                    { 2, new DateTime(2025, 8, 22, 19, 1, 58, 931, DateTimeKind.Utc).AddTicks(7174), "Create/Update user information", "user.write", new DateTime(2025, 8, 22, 19, 1, 58, 931, DateTimeKind.Utc).AddTicks(7174) },
                    { 3, new DateTime(2025, 8, 22, 19, 1, 58, 931, DateTimeKind.Utc).AddTicks(7176), "Delete users", "user.delete", new DateTime(2025, 8, 22, 19, 1, 58, 931, DateTimeKind.Utc).AddTicks(7176) },
                    { 4, new DateTime(2025, 8, 22, 19, 1, 58, 931, DateTimeKind.Utc).AddTicks(7178), "Read invoices", "invoice.read", new DateTime(2025, 8, 22, 19, 1, 58, 931, DateTimeKind.Utc).AddTicks(7178) },
                    { 5, new DateTime(2025, 8, 22, 19, 1, 58, 931, DateTimeKind.Utc).AddTicks(7180), "Create/Update invoices", "invoice.write", new DateTime(2025, 8, 22, 19, 1, 58, 931, DateTimeKind.Utc).AddTicks(7180) },
                    { 6, new DateTime(2025, 8, 22, 19, 1, 58, 931, DateTimeKind.Utc).AddTicks(7182), "Delete invoices", "invoice.delete", new DateTime(2025, 8, 22, 19, 1, 58, 931, DateTimeKind.Utc).AddTicks(7182) },
                    { 7, new DateTime(2025, 8, 22, 19, 1, 58, 931, DateTimeKind.Utc).AddTicks(7183), "Read reports", "report.read", new DateTime(2025, 8, 22, 19, 1, 58, 931, DateTimeKind.Utc).AddTicks(7184) },
                    { 8, new DateTime(2025, 8, 22, 19, 1, 58, 931, DateTimeKind.Utc).AddTicks(7185), "Admin panel access", "admin.access", new DateTime(2025, 8, 22, 19, 1, 58, 931, DateTimeKind.Utc).AddTicks(7186) },
                    { 9, new DateTime(2025, 8, 22, 19, 1, 58, 931, DateTimeKind.Utc).AddTicks(7187), "Read all invoices in system", "invoice.read.all", new DateTime(2025, 8, 22, 19, 1, 58, 931, DateTimeKind.Utc).AddTicks(7188) },
                    { 10, new DateTime(2025, 8, 22, 19, 1, 58, 931, DateTimeKind.Utc).AddTicks(7189), "Full invoice administration", "invoice.admin", new DateTime(2025, 8, 22, 19, 1, 58, 931, DateTimeKind.Utc).AddTicks(7189) }
                });

            migrationBuilder.InsertData(
                table: "UserGroups",
                columns: new[] { "Id", "CreatedAt", "Description", "Name", "UpdatedAt" },
                values: new object[,]
                {
                    { 1, new DateTime(2025, 8, 22, 19, 1, 58, 932, DateTimeKind.Utc).AddTicks(7019), "System administrators", "Administrators", new DateTime(2025, 8, 22, 19, 1, 58, 932, DateTimeKind.Utc).AddTicks(7215) },
                    { 2, new DateTime(2025, 8, 22, 19, 1, 58, 932, DateTimeKind.Utc).AddTicks(7404), "Department managers", "Managers", new DateTime(2025, 8, 22, 19, 1, 58, 932, DateTimeKind.Utc).AddTicks(7405) },
                    { 3, new DateTime(2025, 8, 22, 19, 1, 58, 932, DateTimeKind.Utc).AddTicks(7406), "Regular employees", "Employees", new DateTime(2025, 8, 22, 19, 1, 58, 932, DateTimeKind.Utc).AddTicks(7407) }
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "CreatedAt", "Email", "FirstName", "IsActive", "LastName", "UpdatedAt", "Username" },
                values: new object[,]
                {
                    { 1, new DateTime(2025, 8, 22, 19, 1, 58, 932, DateTimeKind.Utc).AddTicks(9273), "admin@company.com", "System", true, "Administrator", new DateTime(2025, 8, 22, 19, 1, 58, 932, DateTimeKind.Utc).AddTicks(9466), "admin" },
                    { 2, new DateTime(2025, 8, 22, 19, 1, 58, 932, DateTimeKind.Utc).AddTicks(9672), "manager@company.com", "John", true, "Manager", new DateTime(2025, 8, 22, 19, 1, 58, 932, DateTimeKind.Utc).AddTicks(9673), "manager" },
                    { 3, new DateTime(2025, 8, 22, 19, 1, 58, 932, DateTimeKind.Utc).AddTicks(9675), "employee@company.com", "Jane", true, "Employee", new DateTime(2025, 8, 22, 19, 1, 58, 932, DateTimeKind.Utc).AddTicks(9675), "employee" }
                });

            migrationBuilder.InsertData(
                table: "Invoice",
                columns: new[] { "Id", "Amount", "CreatedAt", "CreatedByUserId", "CustomerId", "CustomerName", "Description", "DueDate", "InvoiceDate", "InvoiceNumber", "Status", "UpdatedAt" },
                values: new object[,]
                {
                    { 1, 5000.00m, new DateTime(2025, 8, 22, 19, 1, 58, 935, DateTimeKind.Utc).AddTicks(4702), 1, 1001, "Acme Corp", "Software development services - January 2024", new DateTime(2025, 9, 11, 22, 1, 58, 935, DateTimeKind.Local).AddTicks(4029), new DateTime(2025, 8, 12, 22, 1, 58, 933, DateTimeKind.Local).AddTicks(5953), "INV-2024-0001", 1, new DateTime(2025, 8, 22, 19, 1, 58, 935, DateTimeKind.Utc).AddTicks(4896) },
                    { 2, 3500.00m, new DateTime(2025, 8, 22, 19, 1, 58, 935, DateTimeKind.Utc).AddTicks(5314), 2, 1002, "Tech Solutions LLC", "Consulting services - February 2024", new DateTime(2025, 9, 16, 22, 1, 58, 935, DateTimeKind.Local).AddTicks(5312), new DateTime(2025, 8, 17, 22, 1, 58, 935, DateTimeKind.Local).AddTicks(5304), "INV-2024-0002", 0, new DateTime(2025, 8, 22, 19, 1, 58, 935, DateTimeKind.Utc).AddTicks(5315) },
                    { 3, 7500.00m, new DateTime(2025, 8, 22, 19, 1, 58, 935, DateTimeKind.Utc).AddTicks(5320), 1, 1003, "StartupXYZ", "Monthly retainer - March 2024", new DateTime(2025, 9, 6, 22, 1, 58, 935, DateTimeKind.Local).AddTicks(5318), new DateTime(2025, 8, 7, 22, 1, 58, 935, DateTimeKind.Local).AddTicks(5317), "INV-2024-0003", 2, new DateTime(2025, 8, 22, 19, 1, 58, 935, DateTimeKind.Utc).AddTicks(5320) }
                });

            migrationBuilder.InsertData(
                table: "PermissionGroupPermissions",
                columns: new[] { "PermissionGroupId", "PermissionId", "AssignedAt" },
                values: new object[,]
                {
                    { 1, 1, new DateTime(2025, 8, 22, 19, 1, 58, 933, DateTimeKind.Utc).AddTicks(637) },
                    { 1, 2, new DateTime(2025, 8, 22, 19, 1, 58, 933, DateTimeKind.Utc).AddTicks(1112) },
                    { 1, 3, new DateTime(2025, 8, 22, 19, 1, 58, 933, DateTimeKind.Utc).AddTicks(1114) },
                    { 2, 4, new DateTime(2025, 8, 22, 19, 1, 58, 933, DateTimeKind.Utc).AddTicks(1115) },
                    { 2, 5, new DateTime(2025, 8, 22, 19, 1, 58, 933, DateTimeKind.Utc).AddTicks(1116) },
                    { 2, 6, new DateTime(2025, 8, 22, 19, 1, 58, 933, DateTimeKind.Utc).AddTicks(1116) },
                    { 3, 1, new DateTime(2025, 8, 22, 19, 1, 58, 933, DateTimeKind.Utc).AddTicks(1117) },
                    { 3, 2, new DateTime(2025, 8, 22, 19, 1, 58, 933, DateTimeKind.Utc).AddTicks(1118) },
                    { 3, 3, new DateTime(2025, 8, 22, 19, 1, 58, 933, DateTimeKind.Utc).AddTicks(1119) },
                    { 3, 4, new DateTime(2025, 8, 22, 19, 1, 58, 933, DateTimeKind.Utc).AddTicks(1120) },
                    { 3, 5, new DateTime(2025, 8, 22, 19, 1, 58, 933, DateTimeKind.Utc).AddTicks(1121) },
                    { 3, 6, new DateTime(2025, 8, 22, 19, 1, 58, 933, DateTimeKind.Utc).AddTicks(1122) },
                    { 3, 7, new DateTime(2025, 8, 22, 19, 1, 58, 933, DateTimeKind.Utc).AddTicks(1123) },
                    { 3, 8, new DateTime(2025, 8, 22, 19, 1, 58, 933, DateTimeKind.Utc).AddTicks(1124) }
                });

            migrationBuilder.InsertData(
                table: "UserGroupPermissionGroups",
                columns: new[] { "PermissionGroupId", "UserGroupId", "AssignedAt" },
                values: new object[,]
                {
                    { 3, 1, new DateTime(2025, 8, 22, 19, 1, 58, 933, DateTimeKind.Utc).AddTicks(3985) },
                    { 1, 2, new DateTime(2025, 8, 22, 19, 1, 58, 933, DateTimeKind.Utc).AddTicks(4178) },
                    { 2, 2, new DateTime(2025, 8, 22, 19, 1, 58, 933, DateTimeKind.Utc).AddTicks(4179) }
                });

            migrationBuilder.InsertData(
                table: "UserUserGroups",
                columns: new[] { "UserGroupId", "UserId", "AssignedAt" },
                values: new object[,]
                {
                    { 1, 1, new DateTime(2025, 8, 22, 19, 1, 58, 933, DateTimeKind.Utc).AddTicks(2941) },
                    { 2, 2, new DateTime(2025, 8, 22, 19, 1, 58, 933, DateTimeKind.Utc).AddTicks(3158) },
                    { 3, 3, new DateTime(2025, 8, 22, 19, 1, 58, 933, DateTimeKind.Utc).AddTicks(3159) }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Invoice_CreatedByUserId",
                table: "Invoice",
                column: "CreatedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_Invoice_InvoiceNumber",
                table: "Invoice",
                column: "InvoiceNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PermissionGroupPermissions_PermissionId",
                table: "PermissionGroupPermissions",
                column: "PermissionId");

            migrationBuilder.CreateIndex(
                name: "IX_Permissions_Name",
                table: "Permissions",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_UserGroupPermissionGroups_PermissionGroupId",
                table: "UserGroupPermissionGroups",
                column: "PermissionGroupId");

            migrationBuilder.CreateIndex(
                name: "IX_UserGroupPermissions_PermissionId",
                table: "UserGroupPermissions",
                column: "PermissionId");

            migrationBuilder.CreateIndex(
                name: "IX_UserPermissionGroups_PermissionGroupId",
                table: "UserPermissionGroups",
                column: "PermissionGroupId");

            migrationBuilder.CreateIndex(
                name: "IX_UserPermissionIndexes_UserId_PermissionName",
                table: "UserPermissionIndexes",
                columns: new[] { "UserId", "PermissionName" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_UserPermissions_PermissionId",
                table: "UserPermissions",
                column: "PermissionId");

            migrationBuilder.CreateIndex(
                name: "IX_Users_Email",
                table: "Users",
                column: "Email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Users_Username",
                table: "Users",
                column: "Username",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_UserUserGroups_UserGroupId",
                table: "UserUserGroups",
                column: "UserGroupId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Invoice");

            migrationBuilder.DropTable(
                name: "PermissionGroupPermissions");

            migrationBuilder.DropTable(
                name: "UserGroupPermissionGroups");

            migrationBuilder.DropTable(
                name: "UserGroupPermissions");

            migrationBuilder.DropTable(
                name: "UserPermissionGroups");

            migrationBuilder.DropTable(
                name: "UserPermissionIndexes");

            migrationBuilder.DropTable(
                name: "UserPermissions");

            migrationBuilder.DropTable(
                name: "UserUserGroups");

            migrationBuilder.DropTable(
                name: "PermissionGroups");

            migrationBuilder.DropTable(
                name: "Permissions");

            migrationBuilder.DropTable(
                name: "UserGroups");

            migrationBuilder.DropTable(
                name: "Users");
        }
    }
}
