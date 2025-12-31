using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ELP_DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class FileExtensionForLessonPlan : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "file_extension",
                table: "lesson_plan",
                type: "nvarchar(10)",
                maxLength: 10,
                nullable: true);

            migrationBuilder.UpdateData(
                table: "lesson_plan",
                keyColumn: "id",
                keyValue: 1,
                columns: new[] { "create_at", "file_extension" },
                values: new object[] { new DateTime(2024, 3, 5, 16, 7, 9, 975, DateTimeKind.Local).AddTicks(3683), null });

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

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "file_extension",
                table: "lesson_plan");

            migrationBuilder.UpdateData(
                table: "lesson_plan",
                keyColumn: "id",
                keyValue: 1,
                column: "create_at",
                value: new DateTime(2024, 3, 5, 3, 19, 37, 399, DateTimeKind.Local).AddTicks(6388));

            migrationBuilder.UpdateData(
                table: "school",
                keyColumn: "id",
                keyValue: 1,
                column: "create_at",
                value: new DateTime(2024, 3, 5, 3, 19, 37, 399, DateTimeKind.Local).AddTicks(6238));

            migrationBuilder.UpdateData(
                table: "user",
                keyColumn: "id",
                keyValue: 1,
                column: "create_at",
                value: new DateTime(2024, 3, 5, 3, 19, 37, 399, DateTimeKind.Local).AddTicks(6282));

            migrationBuilder.UpdateData(
                table: "user",
                keyColumn: "id",
                keyValue: 2,
                column: "create_at",
                value: new DateTime(2024, 3, 5, 3, 19, 37, 399, DateTimeKind.Local).AddTicks(6287));

            migrationBuilder.UpdateData(
                table: "user",
                keyColumn: "id",
                keyValue: 3,
                column: "create_at",
                value: new DateTime(2024, 3, 5, 3, 19, 37, 399, DateTimeKind.Local).AddTicks(6289));
        }
    }
}