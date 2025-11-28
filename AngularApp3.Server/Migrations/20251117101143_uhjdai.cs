using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AngularApp3.Server.Migrations
{
    /// <inheritdoc />
    public partial class uhjdai : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Class_Schedules_ScheduleId",
                table: "Class");

            migrationBuilder.DropForeignKey(
                name: "FK_Class_Teachers_TutorId",
                table: "Class");

            migrationBuilder.DropForeignKey(
                name: "FK_Students_Class_ClassId",
                table: "Students");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Class",
                table: "Class");

            migrationBuilder.RenameTable(
                name: "Class",
                newName: "Classes");

            migrationBuilder.RenameIndex(
                name: "IX_Class_TutorId",
                table: "Classes",
                newName: "IX_Classes_TutorId");

            migrationBuilder.RenameIndex(
                name: "IX_Class_ScheduleId",
                table: "Classes",
                newName: "IX_Classes_ScheduleId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Classes",
                table: "Classes",
                column: "id");

            migrationBuilder.AddForeignKey(
                name: "FK_Classes_Schedules_ScheduleId",
                table: "Classes",
                column: "ScheduleId",
                principalTable: "Schedules",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Classes_Teachers_TutorId",
                table: "Classes",
                column: "TutorId",
                principalTable: "Teachers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Students_Classes_ClassId",
                table: "Students",
                column: "ClassId",
                principalTable: "Classes",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Classes_Schedules_ScheduleId",
                table: "Classes");

            migrationBuilder.DropForeignKey(
                name: "FK_Classes_Teachers_TutorId",
                table: "Classes");

            migrationBuilder.DropForeignKey(
                name: "FK_Students_Classes_ClassId",
                table: "Students");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Classes",
                table: "Classes");

            migrationBuilder.RenameTable(
                name: "Classes",
                newName: "Class");

            migrationBuilder.RenameIndex(
                name: "IX_Classes_TutorId",
                table: "Class",
                newName: "IX_Class_TutorId");

            migrationBuilder.RenameIndex(
                name: "IX_Classes_ScheduleId",
                table: "Class",
                newName: "IX_Class_ScheduleId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Class",
                table: "Class",
                column: "id");

            migrationBuilder.AddForeignKey(
                name: "FK_Class_Schedules_ScheduleId",
                table: "Class",
                column: "ScheduleId",
                principalTable: "Schedules",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Class_Teachers_TutorId",
                table: "Class",
                column: "TutorId",
                principalTable: "Teachers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Students_Class_ClassId",
                table: "Students",
                column: "ClassId",
                principalTable: "Class",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
