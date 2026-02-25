using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AlphaEssence.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddPrecoPixToProduto : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "PrecoPix",
                table: "Produtos",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: false,
                defaultValue: 0m);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PrecoPix",
                table: "Produtos");
        }
    }
}
