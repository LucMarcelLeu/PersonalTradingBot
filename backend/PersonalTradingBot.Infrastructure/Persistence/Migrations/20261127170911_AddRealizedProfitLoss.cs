using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PersonalTradingBot.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddRealizedProfitLoss : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "RealizedProfitLoss",
                table: "transactions",
                type: "numeric(20,8)",
                precision: 20,
                scale: 8,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "RealizedProfitLoss",
                table: "transactions");
        }
    }
}
