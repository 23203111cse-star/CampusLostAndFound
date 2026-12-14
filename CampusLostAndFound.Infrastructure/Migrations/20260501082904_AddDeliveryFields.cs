using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CampusLostAndFound.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddDeliveryFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "DeliveryNote",
                table: "HandoverRecords",
                type: "TEXT",
                maxLength: 2000,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FoundByContact",
                table: "HandoverRecords",
                type: "TEXT",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FoundByName",
                table: "HandoverRecords",
                type: "TEXT",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ReceivedByContact",
                table: "HandoverRecords",
                type: "TEXT",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ReceivedByName",
                table: "HandoverRecords",
                type: "TEXT",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ContactInfo",
                table: "ClaimRequests",
                type: "TEXT",
                maxLength: 500,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DeliveryNote",
                table: "HandoverRecords");

            migrationBuilder.DropColumn(
                name: "FoundByContact",
                table: "HandoverRecords");

            migrationBuilder.DropColumn(
                name: "FoundByName",
                table: "HandoverRecords");

            migrationBuilder.DropColumn(
                name: "ReceivedByContact",
                table: "HandoverRecords");

            migrationBuilder.DropColumn(
                name: "ReceivedByName",
                table: "HandoverRecords");

            migrationBuilder.DropColumn(
                name: "ContactInfo",
                table: "ClaimRequests");
        }
    }
}
