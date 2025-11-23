using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PontoAzul.Migrations
{
    /// <inheritdoc />
    public partial class AddCpfField : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "CPF",
                table: "Users",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CPF",
                table: "Users");
        }
    }
}
