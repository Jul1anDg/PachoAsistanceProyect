using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Pacho.Migrations
{
    /// <inheritdoc />
    public partial class AddIsActiveToAnswer : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_expert_answers_answer",
                table: "expert_answers");

            migrationBuilder.DropForeignKey(
                name: "FK_expert_answers_answers_AnswerId1",
                table: "expert_answers");

            migrationBuilder.DropIndex(
                name: "IX_expert_answers_AnswerId1",
                table: "expert_answers");

            migrationBuilder.DropColumn(
                name: "AnswerId1",
                table: "expert_answers");

            migrationBuilder.AddColumn<bool>(
                name: "IsActive",
                table: "answers",
                type: "bit",
                nullable: false,
                defaultValue: true);

            migrationBuilder.AddForeignKey(
                name: "FK_expert_answers_answers_answer_id",
                table: "expert_answers",
                column: "answer_id",
                principalTable: "answers",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_expert_answers_answers_answer_id",
                table: "expert_answers");

            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "answers");

            migrationBuilder.AddColumn<int>(
                name: "AnswerId1",
                table: "expert_answers",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_expert_answers_AnswerId1",
                table: "expert_answers",
                column: "AnswerId1");

            migrationBuilder.AddForeignKey(
                name: "FK_expert_answers_answer",
                table: "expert_answers",
                column: "answer_id",
                principalTable: "answers",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_expert_answers_answers_AnswerId1",
                table: "expert_answers",
                column: "AnswerId1",
                principalTable: "answers",
                principalColumn: "id");
        }
    }
}
