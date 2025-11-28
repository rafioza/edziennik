using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AngularApp3.Server.Migrations
{
    /// <inheritdoc />
    public partial class Nazwa7 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Lessons_Schedules_ScheduleId",
                table: "Lessons");

            migrationBuilder.DropForeignKey(
                name: "FK_Lessons_Schedules_ScheduleId1",
                table: "Lessons");

            migrationBuilder.DropForeignKey(
                name: "FK_Lessons_Schedules_ScheduleId2",
                table: "Lessons");

            migrationBuilder.DropForeignKey(
                name: "FK_Lessons_Schedules_ScheduleId3",
                table: "Lessons");

            migrationBuilder.DropForeignKey(
                name: "FK_Lessons_Schedules_ScheduleId4",
                table: "Lessons");

            migrationBuilder.DropIndex(
                name: "IX_Lessons_ScheduleId1",
                table: "Lessons");

            migrationBuilder.DropIndex(
                name: "IX_Lessons_ScheduleId2",
                table: "Lessons");

            migrationBuilder.DropIndex(
                name: "IX_Lessons_ScheduleId3",
                table: "Lessons");

            migrationBuilder.DropIndex(
                name: "IX_Lessons_ScheduleId4",
                table: "Lessons");

            migrationBuilder.DropColumn(
                name: "ScheduleId1",
                table: "Lessons");

            migrationBuilder.DropColumn(
                name: "ScheduleId2",
                table: "Lessons");

            migrationBuilder.DropColumn(
                name: "ScheduleId3",
                table: "Lessons");

            migrationBuilder.DropColumn(
                name: "ScheduleId4",
                table: "Lessons");

            migrationBuilder.AddColumn<string>(
                name: "GroupName",
                table: "Schedules",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AlterColumn<int>(
                name: "ScheduleId",
                table: "Lessons",
                type: "integer",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AddColumn<int>(
                name: "DayOfWeek",
                table: "Lessons",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddForeignKey(
                name: "FK_Lessons_Schedules_ScheduleId",
                table: "Lessons",
                column: "ScheduleId",
                principalTable: "Schedules",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Lessons_Schedules_ScheduleId",
                table: "Lessons");

            migrationBuilder.DropColumn(
                name: "GroupName",
                table: "Schedules");

            migrationBuilder.DropColumn(
                name: "DayOfWeek",
                table: "Lessons");

            migrationBuilder.AlterColumn<int>(
                name: "ScheduleId",
                table: "Lessons",
                type: "integer",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer");

            migrationBuilder.AddColumn<int>(
                name: "ScheduleId1",
                table: "Lessons",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ScheduleId2",
                table: "Lessons",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ScheduleId3",
                table: "Lessons",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ScheduleId4",
                table: "Lessons",
                type: "integer",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Lessons_ScheduleId1",
                table: "Lessons",
                column: "ScheduleId1");

            migrationBuilder.CreateIndex(
                name: "IX_Lessons_ScheduleId2",
                table: "Lessons",
                column: "ScheduleId2");

            migrationBuilder.CreateIndex(
                name: "IX_Lessons_ScheduleId3",
                table: "Lessons",
                column: "ScheduleId3");

            migrationBuilder.CreateIndex(
                name: "IX_Lessons_ScheduleId4",
                table: "Lessons",
                column: "ScheduleId4");

            migrationBuilder.AddForeignKey(
                name: "FK_Lessons_Schedules_ScheduleId",
                table: "Lessons",
                column: "ScheduleId",
                principalTable: "Schedules",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Lessons_Schedules_ScheduleId1",
                table: "Lessons",
                column: "ScheduleId1",
                principalTable: "Schedules",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Lessons_Schedules_ScheduleId2",
                table: "Lessons",
                column: "ScheduleId2",
                principalTable: "Schedules",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Lessons_Schedules_ScheduleId3",
                table: "Lessons",
                column: "ScheduleId3",
                principalTable: "Schedules",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Lessons_Schedules_ScheduleId4",
                table: "Lessons",
                column: "ScheduleId4",
                principalTable: "Schedules",
                principalColumn: "Id");
        }
    }
}
