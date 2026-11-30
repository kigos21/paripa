using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Paripa.Infra.Migrations
{
    /// <inheritdoc />
    public partial class Initialize : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "paripa");

            migrationBuilder.CreateTable(
                name: "raffles",
                schema: "paripa",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    name = table.Column<string>(type: "text", nullable: false),
                    slots_count = table.Column<int>(type: "integer", nullable: true),
                    draw_date = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    about = table.Column<string>(type: "text", nullable: true),
                    policies = table.Column<string>(type: "text", nullable: true),
                    closed_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    done_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    cancelled_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_raffles", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "users",
                schema: "paripa",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    auth_user_id = table.Column<int>(type: "integer", nullable: false),
                    first_name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    last_name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    address = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_users", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "participants",
                schema: "paripa",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    user_id = table.Column<int>(type: "integer", nullable: false),
                    ticket_serial_number = table.Column<string>(type: "text", nullable: false),
                    joined_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_participants", x => x.id);
                    table.ForeignKey(
                        name: "fk_participants_users_user_id",
                        column: x => x.user_id,
                        principalSchema: "paripa",
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "prizes",
                schema: "paripa",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    raffle_id = table.Column<int>(type: "integer", nullable: false),
                    name = table.Column<string>(type: "text", nullable: false),
                    quantity = table.Column<double>(type: "double precision", precision: 10, scale: 2, nullable: false),
                    tier = table.Column<int>(type: "integer", nullable: false),
                    participant_id = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_prizes", x => x.id);
                    table.ForeignKey(
                        name: "fk_prizes_participants_participant_id",
                        column: x => x.participant_id,
                        principalSchema: "paripa",
                        principalTable: "participants",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_prizes_raffles_raffle_id",
                        column: x => x.raffle_id,
                        principalSchema: "paripa",
                        principalTable: "raffles",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "slots",
                schema: "paripa",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    raffle_id = table.Column<int>(type: "integer", nullable: false),
                    participant_id = table.Column<int>(type: "integer", nullable: true),
                    slot_number = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_slots", x => x.id);
                    table.ForeignKey(
                        name: "fk_slots_participants_participant_id",
                        column: x => x.participant_id,
                        principalSchema: "paripa",
                        principalTable: "participants",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_slots_raffles_raffle_id",
                        column: x => x.raffle_id,
                        principalSchema: "paripa",
                        principalTable: "raffles",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "winners",
                schema: "paripa",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    participant_id = table.Column<int>(type: "integer", nullable: false),
                    prize_id = table.Column<int>(type: "integer", nullable: false),
                    drawn_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_winners", x => x.id);
                    table.ForeignKey(
                        name: "fk_winners_participants_participant_id",
                        column: x => x.participant_id,
                        principalSchema: "paripa",
                        principalTable: "participants",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_winners_prizes_prize_id",
                        column: x => x.prize_id,
                        principalSchema: "paripa",
                        principalTable: "prizes",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "ix_participants_user_id",
                schema: "paripa",
                table: "participants",
                column: "user_id");

            migrationBuilder.CreateIndex(
                name: "ix_prizes_participant_id",
                schema: "paripa",
                table: "prizes",
                column: "participant_id");

            migrationBuilder.CreateIndex(
                name: "ix_prizes_raffle_id",
                schema: "paripa",
                table: "prizes",
                column: "raffle_id");

            migrationBuilder.CreateIndex(
                name: "ix_slots_participant_id",
                schema: "paripa",
                table: "slots",
                column: "participant_id");

            migrationBuilder.CreateIndex(
                name: "ix_slots_raffle_id",
                schema: "paripa",
                table: "slots",
                column: "raffle_id");

            migrationBuilder.CreateIndex(
                name: "ix_winners_participant_id",
                schema: "paripa",
                table: "winners",
                column: "participant_id");

            migrationBuilder.CreateIndex(
                name: "ix_winners_prize_id",
                schema: "paripa",
                table: "winners",
                column: "prize_id",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "slots",
                schema: "paripa");

            migrationBuilder.DropTable(
                name: "winners",
                schema: "paripa");

            migrationBuilder.DropTable(
                name: "prizes",
                schema: "paripa");

            migrationBuilder.DropTable(
                name: "participants",
                schema: "paripa");

            migrationBuilder.DropTable(
                name: "raffles",
                schema: "paripa");

            migrationBuilder.DropTable(
                name: "users",
                schema: "paripa");
        }
    }
}
