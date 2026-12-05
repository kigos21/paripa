using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Paripa.Infra.Migrations
{
    /// <inheritdoc />
    public partial class UniqueSlotNumberAndRaffleIdIndex : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "ix_slots_raffle_id",
                schema: "paripa",
                table: "slots");

            migrationBuilder.CreateIndex(
                name: "ix_slots_raffle_id_slot_number",
                schema: "paripa",
                table: "slots",
                columns: new[] { "raffle_id", "slot_number" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "ix_slots_raffle_id_slot_number",
                schema: "paripa",
                table: "slots");

            migrationBuilder.CreateIndex(
                name: "ix_slots_raffle_id",
                schema: "paripa",
                table: "slots",
                column: "raffle_id");
        }
    }
}
