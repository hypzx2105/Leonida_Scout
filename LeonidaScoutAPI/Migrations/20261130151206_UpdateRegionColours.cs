using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LeonidaScoutAPI.Migrations
{
    /// <inheritdoc />
    public partial class UpdateRegionColours : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // the seed only runs on an empty database so the regions already saved get the new colours here
            migrationBuilder.Sql("UPDATE Regions SET Colour = '#F5C344' WHERE Slug = 'vice-city'");
            migrationBuilder.Sql("UPDATE Regions SET Colour = '#3EC1C9' WHERE Slug = 'leonida-keys'");
            migrationBuilder.Sql("UPDATE Regions SET Colour = '#8CC05A' WHERE Slug = 'grassrivers'");
            migrationBuilder.Sql("UPDATE Regions SET Colour = '#EE7B3A' WHERE Slug = 'port-gellhorn'");
            migrationBuilder.Sql("UPDATE Regions SET Colour = '#F2678F' WHERE Slug = 'ambrosia'");
            migrationBuilder.Sql("UPDATE Regions SET Colour = '#7FA6E0' WHERE Slug = 'mount-kalaga'");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("UPDATE Regions SET Colour = '#FF3D7F' WHERE Slug = 'vice-city'");
            migrationBuilder.Sql("UPDATE Regions SET Colour = '#22D3EE' WHERE Slug = 'leonida-keys'");
            migrationBuilder.Sql("UPDATE Regions SET Colour = '#34D399' WHERE Slug = 'grassrivers'");
            migrationBuilder.Sql("UPDATE Regions SET Colour = '#A855F7' WHERE Slug = 'port-gellhorn'");
            migrationBuilder.Sql("UPDATE Regions SET Colour = '#FBBF24' WHERE Slug = 'ambrosia'");
            migrationBuilder.Sql("UPDATE Regions SET Colour = '#FB923C' WHERE Slug = 'mount-kalaga'");
        }
    }
}
