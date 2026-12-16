using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuizApp.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddPublicCodeToQuizAttempt : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "PublicCode",
                table: "QuizAttempts",
                type: "nvarchar(8)",
                maxLength: 8,
                nullable: true);

            migrationBuilder.Sql(@"
        UPDATE QuizAttempts
        SET PublicCode = LOWER(LEFT(REPLACE(CONVERT(varchar(36), NEWID()), '-', ''), 8));
    ");

            migrationBuilder.AlterColumn<string>(
                name: "PublicCode",
                table: "QuizAttempts",
                type: "nvarchar(8)",
                maxLength: 8,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(8)",
                oldMaxLength: 8,
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_QuizAttempts_PublicCode",
                table: "QuizAttempts",
                column: "PublicCode",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_QuizAttempts_PublicCode",
                table: "QuizAttempts");

            migrationBuilder.DropColumn(
                name: "PublicCode",
                table: "QuizAttempts");

            migrationBuilder.AlterColumn<string>(
                name: "PublicCode",
                table: "Quizzes",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(8)",
                oldMaxLength: 8);
        }
    }
}
