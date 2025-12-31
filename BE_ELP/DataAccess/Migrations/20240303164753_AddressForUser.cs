using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ELP_DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class AddressForUser : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "address",
                table: "user",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.UpdateData(
                table: "lesson_plan",
                keyColumn: "id",
                keyValue: 1,
                column: "create_at",
                value: new DateTime(2024, 3, 3, 23, 47, 52, 998, DateTimeKind.Local).AddTicks(2770));

            migrationBuilder.UpdateData(
                table: "school",
                keyColumn: "id",
                keyValue: 1,
                column: "create_at",
                value: new DateTime(2024, 3, 3, 23, 47, 52, 998, DateTimeKind.Local).AddTicks(2552));

            migrationBuilder.UpdateData(
                table: "user",
                keyColumn: "id",
                keyValue: 1,
                columns: new[] { "address", "create_at" },
                values: new object[] { null, new DateTime(2024, 3, 3, 23, 47, 52, 998, DateTimeKind.Local).AddTicks(2620) });

            migrationBuilder.UpdateData(
                table: "user",
                keyColumn: "id",
                keyValue: 2,
                columns: new[] { "address", "create_at" },
                values: new object[] { null, new DateTime(2024, 3, 3, 23, 47, 52, 998, DateTimeKind.Local).AddTicks(2626) });

            migrationBuilder.UpdateData(
                table: "user",
                keyColumn: "id",
                keyValue: 3,
                columns: new[] { "address", "create_at" },
                values: new object[] { null, new DateTime(2024, 3, 3, 23, 47, 52, 998, DateTimeKind.Local).AddTicks(2629) });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "address",
                table: "user");

            migrationBuilder.UpdateData(
                table: "lesson_plan",
                keyColumn: "id",
                keyValue: 1,
                column: "create_at",
                value: new DateTime(2024, 3, 2, 22, 5, 15, 179, DateTimeKind.Local).AddTicks(4118));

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
    }
}