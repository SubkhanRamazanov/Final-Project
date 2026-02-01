using Microsoft.EntityFrameworkCore.Migrations;

namespace SIS.Data.Migrations
{
    public partial class mig_5 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Exams_Evaluations_EvaluationId",
                table: "Exams");

            migrationBuilder.DropIndex(
                name: "IX_Exams_EvaluationId",
                table: "Exams");

            migrationBuilder.DropColumn(
                name: "EvaluationId",
                table: "Exams");

            migrationBuilder.AddColumn<int>(
                name: "ExamId",
                table: "Evaluations",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Evaluations_ExamId",
                table: "Evaluations",
                column: "ExamId");

            migrationBuilder.AddForeignKey(
                name: "FK_Evaluations_Exams_ExamId",
                table: "Evaluations",
                column: "ExamId",
                principalTable: "Exams",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Evaluations_Exams_ExamId",
                table: "Evaluations");

            migrationBuilder.DropIndex(
                name: "IX_Evaluations_ExamId",
                table: "Evaluations");

            migrationBuilder.DropColumn(
                name: "ExamId",
                table: "Evaluations");

            migrationBuilder.AddColumn<int>(
                name: "EvaluationId",
                table: "Exams",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Exams_EvaluationId",
                table: "Exams",
                column: "EvaluationId",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Exams_Evaluations_EvaluationId",
                table: "Exams",
                column: "EvaluationId",
                principalTable: "Evaluations",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
