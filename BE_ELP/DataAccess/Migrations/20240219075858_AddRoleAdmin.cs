using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ELP_DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class AddRoleAdmin : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "lesson_plan",
                keyColumn: "id",
                keyValue: 1,
                column: "create_at",
                value: new DateTime(2024, 2, 19, 14, 58, 58, 505, DateTimeKind.Local).AddTicks(91));

            migrationBuilder.InsertData(
                table: "role",
                columns: new[] { "id", "role_name" },
                values: new object[] { 4, "Administrator" });

            migrationBuilder.UpdateData(
                table: "school",
                keyColumn: "id",
                keyValue: 1,
                column: "create_at",
                value: new DateTime(2024, 2, 19, 14, 58, 58, 504, DateTimeKind.Local).AddTicks(9936));

            migrationBuilder.UpdateData(
                table: "user",
                keyColumn: "id",
                keyValue: 1,
                column: "create_at",
                value: new DateTime(2024, 2, 19, 14, 58, 58, 504, DateTimeKind.Local).AddTicks(9984));

            migrationBuilder.UpdateData(
                table: "user",
                keyColumn: "id",
                keyValue: 2,
                column: "create_at",
                value: new DateTime(2024, 2, 19, 14, 58, 58, 504, DateTimeKind.Local).AddTicks(9989));

            migrationBuilder.UpdateData(
                table: "user",
                keyColumn: "id",
                keyValue: 3,
                column: "create_at",
                value: new DateTime(2024, 2, 19, 14, 58, 58, 504, DateTimeKind.Local).AddTicks(9991));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "role",
                keyColumn: "id",
                keyValue: 4);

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
    }
}