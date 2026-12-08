using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace StudentSystem.Migrations;

/// <inheritdoc />
public partial class _20261208155024_InitialCreate : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Courses",
            columns: table => new
            {
                courseId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                name = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                startDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                endDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                price = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Courses", x => x.courseId);
            });

        migrationBuilder.CreateTable(
            name: "Students",
            columns: table => new
            {
                studentId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                name = table.Column<string>(type: "nvarchar(100)", nullable: false),
                phoneNumber = table.Column<string>(type: "nvarchar(10)", nullable: true),
                registrationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                birthday = table.Column<DateTime>(type: "datetime2", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Students", x => x.studentId);
            });

        migrationBuilder.CreateTable(
            name: "Resources",
            columns: table => new
            {
                resourceId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                Url = table.Column<string>(type: "varchar(max)", unicode: false, nullable: false),
                resourceType = table.Column<int>(type: "int", nullable: false),
                courseId = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Resources", x => x.resourceId);
                table.ForeignKey(
                    name: "FK_Resources_Courses_courseId",
                    column: x => x.courseId,
                    principalTable: "Courses",
                    principalColumn: "courseId",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "Homeworks",
            columns: table => new
            {
                homeworkId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                content = table.Column<string>(type: "varchar(max)", unicode: false, nullable: false),
                contentType = table.Column<int>(type: "int", nullable: false),
                submissionDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                studentId = table.Column<int>(type: "int", nullable: false),
                courseId = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Homeworks", x => x.homeworkId);
                table.ForeignKey(
                    name: "FK_Homeworks_Courses_courseId",
                    column: x => x.courseId,
                    principalTable: "Courses",
                    principalColumn: "courseId",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_Homeworks_Students_studentId",
                    column: x => x.studentId,
                    principalTable: "Students",
                    principalColumn: "studentId",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "StudentCourses",
            columns: table => new
            {
                StudentId = table.Column<int>(type: "int", nullable: false),
                CourseId = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_StudentCourses", x => new { x.StudentId, x.CourseId });
                table.ForeignKey(
                    name: "FK_StudentCourses_Courses_CourseId",
                    column: x => x.CourseId,
                    principalTable: "Courses",
                    principalColumn: "courseId",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_StudentCourses_Students_StudentId",
                    column: x => x.StudentId,
                    principalTable: "Students",
                    principalColumn: "studentId",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_Homeworks_courseId",
            table: "Homeworks",
            column: "courseId");

        migrationBuilder.CreateIndex(
            name: "IX_Homeworks_studentId",
            table: "Homeworks",
            column: "studentId");

        migrationBuilder.CreateIndex(
            name: "IX_Resources_courseId",
            table: "Resources",
            column: "courseId");

        migrationBuilder.CreateIndex(
            name: "IX_StudentCourses_CourseId",
            table: "StudentCourses",
            column: "CourseId");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "Homeworks");

        migrationBuilder.DropTable(
            name: "Resources");

        migrationBuilder.DropTable(
            name: "StudentCourses");

        migrationBuilder.DropTable(
            name: "Courses");

        migrationBuilder.DropTable(
            name: "Students");
    }
}
