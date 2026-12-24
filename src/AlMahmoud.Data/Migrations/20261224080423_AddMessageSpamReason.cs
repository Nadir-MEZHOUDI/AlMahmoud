using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AlMahmoud.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddMessageSpamReason : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "SpamReason",
                table: "Messages",
                type: "character varying(60)",
                maxLength: 60,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "SpamReason",
                table: "Messages");
        }
    }
}
