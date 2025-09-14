using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Pacho.Migrations
{
    /// <inheritdoc />
    public partial class RemoveTreatmentsTableV2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "treatments");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "treatments",
                columns: table => new
                {
                    id_treatment = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    disease_id = table.Column<int>(type: "int", nullable: false),
                    expert_id = table.Column<int>(type: "int", nullable: false),
                    creation_date = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETDATE()"),
                    description = table.Column<string>(type: "varchar(1000)", unicode: false, maxLength: 1000, nullable: false),
                    dias_mejoria_visual = table.Column<int>(type: "int", nullable: true),
                    frequency = table.Column<string>(type: "varchar(255)", unicode: false, maxLength: 255, nullable: false),
                    precautions = table.Column<string>(type: "varchar(500)", unicode: false, maxLength: 500, nullable: false),
                    recommended_products = table.Column<string>(type: "varchar(500)", unicode: false, maxLength: 500, nullable: false),
                    status = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    treatment_type = table.Column<string>(type: "varchar(255)", unicode: false, maxLength: 255, nullable: false),
                    weather_conditions = table.Column<string>(type: "varchar(255)", unicode: false, maxLength: 255, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_treatments", x => x.id_treatment);
                    table.ForeignKey(
                        name: "FK_treatments_diseases",
                        column: x => x.disease_id,
                        principalTable: "Diseases",
                        principalColumn: "IdDisease",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_treatments_experts",
                        column: x => x.expert_id,
                        principalTable: "experts",
                        principalColumn: "id_expert",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_treatments_disease_id",
                table: "treatments",
                column: "disease_id");

            migrationBuilder.CreateIndex(
                name: "IX_treatments_expert_id",
                table: "treatments",
                column: "expert_id");
        }
    }
}
