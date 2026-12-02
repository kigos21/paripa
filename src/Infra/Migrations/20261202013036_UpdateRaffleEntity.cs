using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Paripa.Infra.Migrations
{
    /// <inheritdoc />
    public partial class UpdateRaffleEntity : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "auth_user_id",
                schema: "paripa",
                table: "users",
                type: "text",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "integer");

            migrationBuilder.AlterColumn<string>(
                name: "policies",
                schema: "paripa",
                table: "raffles",
                type: "character varying(10000)",
                maxLength: 10000,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(2000)",
                oldMaxLength: 2000,
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "draw_date",
                schema: "paripa",
                table: "raffles",
                type: "timestamp with time zone",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "timestamp with time zone");

            migrationBuilder.AlterColumn<string>(
                name: "about",
                schema: "paripa",
                table: "raffles",
                type: "character varying(10000)",
                maxLength: 10000,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(2000)",
                oldMaxLength: 2000,
                oldNullable: true);

            migrationBuilder.AddColumn<int>(
                name: "user_id",
                schema: "paripa",
                table: "raffles",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "ux_users_auth_user_id3",
                schema: "paripa",
                table: "users",
                column: "auth_user_id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_raffles_user_id",
                schema: "paripa",
                table: "raffles",
                column: "user_id");

            migrationBuilder.AddForeignKey(
                name: "fk_raffles_users_user_id",
                schema: "paripa",
                table: "raffles",
                column: "user_id",
                principalSchema: "paripa",
                principalTable: "users",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_raffles_users_user_id",
                schema: "paripa",
                table: "raffles");

            migrationBuilder.DropIndex(
                name: "ux_users_auth_user_id3",
                schema: "paripa",
                table: "users");

            migrationBuilder.DropIndex(
                name: "ix_raffles_user_id",
                schema: "paripa",
                table: "raffles");

            migrationBuilder.DropColumn(
                name: "user_id",
                schema: "paripa",
                table: "raffles");

            migrationBuilder.AlterColumn<int>(
                name: "auth_user_id",
                schema: "paripa",
                table: "users",
                type: "integer",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AlterColumn<string>(
                name: "policies",
                schema: "paripa",
                table: "raffles",
                type: "character varying(2000)",
                maxLength: 2000,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(10000)",
                oldMaxLength: 10000,
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "draw_date",
                schema: "paripa",
                table: "raffles",
                type: "timestamp with time zone",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                oldClrType: typeof(DateTime),
                oldType: "timestamp with time zone",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "about",
                schema: "paripa",
                table: "raffles",
                type: "character varying(2000)",
                maxLength: 2000,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(10000)",
                oldMaxLength: 10000,
                oldNullable: true);
        }
    }
}
