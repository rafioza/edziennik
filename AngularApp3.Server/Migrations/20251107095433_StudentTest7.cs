using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AngularApp3.Server.Migrations
{
    /// <inheritdoc />
    public partial class StudentTest7 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Students_Class_ClassId",
                table: "Students");

            migrationBuilder.RenameColumn(
                name: "ClassId",
                table: "Students",
                newName: "Classid");

            migrationBuilder.RenameIndex(
                name: "IX_Students_ClassId",
                table: "Students",
                newName: "IX_Students_Classid");

            migrationBuilder.AddForeignKey(
                name: "FK_Students_Class_Classid",
                table: "Students",
                column: "Classid",
                principalTable: "Class",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Students_Class_Classid",
                table: "Students");

            migrationBuilder.RenameColumn(
                name: "Classid",
                table: "Students",
                newName: "ClassId");

            migrationBuilder.RenameIndex(
                name: "IX_Students_Classid",
                table: "Students",
                newName: "IX_Students_ClassId");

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
