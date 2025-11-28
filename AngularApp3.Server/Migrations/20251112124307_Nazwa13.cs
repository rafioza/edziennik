using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AngularApp3.Server.Migrations
{
    /// <inheritdoc />
    public partial class Nazwa13 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Schedules_Class_ClassId",
                table: "Schedules");

            migrationBuilder.DropIndex(
                name: "IX_Schedules_ClassId",
                table: "Schedules");

            migrationBuilder.AddColumn<int>(
                name: "ScheduleId",
                table: "Class",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Class_ScheduleId",
                table: "Class",
                column: "ScheduleId",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Class_Schedules_ScheduleId",
                table: "Class",
                column: "ScheduleId",
                principalTable: "Schedules",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Class_Schedules_ScheduleId",
                table: "Class");

            migrationBuilder.DropIndex(
                name: "IX_Class_ScheduleId",
                table: "Class");

            migrationBuilder.DropColumn(
                name: "ScheduleId",
                table: "Class");

            migrationBuilder.CreateIndex(
                name: "IX_Schedules_ClassId",
                table: "Schedules",
                column: "ClassId");

            migrationBuilder.AddForeignKey(
                name: "FK_Schedules_Class_ClassId",
                table: "Schedules",
                column: "ClassId",
                principalTable: "Class",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
