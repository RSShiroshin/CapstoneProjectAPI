using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace ELP_DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class ChangeSessionAndUser : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "specialize",
                table: "user");

            migrationBuilder.DropColumn(
                name: "end_time",
                table: "session");

            migrationBuilder.DropColumn(
                name: "session_name",
                table: "session");

            migrationBuilder.RenameColumn(
                name: "repeat_id",
                table: "session",
                newName: "RepeatId");

            migrationBuilder.RenameColumn(
                name: "start_time",
                table: "session",
                newName: "sesion_date");

            migrationBuilder.RenameIndex(
                name: "IX_session_repeat_id",
                table: "session",
                newName: "IX_session_RepeatId");

            migrationBuilder.AlterColumn<int>(
                name: "school_id",
                table: "user",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<string>(
                name: "academic_level",
                table: "user",
                type: "nvarchar(30)",
                maxLength: 30,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(30)",
                oldMaxLength: 30);

            migrationBuilder.AddColumn<int>(
                name: "session_number",
                table: "session",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.UpdateData(
                table: "school",
                keyColumn: "id",
                keyValue: 1,
                column: "create_at",
                value: new DateTime(2024, 3, 16, 23, 4, 31, 601, DateTimeKind.Local).AddTicks(6786));

            migrationBuilder.UpdateData(
                table: "user",
                keyColumn: "id",
                keyValue: 1,
                column: "create_at",
                value: new DateTime(2024, 3, 16, 23, 4, 31, 601, DateTimeKind.Local).AddTicks(6840));

            migrationBuilder.UpdateData(
                table: "user",
                keyColumn: "id",
                keyValue: 2,
                column: "create_at",
                value: new DateTime(2024, 3, 16, 23, 4, 31, 601, DateTimeKind.Local).AddTicks(6846));

            migrationBuilder.UpdateData(
                table: "user",
                keyColumn: "id",
                keyValue: 3,
                column: "create_at",
                value: new DateTime(2024, 3, 16, 23, 4, 31, 601, DateTimeKind.Local).AddTicks(6849));

            migrationBuilder.InsertData(
                table: "user",
                columns: new[] { "id", "academic_level", "address", "create_at", "delete_at", "dob", "email", "facebook_token", "fullname", "gender", "google_token", "password", "phone_number", "school_id", "update_at" },
                values: new object[] { 4, null, null, new DateTime(2024, 3, 16, 23, 4, 31, 601, DateTimeKind.Local).AddTicks(6852), null, new DateOnly(9999, 12, 31), "admin@gmail.com", null, "Admin", false, null, "123", "0123456789", null, null });

            migrationBuilder.InsertData(
                table: "user_role",
                columns: new[] { "id", "roleId", "userId" },
                values: new object[,]
                {
                    { 1, 1, 1 },
                    { 2, 3, 1 },
                    { 3, 2, 2 },
                    { 4, 3, 2 },
                    { 5, 3, 3 },
                    { 6, 4, 4 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "user_role",
                keyColumn: "id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "user_role",
                keyColumn: "id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "user_role",
                keyColumn: "id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "user_role",
                keyColumn: "id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "user_role",
                keyColumn: "id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "user_role",
                keyColumn: "id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "user",
                keyColumn: "id",
                keyValue: 4);

            migrationBuilder.DropColumn(
                name: "session_number",
                table: "session");

            migrationBuilder.RenameColumn(
                name: "RepeatId",
                table: "session",
                newName: "repeat_id");

            migrationBuilder.RenameColumn(
                name: "sesion_date",
                table: "session",
                newName: "start_time");

            migrationBuilder.RenameIndex(
                name: "IX_session_RepeatId",
                table: "session",
                newName: "IX_session_repeat_id");

            migrationBuilder.AlterColumn<int>(
                name: "school_id",
                table: "user",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "academic_level",
                table: "user",
                type: "nvarchar(30)",
                maxLength: 30,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(30)",
                oldMaxLength: 30,
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "specialize",
                table: "user",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTime>(
                name: "end_time",
                table: "session",
                type: "datetime",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "session_name",
                table: "session",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "");

            migrationBuilder.UpdateData(
                table: "school",
                keyColumn: "id",
                keyValue: 1,
                column: "create_at",
                value: new DateTime(2024, 3, 14, 19, 58, 6, 284, DateTimeKind.Local).AddTicks(1216));

            migrationBuilder.UpdateData(
                table: "user",
                keyColumn: "id",
                keyValue: 1,
                columns: new[] { "create_at", "specialize" },
                values: new object[] { new DateTime(2024, 3, 14, 19, 58, 6, 284, DateTimeKind.Local).AddTicks(1271), "Toán, Vật Lý, Hóa Học, Tiếng Anh" });

            migrationBuilder.UpdateData(
                table: "user",
                keyColumn: "id",
                keyValue: 2,
                columns: new[] { "create_at", "specialize" },
                values: new object[] { new DateTime(2024, 3, 14, 19, 58, 6, 284, DateTimeKind.Local).AddTicks(1276), "Văn" });

            migrationBuilder.UpdateData(
                table: "user",
                keyColumn: "id",
                keyValue: 3,
                columns: new[] { "create_at", "specialize" },
                values: new object[] { new DateTime(2024, 3, 14, 19, 58, 6, 284, DateTimeKind.Local).AddTicks(1279), "Toán, Văn, Tiếng Anh" });
        }
    }
}