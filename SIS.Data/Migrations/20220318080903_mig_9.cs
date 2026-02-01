using Microsoft.EntityFrameworkCore.Migrations;

namespace SIS.Data.Migrations
{
    public partial class mig_9 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Point",
                table: "Exams");

            migrationBuilder.AddColumn<double>(
                name: "Point",
                table: "UserExams",
                nullable: false,
                defaultValue: 0.0);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Point",
                table: "UserExams");

            migrationBuilder.AddColumn<double>(
                name: "Point",
                table: "Exams",
                type: "float",
                nullable: false,
                defaultValue: 0.0);
        }
    }
}
