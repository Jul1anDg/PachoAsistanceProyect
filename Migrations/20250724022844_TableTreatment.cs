using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Pacho.Migrations
{
    /// <inheritdoc />
    public partial class TableTreatment : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_Diseases",
                table: "Diseases");

            migrationBuilder.RenameTable(
                name: "Diseases",
                newName: "diseases");

            migrationBuilder.RenameColumn(
                name: "Symptoms",
                table: "diseases",
                newName: "symptoms");

            migrationBuilder.RenameColumn(
                name: "Description",
                table: "diseases",
                newName: "description");

            migrationBuilder.RenameColumn(
                name: "Conditions",
                table: "diseases",
                newName: "conditions");

            migrationBuilder.RenameColumn(
                name: "Asset",
                table: "diseases",
                newName: "asset");

            migrationBuilder.RenameColumn(
                name: "TreatmentsTotal",
                table: "diseases",
                newName: "treatments_total");

            migrationBuilder.RenameColumn(
                name: "ScientificName",
                table: "diseases",
                newName: "scientific_name");

            migrationBuilder.RenameColumn(
                name: "ReferenceImage",
                table: "diseases",
                newName: "reference_image");

            migrationBuilder.RenameColumn(
                name: "CreationDate",
                table: "diseases",
                newName: "creation_date");

            migrationBuilder.RenameColumn(
                name: "CommonName",
                table: "diseases",
                newName: "common_name");

            migrationBuilder.RenameColumn(
                name: "IdDisease",
                table: "diseases",
                newName: "id_disease");

            migrationBuilder.AlterColumn<string>(
                name: "symptoms",
                table: "diseases",
                type: "varchar(1000)",
                unicode: false,
                maxLength: 1000,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "description",
                table: "diseases",
                type: "varchar(1000)",
                unicode: false,
                maxLength: 1000,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "conditions",
                table: "diseases",
                type: "varchar(500)",
                unicode: false,
                maxLength: 500,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<bool>(
                name: "asset",
                table: "diseases",
                type: "bit",
                nullable: false,
                defaultValue: true,
                oldClrType: typeof(bool),
                oldType: "bit");

            migrationBuilder.AlterColumn<int>(
                name: "treatments_total",
                table: "diseases",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<string>(
                name: "scientific_name",
                table: "diseases",
                type: "varchar(200)",
                unicode: false,
                maxLength: 200,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "reference_image",
                table: "diseases",
                type: "varchar(500)",
                unicode: false,
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "creation_date",
                table: "diseases",
                type: "datetime2",
                nullable: false,
                defaultValueSql: "(getdate())",
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AlterColumn<string>(
                name: "common_name",
                table: "diseases",
                type: "varchar(200)",
                unicode: false,
                maxLength: 200,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddPrimaryKey(
                name: "PK_diseases",
                table: "diseases",
                column: "id_disease");

            migrationBuilder.CreateTable(
                name: "treatments",
                columns: table => new
                {
                    id_treatment = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    disease_id = table.Column<int>(type: "int", nullable: false),
                    expert_id = table.Column<int>(type: "int", nullable: false),
                    treatment_type = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: false),
                    description = table.Column<string>(type: "varchar(1000)", unicode: false, maxLength: 1000, nullable: false),
                    recommended_products = table.Column<string>(type: "varchar(500)", unicode: false, maxLength: 500, nullable: true),
                    frequency = table.Column<string>(type: "varchar(200)", unicode: false, maxLength: 200, nullable: true),
                    precautions = table.Column<string>(type: "varchar(500)", unicode: false, maxLength: 500, nullable: true),
                    weather_conditions = table.Column<string>(type: "varchar(200)", unicode: false, maxLength: 200, nullable: true),
                    dias_mejoria_visual = table.Column<int>(type: "int", nullable: true),
                    status = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    creation_date = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "(getdate())")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_treatments", x => x.id_treatment);
                    table.ForeignKey(
                        name: "FK_treatments_disease",
                        column: x => x.disease_id,
                        principalTable: "diseases",
                        principalColumn: "id_disease",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_treatments_expert",
                        column: x => x.expert_id,
                        principalTable: "experts",
                        principalColumn: "id_expert",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_diseases_asset",
                table: "diseases",
                column: "asset");

            migrationBuilder.CreateIndex(
                name: "IX_diseases_common_name",
                table: "diseases",
                column: "common_name");

            migrationBuilder.CreateIndex(
                name: "IX_diseases_creation_date",
                table: "diseases",
                column: "creation_date");

            migrationBuilder.CreateIndex(
                name: "IX_treatments_creation_date",
                table: "treatments",
                column: "creation_date");

            migrationBuilder.CreateIndex(
                name: "IX_treatments_disease_id",
                table: "treatments",
                column: "disease_id");

            migrationBuilder.CreateIndex(
                name: "IX_treatments_expert_id",
                table: "treatments",
                column: "expert_id");

            migrationBuilder.CreateIndex(
                name: "IX_treatments_expert_status",
                table: "treatments",
                columns: new[] { "expert_id", "status" });

            migrationBuilder.CreateIndex(
                name: "IX_treatments_status",
                table: "treatments",
                column: "status");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "treatments");

            migrationBuilder.DropPrimaryKey(
                name: "PK_diseases",
                table: "diseases");

            migrationBuilder.DropIndex(
                name: "IX_diseases_asset",
                table: "diseases");

            migrationBuilder.DropIndex(
                name: "IX_diseases_common_name",
                table: "diseases");

            migrationBuilder.DropIndex(
                name: "IX_diseases_creation_date",
                table: "diseases");

            migrationBuilder.RenameTable(
                name: "diseases",
                newName: "Diseases");

            migrationBuilder.RenameColumn(
                name: "symptoms",
                table: "Diseases",
                newName: "Symptoms");

            migrationBuilder.RenameColumn(
                name: "description",
                table: "Diseases",
                newName: "Description");

            migrationBuilder.RenameColumn(
                name: "conditions",
                table: "Diseases",
                newName: "Conditions");

            migrationBuilder.RenameColumn(
                name: "asset",
                table: "Diseases",
                newName: "Asset");

            migrationBuilder.RenameColumn(
                name: "treatments_total",
                table: "Diseases",
                newName: "TreatmentsTotal");

            migrationBuilder.RenameColumn(
                name: "scientific_name",
                table: "Diseases",
                newName: "ScientificName");

            migrationBuilder.RenameColumn(
                name: "reference_image",
                table: "Diseases",
                newName: "ReferenceImage");

            migrationBuilder.RenameColumn(
                name: "creation_date",
                table: "Diseases",
                newName: "CreationDate");

            migrationBuilder.RenameColumn(
                name: "common_name",
                table: "Diseases",
                newName: "CommonName");

            migrationBuilder.RenameColumn(
                name: "id_disease",
                table: "Diseases",
                newName: "IdDisease");

            migrationBuilder.AlterColumn<string>(
                name: "Symptoms",
                table: "Diseases",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "varchar(1000)",
                oldUnicode: false,
                oldMaxLength: 1000);

            migrationBuilder.AlterColumn<string>(
                name: "Description",
                table: "Diseases",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "varchar(1000)",
                oldUnicode: false,
                oldMaxLength: 1000);

            migrationBuilder.AlterColumn<string>(
                name: "Conditions",
                table: "Diseases",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "varchar(500)",
                oldUnicode: false,
                oldMaxLength: 500);

            migrationBuilder.AlterColumn<bool>(
                name: "Asset",
                table: "Diseases",
                type: "bit",
                nullable: false,
                oldClrType: typeof(bool),
                oldType: "bit",
                oldDefaultValue: true);

            migrationBuilder.AlterColumn<int>(
                name: "TreatmentsTotal",
                table: "Diseases",
                type: "int",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int",
                oldDefaultValue: 0);

            migrationBuilder.AlterColumn<string>(
                name: "ScientificName",
                table: "Diseases",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "varchar(200)",
                oldUnicode: false,
                oldMaxLength: 200);

            migrationBuilder.AlterColumn<string>(
                name: "ReferenceImage",
                table: "Diseases",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "varchar(500)",
                oldUnicode: false,
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "CreationDate",
                table: "Diseases",
                type: "datetime2",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldDefaultValueSql: "(getdate())");

            migrationBuilder.AlterColumn<string>(
                name: "CommonName",
                table: "Diseases",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "varchar(200)",
                oldUnicode: false,
                oldMaxLength: 200);

            migrationBuilder.AddPrimaryKey(
                name: "PK_Diseases",
                table: "Diseases",
                column: "IdDisease");
        }
    }
}
