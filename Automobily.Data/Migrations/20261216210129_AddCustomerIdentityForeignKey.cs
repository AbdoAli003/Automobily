using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Automobily.Data.Migrations;

/// <inheritdoc />
public partial class _20261216210129_AddCustomerIdentityForeignKey : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddForeignKey(
            name: "FK_Customers_AspNetUsers_CustomerId",
            table: "Customers",
            column: "CustomerId",
            principalTable: "AspNetUsers",
            principalColumn: "Id",
            onDelete: ReferentialAction.Restrict);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_Customers_AspNetUsers_CustomerId",
            table: "Customers");
    }
}
