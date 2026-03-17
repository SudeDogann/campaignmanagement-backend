using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Agate.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddDescriptionToCampaignPayment : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Description",
                table: "CampaignPayments",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Description",
                table: "CampaignPayments");
        }
    }
}
