using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Paripa.Infra.Migrations
{
    /// <inheritdoc />
    public partial class FIX_OneToOneRelationshipParticipantAndWinner : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "ix_winners_participant_id",
                schema: "paripa",
                table: "winners");

            migrationBuilder.CreateIndex(
                name: "ix_winners_participant_id",
                schema: "paripa",
                table: "winners",
                column: "participant_id",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "ix_winners_participant_id",
                schema: "paripa",
                table: "winners");

            migrationBuilder.CreateIndex(
                name: "ix_winners_participant_id",
                schema: "paripa",
                table: "winners",
                column: "participant_id");
        }
    }
}
