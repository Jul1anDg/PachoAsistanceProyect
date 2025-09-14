using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Pacho.Migrations
{
    /// <inheritdoc />
    public partial class AddRandomForest : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "diagnostic_questions",
                columns: table => new
                {
                    id_question = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    question_text = table.Column<string>(type: "varchar(255)", unicode: false, maxLength: 255, nullable: false),
                    question_order = table.Column<int>(type: "int", nullable: false),
                    created_at = table.Column<DateTime>(type: "datetime2", nullable: true, defaultValueSql: "SYSUTCDATETIME()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_diagnostic_questions", x => x.id_question);
                });

            migrationBuilder.CreateTable(
                name: "diagnostic_answers",
                columns: table => new
                {
                    id_answer = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    question_id = table.Column<int>(type: "int", nullable: false),
                    answer_order = table.Column<int>(type: "int", nullable: false),
                    answer_text = table.Column<string>(type: "varchar(200)", unicode: false, maxLength: 200, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_diagnostic_answers", x => x.id_answer);
                    table.CheckConstraint("CK_diag_answers_order", "[answer_order] IN (1,2)");
                    table.CheckConstraint("CK_diag_answers_text", "[answer_text] IN ('Yes','No')");
                    table.ForeignKey(
                        name: "FK_diagnostic_answers_diagnostic_questions_question_id",
                        column: x => x.question_id,
                        principalTable: "diagnostic_questions",
                        principalColumn: "id_question",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "diagnostic_questions",
                columns: new[] { "id_question", "question_order", "question_text" },
                values: new object[,]
                {
                    { 1, 1, "Question 1" },
                    { 2, 2, "Question 2" },
                    { 3, 3, "Question 3" },
                    { 4, 4, "Question 4" },
                    { 5, 5, "Question 5" },
                    { 6, 6, "Question 6" },
                    { 7, 7, "Question 7" },
                    { 8, 8, "Question 8" },
                    { 9, 9, "Question 9" },
                    { 10, 10, "Question 10" }
                });

            migrationBuilder.InsertData(
                table: "diagnostic_answers",
                columns: new[] { "id_answer", "answer_order", "answer_text", "question_id" },
                values: new object[,]
                {
                    { 1, 1, "Yes", 1 },
                    { 2, 2, "No", 1 },
                    { 3, 1, "Yes", 2 },
                    { 4, 2, "No", 2 },
                    { 5, 1, "Yes", 3 },
                    { 6, 2, "No", 3 },
                    { 7, 1, "Yes", 4 },
                    { 8, 2, "No", 4 },
                    { 9, 1, "Yes", 5 },
                    { 10, 2, "No", 5 },
                    { 11, 1, "Yes", 6 },
                    { 12, 2, "No", 6 },
                    { 13, 1, "Yes", 7 },
                    { 14, 2, "No", 7 },
                    { 15, 1, "Yes", 8 },
                    { 16, 2, "No", 8 },
                    { 17, 1, "Yes", 9 },
                    { 18, 2, "No", 9 },
                    { 19, 1, "Yes", 10 },
                    { 20, 2, "No", 10 }
                });


            // Trigger: exactamente 2 respuestas (Yes/No) por pregunta
            migrationBuilder.Sql(@"
IF OBJECT_ID('TR_diagnostic_answers_enforce_pair','TR') IS NOT NULL
    DROP TRIGGER TR_diagnostic_answers_enforce_pair;
GO
CREATE TRIGGER TR_diagnostic_answers_enforce_pair
ON dbo.diagnostic_answers
AFTER INSERT, UPDATE, DELETE
AS
BEGIN
  SET NOCOUNT ON;

  ;WITH q AS (
    SELECT question_id FROM inserted
    UNION
    SELECT question_id FROM deleted
  )
  SELECT DISTINCT question_id INTO #q FROM q;

  -- EXACTAMENTE 2 respuestas por pregunta
  IF EXISTS (
    SELECT 1
    FROM #q t
    CROSS APPLY (SELECT COUNT(*) AS cnt FROM dbo.diagnostic_answers a WHERE a.question_id = t.question_id) x
    WHERE x.cnt <> 2
  )
  BEGIN
    RAISERROR('Each question must have exactly two answers.', 16, 1);
    ROLLBACK TRANSACTION; RETURN;
  END

  -- Deben existir Yes y No
  IF EXISTS (
    SELECT 1
    FROM #q t
    WHERE NOT EXISTS (SELECT 1 FROM dbo.diagnostic_answers a WHERE a.question_id=t.question_id AND a.answer_text='Yes')
       OR NOT EXISTS (SELECT 1 FROM dbo.diagnostic_answers a WHERE a.question_id=t.question_id AND a.answer_text='No')
  )
  BEGIN
    RAISERROR('Answers must be Yes and No.', 16, 1);
    ROLLBACK TRANSACTION; RETURN;
  END

  -- Órdenes 1 y 2
  IF EXISTS (
    SELECT 1
    FROM #q t
    WHERE NOT EXISTS (SELECT 1 FROM dbo.diagnostic_answers a WHERE a.question_id=t.question_id AND a.answer_order=1)
       OR NOT EXISTS (SELECT 1 FROM dbo.diagnostic_answers a WHERE a.question_id=t.question_id AND a.answer_order=2)
  )
  BEGIN
    RAISERROR('Answer orders must be 1 and 2.', 16, 1);
    ROLLBACK TRANSACTION; RETURN;
  END
END
");
        
        migrationBuilder.CreateIndex(
                name: "UX_diag_answers_qid_order",
                table: "diagnostic_answers",
                columns: new[] { "question_id", "answer_order" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "UX_diag_answers_qid_text",
                table: "diagnostic_answers",
                columns: new[] { "question_id", "answer_text" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "UX_diag_questions_order",
                table: "diagnostic_questions",
                column: "question_order",
                unique: true);
        }



        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Primero cae el trigger (si existe)
            migrationBuilder.Sql(@"
IF OBJECT_ID('TR_diagnostic_answers_enforce_pair','TR') IS NOT NULL
    DROP TRIGGER TR_diagnostic_answers_enforce_pair;
");
            migrationBuilder.DropTable(
                name: "diagnostic_answers");

            migrationBuilder.DropTable(
                name: "diagnostic_questions");
        }
    }
}
