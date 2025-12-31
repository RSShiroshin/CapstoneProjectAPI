using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ELP_DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class DepartmentForLessonPlan : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<int>(
                name: "subject_id",
                table: "lesson_plan",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<int>(
                name: "department_id",
                table: "lesson_plan",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.UpdateData(
                table: "lesson_plan",
                keyColumn: "id",
                keyValue: 1,
                columns: new[] { "create_at", "department_id" },
                values: new object[] { new DateTime(2024, 3, 5, 17, 10, 49, 447, DateTimeKind.Local).AddTicks(6465), 0 });

            migrationBuilder.UpdateData(
                table: "school",
                keyColumn: "id",
                keyValue: 1,
                column: "create_at",
                value: new DateTime(2024, 3, 5, 17, 10, 49, 447, DateTimeKind.Local).AddTicks(6312));

            migrationBuilder.UpdateData(
                table: "user",
                keyColumn: "id",
                keyValue: 1,
                column: "create_at",
                value: new DateTime(2024, 3, 5, 17, 10, 49, 447, DateTimeKind.Local).AddTicks(6362));

            migrationBuilder.UpdateData(
                table: "user",
                keyColumn: "id",
                keyValue: 2,
                column: "create_at",
                value: new DateTime(2024, 3, 5, 17, 10, 49, 447, DateTimeKind.Local).AddTicks(6367));

            migrationBuilder.UpdateData(
                table: "user",
                keyColumn: "id",
                keyValue: 3,
                column: "create_at",
                value: new DateTime(2024, 3, 5, 17, 10, 49, 447, DateTimeKind.Local).AddTicks(6369));

            migrationBuilder.AddForeignKey(
                name: "FK__lesson_pl__depart__35509",
                table: "lesson_plan",
                column: "subject_id",
                principalTable: "department",
                principalColumn: "id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK__lesson_pl__depart__35509",
                table: "lesson_plan");

            migrationBuilder.DropColumn(
                name: "department_id",
                table: "lesson_plan");

            migrationBuilder.AlterColumn<int>(
                name: "subject_id",
                table: "lesson_plan",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.UpdateData(
                table: "lesson_plan",
                keyColumn: "id",
                keyValue: 1,
                column: "create_at",
                value: new DateTime(2024, 3, 5, 16, 7, 9, 975, DateTimeKind.Local).AddTicks(3683));

            migrationBuilder.UpdateData(
                table: "school",
                keyColumn: "id",
                keyValue: 1,
                column: "create_at",
                value: new DateTime(2024, 3, 5, 16, 7, 9, 975, DateTimeKind.Local).AddTicks(3331));

            migrationBuilder.UpdateData(
                table: "user",
                keyColumn: "id",
                keyValue: 1,
                column: "create_at",
                value: new DateTime(2024, 3, 5, 16, 7, 9, 975, DateTimeKind.Local).AddTicks(3503));

            migrationBuilder.UpdateData(
                table: "user",
                keyColumn: "id",
                keyValue: 2,
                column: "create_at",
                value: new DateTime(2024, 3, 5, 16, 7, 9, 975, DateTimeKind.Local).AddTicks(3510));

            migrationBuilder.UpdateData(
                table: "user",
                keyColumn: "id",
                keyValue: 3,
                column: "create_at",
                value: new DateTime(2024, 3, 5, 16, 7, 9, 975, DateTimeKind.Local).AddTicks(3514));
        }
    }
}