using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FileShare.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddTransferUploadToken : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "upload_token_hash",
                table: "transfers",
                type: "character varying(64)",
                maxLength: 64,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddCheckConstraint(
                name: "ck_transfers_upload_token_hash_case",
                table: "transfers",
                sql: "upload_token_hash = lower(upload_token_hash)");

            migrationBuilder.AddCheckConstraint(
                name: "ck_transfers_upload_token_hash_length",
                table: "transfers",
                sql: "length(upload_token_hash) = 64");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "ck_transfers_upload_token_hash_case",
                table: "transfers");

            migrationBuilder.DropCheckConstraint(
                name: "ck_transfers_upload_token_hash_length",
                table: "transfers");

            migrationBuilder.DropColumn(
                name: "upload_token_hash",
                table: "transfers");
        }
    }
}
