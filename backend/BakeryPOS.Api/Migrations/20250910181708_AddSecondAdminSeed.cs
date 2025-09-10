using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BakeryPOS.Api.Migrations
{
    /// <inheritdoc />
    public partial class AddSecondAdminSeed : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "CreatedAt", "PasswordHash", "Role", "Username" },
                values: new object[] { 2, new DateTime(2025, 6, 10, 0, 0, 0, 0, DateTimeKind.Utc), "password1234", 0, "praphassorn.c1112@gmail.com" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 2);
        }
    }
}
