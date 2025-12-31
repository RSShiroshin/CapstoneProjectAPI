using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ELP_DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class AddGoogleAndFacebookToken : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "facebook_token",
                table: "user",
                type: "varchar(255)",
                unicode: false,
                maxLength: 255,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "google_token",
                table: "user",
                type: "varchar(255)",
                unicode: false,
                maxLength: 255,
                nullable: true);

            migrationBuilder.UpdateData(
                table: "lesson_plan",
                keyColumn: "id",
                keyValue: 1,
                column: "create_at",
                value: new DateTime(2024, 2, 3, 21, 3, 41, 93, DateTimeKind.Local).AddTicks(725));

            migrationBuilder.UpdateData(
                table: "school",
                keyColumn: "id",
                keyValue: 1,
                column: "create_at",
                value: new DateTime(2024, 2, 3, 21, 3, 41, 93, DateTimeKind.Local).AddTicks(590));

            migrationBuilder.UpdateData(
                table: "user",
                keyColumn: "id",
                keyValue: 1,
                columns: new[] { "create_at", "facebook_token", "google_token" },
                values: new object[] { new DateTime(2024, 2, 3, 21, 3, 41, 93, DateTimeKind.Local).AddTicks(632), null, null });

            migrationBuilder.UpdateData(
                table: "user",
                keyColumn: "id",
                keyValue: 2,
                columns: new[] { "create_at", "facebook_token", "google_token" },
                values: new object[] { new DateTime(2024, 2, 3, 21, 3, 41, 93, DateTimeKind.Local).AddTicks(636), null, null });

            migrationBuilder.UpdateData(
                table: "user",
                keyColumn: "id",
                keyValue: 3,
                columns: new[] { "create_at", "facebook_token", "google_token" },
                values: new object[] { new DateTime(2024, 2, 3, 21, 3, 41, 93, DateTimeKind.Local).AddTicks(638), null, null });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "facebook_token",
                table: "user");

            migrationBuilder.DropColumn(
                name: "google_token",
                table: "user");

            migrationBuilder.UpdateData(
                table: "lesson_plan",
                keyColumn: "id",
                keyValue: 1,
                column: "create_at",
                value: new DateTime(2024, 2, 3, 20, 48, 22, 843, DateTimeKind.Local).AddTicks(8270));

            migrationBuilder.UpdateData(
                table: "school",
                keyColumn: "id",
                keyValue: 1,
                column: "create_at",
                value: new DateTime(2024, 2, 3, 20, 48, 22, 843, DateTimeKind.Local).AddTicks(8132));

            migrationBuilder.UpdateData(
                table: "user",
                keyColumn: "id",
                keyValue: 1,
                column: "create_at",
                value: new DateTime(2024, 2, 3, 20, 48, 22, 843, DateTimeKind.Local).AddTicks(8175));

            migrationBuilder.UpdateData(
                table: "user",
                keyColumn: "id",
                keyValue: 2,
                column: "create_at",
                value: new DateTime(2024, 2, 3, 20, 48, 22, 843, DateTimeKind.Local).AddTicks(8180));

            migrationBuilder.UpdateData(
                table: "user",
                keyColumn: "id",
                keyValue: 3,
                column: "create_at",
                value: new DateTime(2024, 2, 3, 20, 48, 22, 843, DateTimeKind.Local).AddTicks(8182));
        }
    }
}