using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AlphaEssence.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddBannerUrlRedirecionamento : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "UrlRedirecionamento",
                table: "Banners",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "UrlRedirecionamento",
                table: "Banners");
        }
    }
}
