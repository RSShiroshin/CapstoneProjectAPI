using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace ELP_DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class AddData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "lesson_plan_type",
                columns: new[] { "id", "type_name" },
                values: new object[,]
                {
                    { 1, "Phụ lục 1" },
                    { 2, "Phụ lục 2" },
                    { 3, "Phụ lục 3" },
                    { 4, "Phụ lục 4" },
                    { 5, "Phụ lục 5" }
                });

            migrationBuilder.InsertData(
                table: "role",
                columns: new[] { "id", "role_name" },
                values: new object[,]
                {
                    { 1, "Hiệu Trưởng" },
                    { 2, "Tổ Trưởng" },
                    { 3, "Giáo Viên" }
                });

            migrationBuilder.InsertData(
                table: "school",
                columns: new[] { "id", "create_at", "delete_at", "detail_address", "district_code", "province_code", "school_level", "school_name", "update_at" },
                values: new object[] { 1, new DateTime(2024, 2, 3, 20, 48, 22, 843, DateTimeKind.Local).AddTicks(8132), null, "Phường Sample,Quận Ba Đình, Thành Phố Hà Nội", "001", "01", 2, "Trường THCS Sample", null });

            migrationBuilder.InsertData(
                table: "user",
                columns: new[] { "id", "academic_level", "create_at", "delete_at", "dob", "email", "fullname", "gender", "password", "phone_number", "school_id", "specialize", "update_at" },
                values: new object[,]
                {
                    { 1, "Đại Học", new DateTime(2024, 2, 3, 20, 48, 22, 843, DateTimeKind.Local).AddTicks(8175), null, new DateTime(9999, 12, 31), "hieutruong@gmail.com", "Hiệu Trưởng", true, "123", "1234567890", 1, "Toán, Vật Lý, Hóa Học, Tiếng Anh", null },
                    { 2, "Đại Học", new DateTime(2024, 2, 3, 20, 48, 22, 843, DateTimeKind.Local).AddTicks(8180), null, new DateTime(9999, 12, 31), "totruong@gmail.com", "Tổ Trưởng", true, "123", "0123456789", 1, "Văn", null },
                    { 3, "Đại Học", new DateTime(2024, 2, 3, 20, 48, 22, 843, DateTimeKind.Local).AddTicks(8182), null, new DateTime(9999, 12, 31), "giaovien@gmail.com", "Giáo Viên", false, "123", "0123456789", 1, "Toán, Văn, Tiếng Anh", null }
                });

            migrationBuilder.InsertData(
                table: "department",
                columns: new[] { "id", "department_name", "head_of_subject_id", "is_disable", "school_id" },
                values: new object[] { 1, "Tổ Khoa Học Xã Hội", 2, false, 1 });

            migrationBuilder.InsertData(
                table: "subject",
                columns: new[] { "id", "department_id", "grade", "is_disable", "subject_name" },
                values: new object[] { 1, 1, 6, false, "Văn 6" });

            migrationBuilder.InsertData(
                table: "lesson",
                columns: new[] { "id", "description", "lesson_name", "subject_id" },
                values: new object[] { 1, "Đây là Bài học đầu tiên: Đừng như Nguyễn Quang Khải", "Bài Đầu Tiên", 1 });

            migrationBuilder.InsertData(
                table: "lesson_plan",
                columns: new[] { "id", "create_at", "delete_at", "file_url", "is_approve", "is_done", "lesson_id", "type_id", "update_at", "user_id" },
                values: new object[] { 1, new DateTime(2024, 2, 3, 20, 48, 22, 843, DateTimeKind.Local).AddTicks(8270), null, "https://www.youtube.com/watch?v=dQw4w9WgXcQ", false, false, 1, 1, null, 3 });

            migrationBuilder.CreateIndex(
                name: "IX_lesson_subject_id",
                table: "lesson",
                column: "subject_id");

            migrationBuilder.AddForeignKey(
                name: "FK_lesson_subject_subject_id",
                table: "lesson",
                column: "subject_id",
                principalTable: "subject",
                principalColumn: "id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_lesson_subject_subject_id",
                table: "lesson");

            migrationBuilder.DropIndex(
                name: "IX_lesson_subject_id",
                table: "lesson");

            migrationBuilder.DeleteData(
                table: "lesson_plan",
                keyColumn: "id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "lesson_plan_type",
                keyColumn: "id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "lesson_plan_type",
                keyColumn: "id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "lesson_plan_type",
                keyColumn: "id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "lesson_plan_type",
                keyColumn: "id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "role",
                keyColumn: "id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "role",
                keyColumn: "id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "role",
                keyColumn: "id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "user",
                keyColumn: "id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "lesson",
                keyColumn: "id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "lesson_plan_type",
                keyColumn: "id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "user",
                keyColumn: "id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "subject",
                keyColumn: "id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "department",
                keyColumn: "id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "user",
                keyColumn: "id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "school",
                keyColumn: "id",
                keyValue: 1);
        }
    }
}