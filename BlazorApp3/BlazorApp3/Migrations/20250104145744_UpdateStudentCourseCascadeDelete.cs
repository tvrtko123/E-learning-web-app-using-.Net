using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BlazorApp3.Migrations
{
    /// <inheritdoc />
    public partial class UpdateStudentCourseCascadeDelete : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_StudentCourse_Courses",
                schema: "Activities",
                table: "StudentCourse");

            migrationBuilder.DropForeignKey(
                name: "FK_StudentCourse_Students",
                schema: "Activities",
                table: "StudentCourse");

            migrationBuilder.AddForeignKey(
                name: "FK_StudentCourse_Courses",
                schema: "Activities",
                table: "StudentCourse",
                column: "CourseID",
                principalSchema: "Activities",
                principalTable: "Courses",
                principalColumn: "IDCourse",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_StudentCourse_Students",
                schema: "Activities",
                table: "StudentCourse",
                column: "StudentID",
                principalSchema: "Activities",
                principalTable: "Students",
                principalColumn: "IDStudent",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_StudentCourse_Courses",
                schema: "Activities",
                table: "StudentCourse");

            migrationBuilder.DropForeignKey(
                name: "FK_StudentCourse_Students",
                schema: "Activities",
                table: "StudentCourse");

            migrationBuilder.AddForeignKey(
                name: "FK_StudentCourse_Courses",
                schema: "Activities",
                table: "StudentCourse",
                column: "CourseID",
                principalSchema: "Activities",
                principalTable: "Courses",
                principalColumn: "IDCourse");

            migrationBuilder.AddForeignKey(
                name: "FK_StudentCourse_Students",
                schema: "Activities",
                table: "StudentCourse",
                column: "StudentID",
                principalSchema: "Activities",
                principalTable: "Students",
                principalColumn: "IDStudent");
        }
    }
}
