using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Paripa.Infra.Migrations
{
    /// <inheritdoc />
    public partial class ModifyPrizeQuantityFromDoubleToInt : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "ix_winners_prize_id",
                schema: "paripa",
                table: "winners");

            migrationBuilder.AlterColumn<int>(
                name: "quantity",
                schema: "paripa",
                table: "prizes",
                type: "integer",
                precision: 10,
                scale: 2,
                nullable: false,
                oldClrType: typeof(double),
                oldType: "double precision",
                oldPrecision: 10,
                oldScale: 2);

            migrationBuilder.CreateIndex(
                name: "ix_winners_prize_id",
                schema: "paripa",
                table: "winners",
                column: "prize_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "ix_winners_prize_id",
                schema: "paripa",
                table: "winners");

            migrationBuilder.AlterColumn<double>(
                name: "quantity",
                schema: "paripa",
                table: "prizes",
                type: "double precision",
                precision: 10,
                scale: 2,
                nullable: false,
                oldClrType: typeof(int),
                oldType: "integer",
                oldPrecision: 10,
                oldScale: 2);

            migrationBuilder.CreateIndex(
                name: "ix_winners_prize_id",
                schema: "paripa",
                table: "winners",
                column: "prize_id",
                unique: true);
        }
    }
}
