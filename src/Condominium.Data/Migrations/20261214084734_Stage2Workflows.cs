using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Condominium.Data.Migrations
{
    /// <inheritdoc />
    public partial class Stage2Workflows : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_MonthlyFees_ApartmentId_Period",
                table: "MonthlyFees");

            migrationBuilder.AddColumn<string>(
                name: "CreatedById",
                table: "Votings",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ResultSummary",
                table: "Votings",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "WeightMethod",
                table: "Votings",
                type: "int",
                nullable: false,
                defaultValue: 1); // Existing votings are weighted by ideal shares.

            migrationBuilder.AddColumn<string>(
                name: "RecordedById",
                table: "Payments",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Link",
                table: "Notifications",
                type: "nvarchar(300)",
                maxLength: 300,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Category",
                table: "Expenses",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "Други");

            migrationBuilder.CreateIndex(
                name: "IX_Votings_CreatedById",
                table: "Votings",
                column: "CreatedById");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Voting_WeightMethod",
                table: "Votings",
                sql: "[WeightMethod] IN (1,2)");

            migrationBuilder.CreateIndex(
                name: "IX_Payments_RecordedById",
                table: "Payments",
                column: "RecordedById");

            migrationBuilder.CreateIndex(
                name: "IX_MonthlyFees_ApartmentId_TariffId_Period",
                table: "MonthlyFees",
                columns: new[] { "ApartmentId", "TariffId", "Period" },
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Payments_AspNetUsers_RecordedById",
                table: "Payments",
                column: "RecordedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Votings_AspNetUsers_CreatedById",
                table: "Votings",
                column: "CreatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Payments_AspNetUsers_RecordedById",
                table: "Payments");

            migrationBuilder.DropForeignKey(
                name: "FK_Votings_AspNetUsers_CreatedById",
                table: "Votings");

            migrationBuilder.DropIndex(
                name: "IX_Votings_CreatedById",
                table: "Votings");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Voting_WeightMethod",
                table: "Votings");

            migrationBuilder.DropIndex(
                name: "IX_Payments_RecordedById",
                table: "Payments");

            migrationBuilder.DropIndex(
                name: "IX_MonthlyFees_ApartmentId_TariffId_Period",
                table: "MonthlyFees");

            migrationBuilder.DropColumn(
                name: "CreatedById",
                table: "Votings");

            migrationBuilder.DropColumn(
                name: "ResultSummary",
                table: "Votings");

            migrationBuilder.DropColumn(
                name: "WeightMethod",
                table: "Votings");

            migrationBuilder.DropColumn(
                name: "RecordedById",
                table: "Payments");

            migrationBuilder.DropColumn(
                name: "Link",
                table: "Notifications");

            migrationBuilder.DropColumn(
                name: "Category",
                table: "Expenses");

            migrationBuilder.CreateIndex(
                name: "IX_MonthlyFees_ApartmentId_Period",
                table: "MonthlyFees",
                columns: new[] { "ApartmentId", "Period" },
                unique: true);
        }
    }
}
