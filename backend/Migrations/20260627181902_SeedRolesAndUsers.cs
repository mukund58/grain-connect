using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace backend.Migrations
{
    /// <inheritdoc />
    public partial class SeedRolesAndUsers : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "CreatedAt", "Email", "Name", "PasswordHash", "ProfileImagePath", "RefreshToken", "RefreshTokenExpiryTime", "Role" },
                values: new object[,]
                {
                    { new Guid("00000000-0000-0000-0000-000000000001"), new DateTime(2026, 6, 27, 0, 0, 0, 0, DateTimeKind.Utc), "admin@grainconnect.com", "Admin User", "$2a$11$t0LsAlNLtr0xFt.UiQJ9d.EL/IeXwtOq6EeN.fFhdx70NxX9zEiI.", null, null, null, 0 },
                    { new Guid("00000000-0000-0000-0000-000000000002"), new DateTime(2026, 6, 27, 0, 0, 0, 0, DateTimeKind.Utc), "farmer@grainconnect.com", "Farmer User", "$2a$11$t0LsAlNLtr0xFt.UiQJ9d.EL/IeXwtOq6EeN.fFhdx70NxX9zEiI.", null, null, null, 1 },
                    { new Guid("00000000-0000-0000-0000-000000000003"), new DateTime(2026, 6, 27, 0, 0, 0, 0, DateTimeKind.Utc), "buyer@grainconnect.com", "Buyer User", "$2a$11$t0LsAlNLtr0xFt.UiQJ9d.EL/IeXwtOq6EeN.fFhdx70NxX9zEiI.", null, null, null, 2 },
                    { new Guid("00000000-0000-0000-0000-000000000004"), new DateTime(2026, 6, 27, 0, 0, 0, 0, DateTimeKind.Utc), "warehouse@grainconnect.com", "Warehouse Manager", "$2a$11$t0LsAlNLtr0xFt.UiQJ9d.EL/IeXwtOq6EeN.fFhdx70NxX9zEiI.", null, null, null, 3 },
                    { new Guid("00000000-0000-0000-0000-000000000005"), new DateTime(2026, 6, 27, 0, 0, 0, 0, DateTimeKind.Utc), "market@grainconnect.com", "Market Officer", "$2a$11$t0LsAlNLtr0xFt.UiQJ9d.EL/IeXwtOq6EeN.fFhdx70NxX9zEiI.", null, null, null, 4 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("00000000-0000-0000-0000-000000000001"));

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("00000000-0000-0000-0000-000000000002"));

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("00000000-0000-0000-0000-000000000003"));

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("00000000-0000-0000-0000-000000000004"));

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("00000000-0000-0000-0000-000000000005"));
        }
    }
}
