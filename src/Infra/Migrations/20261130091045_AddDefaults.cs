using Microsoft.EntityFrameworkCore.Migrations;
using Paripa.Shared.Enums;

#nullable disable

namespace Paripa.Infra.Migrations
{
    /// <inheritdoc />
    public partial class AddDefaults : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "chk_raffles_slots_count",
                schema: "paripa",
                table: "raffles");

            migrationBuilder.AlterColumn<RaffleState>(
                name: "state",
                schema: "paripa",
                table: "raffles",
                type: "paripa.raffle_state",
                nullable: false,
                defaultValue: RaffleState.Draft,
                oldClrType: typeof(RaffleState),
                oldType: "paripa.raffle_state");

            migrationBuilder.AlterColumn<string>(
                name: "policies",
                schema: "paripa",
                table: "raffles",
                type: "character varying(2000)",
                maxLength: 2000,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "name",
                schema: "paripa",
                table: "raffles",
                type: "character varying(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AlterColumn<string>(
                name: "about",
                schema: "paripa",
                table: "raffles",
                type: "character varying(2000)",
                maxLength: 2000,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "name",
                schema: "paripa",
                table: "prizes",
                type: "character varying(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AddCheckConstraint(
                name: "chk_raffles_slots_count",
                schema: "paripa",
                table: "raffles",
                sql: "\"slots_count\" > 0");

            migrationBuilder.AddCheckConstraint(
                name: "chk_prizes_quantity",
                schema: "paripa",
                table: "prizes",
                sql: "\"quantity\" > 0");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "chk_raffles_slots_count",
                schema: "paripa",
                table: "raffles");

            migrationBuilder.DropCheckConstraint(
                name: "chk_prizes_quantity",
                schema: "paripa",
                table: "prizes");

            migrationBuilder.AlterColumn<RaffleState>(
                name: "state",
                schema: "paripa",
                table: "raffles",
                type: "paripa.raffle_state",
                nullable: false,
                oldClrType: typeof(RaffleState),
                oldType: "paripa.raffle_state",
                oldDefaultValue: RaffleState.Draft);

            migrationBuilder.AlterColumn<string>(
                name: "policies",
                schema: "paripa",
                table: "raffles",
                type: "text",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(2000)",
                oldMaxLength: 2000,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "name",
                schema: "paripa",
                table: "raffles",
                type: "text",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(100)",
                oldMaxLength: 100);

            migrationBuilder.AlterColumn<string>(
                name: "about",
                schema: "paripa",
                table: "raffles",
                type: "text",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(2000)",
                oldMaxLength: 2000,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "name",
                schema: "paripa",
                table: "prizes",
                type: "text",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(50)",
                oldMaxLength: 50);

            migrationBuilder.AddCheckConstraint(
                name: "chk_raffles_slots_count",
                schema: "paripa",
                table: "raffles",
                sql: "slots_count > 0");
        }
    }
}
