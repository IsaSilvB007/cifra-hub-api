using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace cifra_hub_api.Migrations
{
    /// <inheritdoc />
    public partial class AdicionaTipoDespesa : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "tipo",
                table: "despesas",
                type: "integer",
                nullable: false,
                defaultValue: 2);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "tipo",
                table: "despesas");
        }
    }
}
