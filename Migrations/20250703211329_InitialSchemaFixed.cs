using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Pacho.Migrations
{
    /// <inheritdoc />
    public partial class InitialSchemaFixed : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "questions",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    question_text = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    created_at = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETDATE()"),
                    order_position = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_questions", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "roles",
                columns: table => new
                {
                    id_role = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    name = table.Column<string>(type: "varchar(255)", unicode: false, maxLength: 255, nullable: false),
                    description = table.Column<string>(type: "varchar(500)", unicode: false, maxLength: 500, nullable: true),
                    permits = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    asset = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__roles__3D48441DF2A1926F", x => x.id_role);
                });

            migrationBuilder.CreateTable(
                name: "users_bot",
                columns: table => new
                {
                    id_userbot = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    telegram_id = table.Column<string>(type: "varchar(255)", unicode: false, maxLength: 255, nullable: false),
                    phone = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: true),
                    total_diagnoses = table.Column<int>(type: "int", nullable: true, defaultValue: 0)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__users_bo__576DE3F22289DEB1", x => x.id_userbot);
                });

            migrationBuilder.CreateTable(
                name: "answers",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    answer_text = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    is_correct = table.Column<bool>(type: "bit", nullable: false),
                    question_id = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_answers", x => x.id);
                    table.ForeignKey(
                        name: "FK_answers_questions_question_id",
                        column: x => x.question_id,
                        principalTable: "questions",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "users",
                columns: table => new
                {
                    id_user = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    email = table.Column<string>(type: "varchar(255)", unicode: false, maxLength: 255, nullable: false),
                    password_hash = table.Column<string>(type: "varchar(255)", unicode: false, maxLength: 255, nullable: false),
                    name = table.Column<string>(type: "varchar(255)", unicode: false, maxLength: 255, nullable: false),
                    last_name = table.Column<string>(type: "varchar(255)", unicode: false, maxLength: 255, nullable: false),
                    role = table.Column<int>(type: "int", nullable: false),
                    status = table.Column<int>(type: "int", nullable: true, defaultValue: 1),
                    registration_date = table.Column<DateTime>(type: "datetime2", nullable: true, defaultValueSql: "(getdate())"),
                    last_access = table.Column<DateTime>(type: "datetime2", nullable: true),
                    recovery_token = table.Column<string>(type: "varchar(255)", unicode: false, maxLength: 255, nullable: true),
                    retoken_expiration_date = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__users__D2D1463703FD77E4", x => x.id_user);
                    table.ForeignKey(
                        name: "FK_users_role",
                        column: x => x.role,
                        principalTable: "roles",
                        principalColumn: "id_role");
                });

            migrationBuilder.CreateTable(
                name: "experts",
                columns: table => new
                {
                    id_expert = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    user_id = table.Column<int>(type: "int", nullable: false),
                    experience_type = table.Column<string>(type: "varchar(255)", unicode: false, maxLength: 255, nullable: true),
                    experience_years = table.Column<decimal>(type: "decimal(5,2)", nullable: true),
                    test_state = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true, defaultValue: "pendiente"),
                    test_grade = table.Column<double>(type: "float", nullable: true),
                    approval_date = table.Column<DateTime>(type: "datetime2", nullable: true),
                    platform_grade = table.Column<double>(type: "float", nullable: true),
                    treatments_total = table.Column<int>(type: "int", nullable: true, defaultValue: 0),
                    confidence_level = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true, defaultValue: "nuevo")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__experts__4C8219E6C15E02A7", x => x.id_expert);
                    table.ForeignKey(
                        name: "FK_experts_user",
                        column: x => x.user_id,
                        principalTable: "users",
                        principalColumn: "id_user");
                });

            migrationBuilder.CreateTable(
                name: "expert_answers",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    expert_id = table.Column<int>(type: "int", nullable: false),
                    question_id = table.Column<int>(type: "int", nullable: false),
                    answer_id = table.Column<int>(type: "int", nullable: false),
                    answered_at = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETDATE()"),
                    AnswerId1 = table.Column<int>(type: "int", nullable: true),
                    ExpertIdExpert = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_expert_answers", x => x.id);
                    table.ForeignKey(
                        name: "FK_expert_answers_answer",
                        column: x => x.answer_id,
                        principalTable: "answers",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_expert_answers_answers_AnswerId1",
                        column: x => x.AnswerId1,
                        principalTable: "answers",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK_expert_answers_expert",
                        column: x => x.expert_id,
                        principalTable: "experts",
                        principalColumn: "id_expert",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_expert_answers_experts_ExpertIdExpert",
                        column: x => x.ExpertIdExpert,
                        principalTable: "experts",
                        principalColumn: "id_expert");
                    table.ForeignKey(
                        name: "FK_expert_answers_question",
                        column: x => x.question_id,
                        principalTable: "questions",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_answers_question_id",
                table: "answers",
                column: "question_id");

            migrationBuilder.CreateIndex(
                name: "IX_expert_answers_answer_id",
                table: "expert_answers",
                column: "answer_id");

            migrationBuilder.CreateIndex(
                name: "IX_expert_answers_AnswerId1",
                table: "expert_answers",
                column: "AnswerId1");

            migrationBuilder.CreateIndex(
                name: "IX_expert_answers_expert_id",
                table: "expert_answers",
                column: "expert_id");

            migrationBuilder.CreateIndex(
                name: "IX_expert_answers_ExpertIdExpert",
                table: "expert_answers",
                column: "ExpertIdExpert");

            migrationBuilder.CreateIndex(
                name: "IX_expert_answers_question_id",
                table: "expert_answers",
                column: "question_id");

            migrationBuilder.CreateIndex(
                name: "IX_experts_approval_date",
                table: "experts",
                column: "approval_date");

            migrationBuilder.CreateIndex(
                name: "IX_experts_test_state",
                table: "experts",
                column: "test_state");

            migrationBuilder.CreateIndex(
                name: "IX_experts_user_id",
                table: "experts",
                column: "user_id");

            migrationBuilder.CreateIndex(
                name: "UQ_experts_user",
                table: "experts",
                column: "user_id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_roles_name",
                table: "roles",
                column: "name");

            migrationBuilder.CreateIndex(
                name: "IX_users_email",
                table: "users",
                column: "email");

            migrationBuilder.CreateIndex(
                name: "IX_users_last_access",
                table: "users",
                column: "last_access");

            migrationBuilder.CreateIndex(
                name: "IX_users_name_lastname",
                table: "users",
                columns: new[] { "name", "last_name" });

            migrationBuilder.CreateIndex(
                name: "IX_users_registration_date",
                table: "users",
                column: "registration_date");

            migrationBuilder.CreateIndex(
                name: "IX_users_role",
                table: "users",
                column: "role");

            migrationBuilder.CreateIndex(
                name: "IX_users_status",
                table: "users",
                column: "status");

            migrationBuilder.CreateIndex(
                name: "UQ__users__AB6E616470D67EA6",
                table: "users",
                column: "email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_users_bot_telegram_id",
                table: "users_bot",
                column: "telegram_id");

            migrationBuilder.CreateIndex(
                name: "UQ__users_bo__0CB40226A236799C",
                table: "users_bot",
                column: "telegram_id",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "expert_answers");

            migrationBuilder.DropTable(
                name: "users_bot");

            migrationBuilder.DropTable(
                name: "answers");

            migrationBuilder.DropTable(
                name: "experts");

            migrationBuilder.DropTable(
                name: "questions");

            migrationBuilder.DropTable(
                name: "users");

            migrationBuilder.DropTable(
                name: "roles");
        }
    }
}
