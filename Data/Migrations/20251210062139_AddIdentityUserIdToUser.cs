using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FargoSpaCompany.Migrations
{
    /// <inheritdoc />
    public partial class AddIdentityUserIdToUser : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Password",
                table: "DomainUsers");

            migrationBuilder.AddColumn<string>(
                name: "IdentityUserId",
                table: "DomainUsers",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IdentityUserId",
                table: "DomainUsers");

            migrationBuilder.AddColumn<string>(
                name: "Password",
                table: "DomainUsers",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");
        }
    }
}
