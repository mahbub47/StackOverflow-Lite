using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace StackOverflow_Lite.Infrastructure.Persistance.Migrations
{
    /// <inheritdoc />
    public partial class ReputationTableAdded : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_UserReputation_Users_UserId",
                table: "UserReputation");

            migrationBuilder.DropPrimaryKey(
                name: "PK_UserReputation",
                table: "UserReputation");

            migrationBuilder.RenameTable(
                name: "UserReputation",
                newName: "UserReputations");

            migrationBuilder.RenameIndex(
                name: "IX_UserReputation_UserId",
                table: "UserReputations",
                newName: "IX_UserReputations_UserId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_UserReputations",
                table: "UserReputations",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_UserReputations_Users_UserId",
                table: "UserReputations",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_UserReputations_Users_UserId",
                table: "UserReputations");

            migrationBuilder.DropPrimaryKey(
                name: "PK_UserReputations",
                table: "UserReputations");

            migrationBuilder.RenameTable(
                name: "UserReputations",
                newName: "UserReputation");

            migrationBuilder.RenameIndex(
                name: "IX_UserReputations_UserId",
                table: "UserReputation",
                newName: "IX_UserReputation_UserId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_UserReputation",
                table: "UserReputation",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_UserReputation_Users_UserId",
                table: "UserReputation",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
