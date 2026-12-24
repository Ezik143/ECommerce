using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ECommerce.Migrations
{
    /// <inheritdoc />
    public partial class RenameAuth0IdToSupabaseId : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Auth0Id",
                table: "User",
                newName: "SupabaseId");

            migrationBuilder.RenameIndex(
                name: "IX_User_Auth0Id",
                table: "User",
                newName: "IX_User_SupabaseId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "SupabaseId",
                table: "User",
                newName: "Auth0Id");

            migrationBuilder.RenameIndex(
                name: "IX_User_SupabaseId",
                table: "User",
                newName: "IX_User_Auth0Id");
        }
    }
}
