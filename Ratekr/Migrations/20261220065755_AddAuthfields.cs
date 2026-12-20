using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Ratekr.Migrations
{
    /// <inheritdoc />
    public partial class AddAuthfields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "PasswordResetExpiry",
                table: "Employees",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PasswordResetTokenHash",
                table: "Employees",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PasswordResetExpiry",
                table: "Employees");

            migrationBuilder.DropColumn(
                name: "PasswordResetTokenHash",
                table: "Employees");
        }
    }
}
