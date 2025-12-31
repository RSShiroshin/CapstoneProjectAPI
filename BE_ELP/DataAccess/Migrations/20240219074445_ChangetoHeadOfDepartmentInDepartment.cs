using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ELP_DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class ChangetoHeadOfDepartmentInDepartment : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "lesson_plan",
                keyColumn: "id",
                keyValue: 1,
                column: "create_at",
                value: new DateTime(2024, 2, 19, 14, 44, 44, 689, DateTimeKind.Local).AddTicks(7657));

            migrationBuilder.UpdateData(
                table: "school",
                keyColumn: "id",
                keyValue: 1,
                column: "create_at",
                value: new DateTime(2024, 2, 19, 14, 44, 44, 689, DateTimeKind.Local).AddTicks(7501));

            migrationBuilder.UpdateData(
                table: "user",
                keyColumn: "id",
                keyValue: 1,
                column: "create_at",
                value: new DateTime(2024, 2, 19, 14, 44, 44, 689, DateTimeKind.Local).AddTicks(7551));

            migrationBuilder.UpdateData(
                table: "user",
                keyColumn: "id",
                keyValue: 2,
                column: "create_at",
                value: new DateTime(2024, 2, 19, 14, 44, 44, 689, DateTimeKind.Local).AddTicks(7555));

            migrationBuilder.UpdateData(
                table: "user",
                keyColumn: "id",
                keyValue: 3,
                column: "create_at",
                value: new DateTime(2024, 2, 19, 14, 44, 44, 689, DateTimeKind.Local).AddTicks(7558));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "lesson_plan",
                keyColumn: "id",
                keyValue: 1,
                column: "create_at",
                value: new DateTime(2024, 2, 19, 13, 47, 56, 863, DateTimeKind.Local).AddTicks(557));

            migrationBuilder.UpdateData(
                table: "school",
                keyColumn: "id",
                keyValue: 1,
                column: "create_at",
                value: new DateTime(2024, 2, 19, 13, 47, 56, 863, DateTimeKind.Local).AddTicks(213));

            migrationBuilder.UpdateData(
                table: "user",
                keyColumn: "id",
                keyValue: 1,
                column: "create_at",
                value: new DateTime(2024, 2, 19, 13, 47, 56, 863, DateTimeKind.Local).AddTicks(300));

            migrationBuilder.UpdateData(
                table: "user",
                keyColumn: "id",
                keyValue: 2,
                column: "create_at",
                value: new DateTime(2024, 2, 19, 13, 47, 56, 863, DateTimeKind.Local).AddTicks(307));

            migrationBuilder.UpdateData(
                table: "user",
                keyColumn: "id",
                keyValue: 3,
                column: "create_at",
                value: new DateTime(2024, 2, 19, 13, 47, 56, 863, DateTimeKind.Local).AddTicks(311));
        }
    }
}