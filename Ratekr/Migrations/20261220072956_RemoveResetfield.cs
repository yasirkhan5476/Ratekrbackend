using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Ratekr.Migrations
{
    /// <inheritdoc />
    public partial class RemoveResetfield : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PasswordResetExpiry",
                table: "Employees");

            migrationBuilder.DropColumn(
                name: "PasswordResetTokenHash",
                table: "Employees");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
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
    }
}
