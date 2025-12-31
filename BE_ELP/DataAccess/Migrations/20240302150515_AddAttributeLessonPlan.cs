using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ELP_DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class AddAttributeLessonPlan : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<int>(
                name: "lesson_id",
                table: "lesson_plan",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<string>(
                name: "lesson_plan_name",
                table: "lesson_plan",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "saved_name",
                table: "lesson_plan",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.UpdateData(
                table: "lesson_plan",
                keyColumn: "id",
                keyValue: 1,
                columns: new[] { "create_at", "saved_name", "lesson_plan_name" },
                values: new object[] { new DateTime(2024, 3, 2, 22, 5, 15, 179, DateTimeKind.Local).AddTicks(4118), "Sample", "Sample" });

            migrationBuilder.UpdateData(
                table: "school",
                keyColumn: "id",
                keyValue: 1,
                column: "create_at",
                value: new DateTime(2024, 3, 2, 22, 5, 15, 179, DateTimeKind.Local).AddTicks(3905));

            migrationBuilder.UpdateData(
                table: "user",
                keyColumn: "id",
                keyValue: 1,
                column: "create_at",
                value: new DateTime(2024, 3, 2, 22, 5, 15, 179, DateTimeKind.Local).AddTicks(3968));

            migrationBuilder.UpdateData(
                table: "user",
                keyColumn: "id",
                keyValue: 2,
                column: "create_at",
                value: new DateTime(2024, 3, 2, 22, 5, 15, 179, DateTimeKind.Local).AddTicks(3973));

            migrationBuilder.UpdateData(
                table: "user",
                keyColumn: "id",
                keyValue: 3,
                column: "create_at",
                value: new DateTime(2024, 3, 2, 22, 5, 15, 179, DateTimeKind.Local).AddTicks(3976));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "lesson_plan_name",
                table: "lesson_plan");

            migrationBuilder.DropColumn(
                name: "saved_name",
                table: "lesson_plan");

            migrationBuilder.AlterColumn<int>(
                name: "lesson_id",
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
                value: new DateTime(2024, 2, 28, 21, 55, 50, 773, DateTimeKind.Local).AddTicks(6583));

            migrationBuilder.UpdateData(
                table: "school",
                keyColumn: "id",
                keyValue: 1,
                column: "create_at",
                value: new DateTime(2024, 2, 28, 21, 55, 50, 773, DateTimeKind.Local).AddTicks(6438));

            migrationBuilder.UpdateData(
                table: "user",
                keyColumn: "id",
                keyValue: 1,
                column: "create_at",
                value: new DateTime(2024, 2, 28, 21, 55, 50, 773, DateTimeKind.Local).AddTicks(6484));

            migrationBuilder.UpdateData(
                table: "user",
                keyColumn: "id",
                keyValue: 2,
                column: "create_at",
                value: new DateTime(2024, 2, 28, 21, 55, 50, 773, DateTimeKind.Local).AddTicks(6487));

            migrationBuilder.UpdateData(
                table: "user",
                keyColumn: "id",
                keyValue: 3,
                column: "create_at",
                value: new DateTime(2024, 2, 28, 21, 55, 50, 773, DateTimeKind.Local).AddTicks(6489));
        }
    }
}