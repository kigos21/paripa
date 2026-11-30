using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Paripa.Shared.Enums;

#nullable disable

namespace Paripa.Infra.Migrations
{
    /// <inheritdoc />
    public partial class AddRaffleStateEnum : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterDatabase()
                .Annotation("Npgsql:Enum:paripa.raffle_state", "cancelled,closed,done,draft,open");

            migrationBuilder.AddColumn<DateTime>(
                name: "published_at",
                schema: "paripa",
                table: "raffles",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<RaffleState>(
                name: "state",
                schema: "paripa",
                table: "raffles",
                type: "paripa.raffle_state",
                nullable: false,
                defaultValue: RaffleState.Draft);

            migrationBuilder.AddCheckConstraint(
                name: "chk_raffles_slots_count",
                schema: "paripa",
                table: "raffles",
                sql: "slots_count > 0");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "chk_raffles_slots_count",
                schema: "paripa",
                table: "raffles");

            migrationBuilder.DropColumn(
                name: "published_at",
                schema: "paripa",
                table: "raffles");

            migrationBuilder.DropColumn(
                name: "state",
                schema: "paripa",
                table: "raffles");

            migrationBuilder.AlterDatabase()
                .OldAnnotation("Npgsql:Enum:paripa.raffle_state", "cancelled,closed,done,draft,open");
        }
    }
}
