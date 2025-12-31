using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ELP_DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class AddCreateAtDepartment : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "CreateAt",
                table: "department",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.UpdateData(
                table: "department",
                keyColumn: "id",
                keyValue: 1,
                column: "CreateAt",
                value: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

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
                columns: new[] { "create_at", "dob" },
                values: new object[] { new DateTime(2024, 2, 19, 13, 47, 56, 863, DateTimeKind.Local).AddTicks(300), new DateOnly(9999, 12, 31) });

            migrationBuilder.UpdateData(
                table: "user",
                keyColumn: "id",
                keyValue: 2,
                columns: new[] { "create_at", "dob" },
                values: new object[] { new DateTime(2024, 2, 19, 13, 47, 56, 863, DateTimeKind.Local).AddTicks(307), new DateOnly(9999, 12, 31) });

            migrationBuilder.UpdateData(
                table: "user",
                keyColumn: "id",
                keyValue: 3,
                columns: new[] { "create_at", "dob" },
                values: new object[] { new DateTime(2024, 2, 19, 13, 47, 56, 863, DateTimeKind.Local).AddTicks(311), new DateOnly(9999, 12, 31) });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CreateAt",
                table: "department");

            migrationBuilder.UpdateData(
                table: "lesson_plan",
                keyColumn: "id",
                keyValue: 1,
                column: "create_at",
                value: new DateTime(2024, 2, 4, 22, 41, 11, 812, DateTimeKind.Local).AddTicks(6382));

            migrationBuilder.UpdateData(
                table: "school",
                keyColumn: "id",
                keyValue: 1,
                column: "create_at",
                value: new DateTime(2024, 2, 4, 22, 41, 11, 812, DateTimeKind.Local).AddTicks(6248));

            migrationBuilder.UpdateData(
                table: "user",
                keyColumn: "id",
                keyValue: 1,
                columns: new[] { "create_at", "dob" },
                values: new object[] { new DateTime(2024, 2, 4, 22, 41, 11, 812, DateTimeKind.Local).AddTicks(6289), new DateTime(9999, 12, 31, 0, 0, 0, 0, DateTimeKind.Unspecified) });

            migrationBuilder.UpdateData(
                table: "user",
                keyColumn: "id",
                keyValue: 2,
                columns: new[] { "create_at", "dob" },
                values: new object[] { new DateTime(2024, 2, 4, 22, 41, 11, 812, DateTimeKind.Local).AddTicks(6294), new DateTime(9999, 12, 31, 0, 0, 0, 0, DateTimeKind.Unspecified) });

            migrationBuilder.UpdateData(
                table: "user",
                keyColumn: "id",
                keyValue: 3,
                columns: new[] { "create_at", "dob" },
                values: new object[] { new DateTime(2024, 2, 4, 22, 41, 11, 812, DateTimeKind.Local).AddTicks(6297), new DateTime(9999, 12, 31, 0, 0, 0, 0, DateTimeKind.Unspecified) });
        }
    }
}