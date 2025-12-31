using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace ELP_DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class _20240406082951_Updatelesson_plan_subjectoverall_data_departmentandRemoveType : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK__depart_pl__type",
                table: "department_plan");

            migrationBuilder.DropForeignKey(
                name: "FK__depart_subj_pl__type",
                table: "department_subject_plan");

            migrationBuilder.DropForeignKey(
                name: "FK__lesson_pl__type___571DF1D5",
                table: "lesson_plan");

            migrationBuilder.DropForeignKey(
                name: "FK__subject_pl__type",
                table: "subject_plan");

            migrationBuilder.DropTable(
                name: "lesson_plan_type");

            migrationBuilder.DropIndex(
                name: "IX_subject_plan_type_id",
                table: "subject_plan");

            migrationBuilder.DropIndex(
                name: "IX_lesson_plan_type_id",
                table: "lesson_plan");

            migrationBuilder.DropIndex(
                name: "IX_department_subject_plan_type_id",
                table: "department_subject_plan");

            migrationBuilder.DropIndex(
                name: "IX_department_plan_type_id",
                table: "department_plan");

            migrationBuilder.DeleteData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 130);

            migrationBuilder.DeleteData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 131);

            migrationBuilder.DeleteData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 132);

            migrationBuilder.DeleteData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 133);

            migrationBuilder.DeleteData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 134);

            migrationBuilder.DeleteData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 135);

            migrationBuilder.DeleteData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 136);

            migrationBuilder.DeleteData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 137);

            migrationBuilder.DeleteData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 138);

            migrationBuilder.DeleteData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 139);

            migrationBuilder.DeleteData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 140);

            migrationBuilder.DeleteData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 141);

            migrationBuilder.DeleteData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 142);

            migrationBuilder.DeleteData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 143);

            migrationBuilder.DeleteData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 144);

            migrationBuilder.DeleteData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 145);

            migrationBuilder.DeleteData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 146);

            migrationBuilder.DeleteData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 147);

            migrationBuilder.DeleteData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 148);

            migrationBuilder.DeleteData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 149);

            migrationBuilder.DeleteData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 150);

            migrationBuilder.DeleteData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 151);

            migrationBuilder.DeleteData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 152);

            migrationBuilder.DeleteData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 153);

            migrationBuilder.DeleteData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 154);

            migrationBuilder.DeleteData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 155);

            migrationBuilder.DeleteData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 156);

            migrationBuilder.DeleteData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 157);

            migrationBuilder.DeleteData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 158);

            migrationBuilder.DeleteData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 159);

            migrationBuilder.DeleteData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 160);

            migrationBuilder.DeleteData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 161);

            migrationBuilder.DeleteData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 162);

            migrationBuilder.DeleteData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 163);

            migrationBuilder.DeleteData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 164);

            migrationBuilder.DeleteData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 165);

            migrationBuilder.DeleteData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 166);

            migrationBuilder.DeleteData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 167);

            migrationBuilder.DeleteData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 168);

            migrationBuilder.DeleteData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 169);

            migrationBuilder.DeleteData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 170);

            migrationBuilder.DeleteData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 171);

            migrationBuilder.DeleteData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 172);

            migrationBuilder.DropColumn(
                name: "type_id",
                table: "subject_plan");

            migrationBuilder.DropColumn(
                name: "type_id",
                table: "lesson_plan");

            migrationBuilder.DropColumn(
                name: "type_id",
                table: "department_subject_plan");

            migrationBuilder.DropColumn(
                name: "type_id",
                table: "department_plan");

            migrationBuilder.AddColumn<string>(
                name: "Comment",
                table: "subject_plan",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "total_number_session",
                table: "subject_in_overall_program",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "total_number_session",
                table: "subject",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "Comment",
                table: "lesson_plan",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "number_of_session",
                table: "lesson",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "Comment",
                table: "department_subject_plan",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Comment",
                table: "department_plan",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "head_of_department_id",
                table: "department",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.UpdateData(
                table: "department_plan",
                keyColumn: "id",
                keyValue: 1,
                columns: new[] { "Comment", "create_at" },
                values: new object[] { null, new DateTime(2024, 4, 9, 15, 54, 55, 83, DateTimeKind.Local).AddTicks(4229) });

            migrationBuilder.UpdateData(
                table: "department_subject_plan",
                keyColumn: "id",
                keyValue: 1,
                columns: new[] { "Comment", "create_at" },
                values: new object[] { null, new DateTime(2024, 4, 9, 15, 54, 55, 83, DateTimeKind.Local).AddTicks(4249) });

            migrationBuilder.UpdateData(
                table: "lesson",
                keyColumn: "id",
                keyValue: 1,
                column: "number_of_session",
                value: 1);

            migrationBuilder.UpdateData(
                table: "lesson_plan",
                keyColumn: "id",
                keyValue: 1,
                columns: new[] { "Comment", "create_at" },
                values: new object[] { null, new DateTime(2024, 4, 9, 15, 54, 55, 83, DateTimeKind.Local).AddTicks(4173) });

            migrationBuilder.UpdateData(
                table: "lesson_plan",
                keyColumn: "id",
                keyValue: 2,
                columns: new[] { "Comment", "create_at" },
                values: new object[] { null, new DateTime(2024, 4, 9, 15, 54, 55, 83, DateTimeKind.Local).AddTicks(4177) });

            migrationBuilder.UpdateData(
                table: "school",
                keyColumn: "id",
                keyValue: 1,
                column: "create_at",
                value: new DateTime(2024, 4, 9, 15, 54, 55, 83, DateTimeKind.Local).AddTicks(3742));

            migrationBuilder.UpdateData(
                table: "subject",
                keyColumn: "id",
                keyValue: 1,
                columns: new[] { "subject_name", "total_number_session" },
                values: new object[] { "Ngữ văn", 105 });

            migrationBuilder.UpdateData(
                table: "subject",
                keyColumn: "id",
                keyValue: 2,
                column: "total_number_session",
                value: 105);

            migrationBuilder.UpdateData(
                table: "subject",
                keyColumn: "id",
                keyValue: 3,
                column: "total_number_session",
                value: 105);

            migrationBuilder.UpdateData(
                table: "subject",
                keyColumn: "id",
                keyValue: 4,
                columns: new[] { "subject_name", "total_number_session" },
                values: new object[] { "Ngữ văn", 105 });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 1,
                columns: new[] { "grade", "subject_name", "total_number_session" },
                values: new object[] { 6, "Ngữ văn", 140 });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 2,
                columns: new[] { "grade", "subject_name", "total_number_session" },
                values: new object[] { 7, "Ngữ văn", 140 });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 3,
                columns: new[] { "grade", "subject_name", "total_number_session" },
                values: new object[] { 8, "Ngữ văn", 140 });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 4,
                columns: new[] { "grade", "subject_name", "total_number_session" },
                values: new object[] { 9, "Ngữ văn", 140 });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 5,
                columns: new[] { "grade", "subject_name", "total_number_session" },
                values: new object[] { 6, "Toán", 140 });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 6,
                columns: new[] { "grade", "total_number_session" },
                values: new object[] { 7, 140 });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 7,
                columns: new[] { "grade", "total_number_session" },
                values: new object[] { 8, 140 });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 8,
                columns: new[] { "grade", "total_number_session" },
                values: new object[] { 9, 140 });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 9,
                columns: new[] { "grade", "subject_name", "total_number_session" },
                values: new object[] { 6, "Ngoại ngữ 1", 105 });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 10,
                columns: new[] { "grade", "subject_name", "total_number_session" },
                values: new object[] { 7, "Ngoại ngữ 1", 105 });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 11,
                columns: new[] { "grade", "subject_name", "total_number_session" },
                values: new object[] { 8, "Ngoại ngữ 1", 105 });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 12,
                columns: new[] { "grade", "subject_name", "total_number_session" },
                values: new object[] { 9, "Ngoại ngữ 1", 105 });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 13,
                columns: new[] { "grade", "subject_name", "total_number_session" },
                values: new object[] { 6, "Giáo dục công dân", 35 });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 14,
                columns: new[] { "grade", "subject_name", "total_number_session" },
                values: new object[] { 7, "Giáo dục công dân", 35 });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 15,
                columns: new[] { "grade", "subject_name", "total_number_session" },
                values: new object[] { 8, "Giáo dục công dân", 35 });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 16,
                columns: new[] { "grade", "subject_name", "total_number_session", "is_compulsory" },
                values: new object[] { 9, "Giáo dục công dân", 35, true });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 17,
                columns: new[] { "grade", "subject_name", "total_number_session", "is_compulsory" },
                values: new object[] { 6, "Lịch sử và Địa lí - Lịch Sử", 70, true });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 18,
                columns: new[] { "grade", "subject_name", "total_number_session" },
                values: new object[] { 7, "Lịch sử và Địa lí - Lịch Sử", 70 });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 19,
                columns: new[] { "grade", "subject_name", "total_number_session" },
                values: new object[] { 8, "Lịch sử và Địa lí - Lịch Sử", 70 });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 20,
                columns: new[] { "grade", "subject_name", "total_number_session" },
                values: new object[] { 9, "Lịch sử và Địa lí - Lịch Sử", 70 });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 21,
                columns: new[] { "grade", "subject_name", "total_number_session" },
                values: new object[] { 6, "Lịch sử và Địa lí - Địa Lí", 70 });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 22,
                columns: new[] { "grade", "subject_name", "total_number_session" },
                values: new object[] { 7, "Lịch sử và Địa lí - Địa Lí", 70 });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 23,
                columns: new[] { "grade", "subject_name", "total_number_session" },
                values: new object[] { 8, "Lịch sử và Địa lí - Địa Lí", 70 });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 24,
                columns: new[] { "grade", "subject_name", "total_number_session" },
                values: new object[] { 9, "Lịch sử và Địa lí - Địa Lí", 70 });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 25,
                columns: new[] { "grade", "subject_name", "total_number_session" },
                values: new object[] { 6, "Khoa học tự nhiên - Vật Lí", 45 });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 26,
                columns: new[] { "grade", "subject_name", "total_number_session" },
                values: new object[] { 7, "Khoa học tự nhiên - Vật Lí", 45 });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 27,
                columns: new[] { "grade", "subject_name", "total_number_session" },
                values: new object[] { 8, "Khoa học tự nhiên - Vật Lí", 45 });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 28,
                columns: new[] { "grade", "subject_name", "total_number_session" },
                values: new object[] { 9, "Khoa học tự nhiên - Vật Lí", 45 });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 29,
                columns: new[] { "grade", "subject_name", "total_number_session" },
                values: new object[] { 6, "Khoa học tự nhiên - Hóa Học", 45 });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 30,
                columns: new[] { "grade", "subject_name", "total_number_session" },
                values: new object[] { 7, "Khoa học tự nhiên - Hóa Học", 45 });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 31,
                columns: new[] { "grade", "subject_name", "total_number_session" },
                values: new object[] { 8, "Khoa học tự nhiên - Hóa Học", 45 });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 32,
                columns: new[] { "grade", "subject_name", "total_number_session" },
                values: new object[] { 9, "Khoa học tự nhiên - Hóa Học", 45 });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 33,
                columns: new[] { "grade", "subject_name", "total_number_session" },
                values: new object[] { 6, "Khoa học tự nhiên - Sinh Học", 45 });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 34,
                columns: new[] { "grade", "subject_name", "total_number_session" },
                values: new object[] { 7, "Khoa học tự nhiên - Sinh Học", 45 });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 35,
                columns: new[] { "grade", "subject_name", "total_number_session" },
                values: new object[] { 8, "Khoa học tự nhiên - Sinh Học", 45 });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 36,
                columns: new[] { "grade", "subject_name", "total_number_session" },
                values: new object[] { 9, "Khoa học tự nhiên - Sinh Học", 45 });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 37,
                columns: new[] { "grade", "subject_name", "total_number_session" },
                values: new object[] { 6, "Công nghệ", 35 });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 38,
                columns: new[] { "grade", "subject_name", "total_number_session" },
                values: new object[] { 7, "Công nghệ", 35 });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 39,
                columns: new[] { "grade", "subject_name", "total_number_session" },
                values: new object[] { 8, "Công nghệ", 35 });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 40,
                columns: new[] { "grade", "subject_name", "total_number_session" },
                values: new object[] { 9, "Công nghệ", 35 });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 41,
                columns: new[] { "grade", "subject_name", "total_number_session", "is_compulsory" },
                values: new object[] { 6, "Tin học", 35, true });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 42,
                columns: new[] { "grade", "subject_name", "total_number_session", "is_compulsory" },
                values: new object[] { 7, "Tin học", 35, true });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 43,
                columns: new[] { "grade", "subject_name", "total_number_session", "is_compulsory" },
                values: new object[] { 8, "Tin học", 35, true });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 44,
                columns: new[] { "grade", "subject_name", "total_number_session", "is_compulsory" },
                values: new object[] { 9, "Tin học", 35, true });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 45,
                columns: new[] { "grade", "subject_name", "total_number_session", "is_compulsory" },
                values: new object[] { 6, "Giáo dục thể chất", 70, true });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 46,
                columns: new[] { "grade", "subject_name", "total_number_session" },
                values: new object[] { 7, "Giáo dục thể chất", 70 });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 47,
                columns: new[] { "grade", "subject_name", "total_number_session" },
                values: new object[] { 8, "Giáo dục thể chất", 70 });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 48,
                columns: new[] { "grade", "subject_name", "total_number_session" },
                values: new object[] { 9, "Giáo dục thể chất", 70 });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 49,
                columns: new[] { "grade", "subject_name", "total_number_session" },
                values: new object[] { 6, "Âm nhạc", 35 });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 50,
                columns: new[] { "grade", "subject_name", "total_number_session" },
                values: new object[] { 7, "Âm nhạc", 35 });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 51,
                columns: new[] { "grade", "subject_name", "total_number_session" },
                values: new object[] { 8, "Âm nhạc", 35 });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 52,
                columns: new[] { "grade", "subject_name", "total_number_session" },
                values: new object[] { 9, "Âm nhạc", 35 });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 53,
                columns: new[] { "grade", "subject_name", "total_number_session" },
                values: new object[] { 6, "Mĩ thuật", 35 });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 54,
                columns: new[] { "grade", "subject_name", "total_number_session" },
                values: new object[] { 7, "Mĩ thuật", 35 });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 55,
                columns: new[] { "grade", "subject_name", "total_number_session" },
                values: new object[] { 8, "Mĩ thuật", 35 });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 56,
                columns: new[] { "grade", "subject_name", "total_number_session" },
                values: new object[] { 9, "Mĩ thuật", 35 });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 57,
                columns: new[] { "grade", "subject_name", "total_number_session", "is_compulsory" },
                values: new object[] { 6, "Tiếng dân tộc thiểu số", 105, false });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 58,
                columns: new[] { "grade", "subject_name", "total_number_session", "is_compulsory" },
                values: new object[] { 7, "Tiếng dân tộc thiểu số", 105, false });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 59,
                columns: new[] { "grade", "subject_name", "total_number_session", "is_compulsory" },
                values: new object[] { 8, "Tiếng dân tộc thiểu số", 105, false });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 60,
                columns: new[] { "grade", "subject_name", "total_number_session", "is_compulsory" },
                values: new object[] { 9, "Tiếng dân tộc thiểu số", 105, false });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 61,
                columns: new[] { "grade", "subject_name", "total_number_session", "is_compulsory" },
                values: new object[] { 6, "Ngoại ngữ 2", 105, false });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 62,
                columns: new[] { "grade", "subject_name", "total_number_session", "is_compulsory" },
                values: new object[] { 7, "Ngoại ngữ 2", 105, false });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 63,
                columns: new[] { "grade", "subject_name", "total_number_session", "is_compulsory" },
                values: new object[] { 8, "Ngoại ngữ 2", 105, false });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 64,
                columns: new[] { "grade", "subject_name", "total_number_session", "is_compulsory" },
                values: new object[] { 9, "Ngoại ngữ 2", 105, false });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 65,
                columns: new[] { "grade", "subject_name", "total_number_session" },
                values: new object[] { 6, "Hoạt động trải nghiệm, hướng nghiệp", 105 });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 66,
                columns: new[] { "grade", "subject_name", "total_number_session" },
                values: new object[] { 7, "Hoạt động trải nghiệm, hướng nghiệp", 105 });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 67,
                columns: new[] { "grade", "subject_name", "total_number_session" },
                values: new object[] { 8, "Hoạt động trải nghiệm, hướng nghiệp", 105 });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 68,
                columns: new[] { "grade", "subject_name", "total_number_session" },
                values: new object[] { 9, "Hoạt động trải nghiệm, hướng nghiệp", 105 });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 69,
                columns: new[] { "grade", "subject_name", "total_number_session" },
                values: new object[] { 6, "Nội dung địa phương", 35 });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 70,
                columns: new[] { "grade", "subject_name", "total_number_session" },
                values: new object[] { 7, "Nội dung địa phương", 35 });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 71,
                columns: new[] { "grade", "subject_name", "total_number_session" },
                values: new object[] { 8, "Nội dung địa phương", 35 });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 72,
                columns: new[] { "grade", "subject_name", "total_number_session" },
                values: new object[] { 9, "Nội dung địa phương", 35 });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 73,
                columns: new[] { "grade", "subject_name", "total_number_session" },
                values: new object[] { 10, "Ngữ văn", 105 });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 74,
                columns: new[] { "grade", "subject_name", "total_number_session" },
                values: new object[] { 11, "Ngữ văn", 105 });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 75,
                columns: new[] { "grade", "subject_name", "total_number_session" },
                values: new object[] { 12, "Ngữ văn", 105 });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 76,
                columns: new[] { "grade", "subject_name", "total_number_session" },
                values: new object[] { 10, "Toán", 105 });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 77,
                columns: new[] { "grade", "subject_name", "total_number_session" },
                values: new object[] { 11, "Toán", 105 });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 78,
                columns: new[] { "grade", "subject_name", "total_number_session" },
                values: new object[] { 12, "Toán", 105 });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 79,
                columns: new[] { "grade", "subject_name", "total_number_session" },
                values: new object[] { 10, "Ngoại ngữ 1", 105 });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 80,
                columns: new[] { "grade", "subject_name", "total_number_session" },
                values: new object[] { 11, "Ngoại ngữ 1", 105 });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 81,
                columns: new[] { "grade", "subject_name", "total_number_session" },
                values: new object[] { 12, "Ngoại ngữ 1", 105 });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 82,
                columns: new[] { "grade", "subject_name", "total_number_session" },
                values: new object[] { 10, "Lịch sử", 70 });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 83,
                columns: new[] { "grade", "subject_name", "total_number_session" },
                values: new object[] { 11, "Lịch sử", 70 });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 84,
                columns: new[] { "grade", "subject_name", "total_number_session" },
                values: new object[] { 12, "Lịch sử", 70 });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 85,
                columns: new[] { "grade", "subject_name", "total_number_session" },
                values: new object[] { 10, "Giáo dục thể chất", 70 });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 86,
                columns: new[] { "grade", "subject_name", "total_number_session" },
                values: new object[] { 11, "Giáo dục thể chất", 70 });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 87,
                columns: new[] { "grade", "subject_name", "total_number_session" },
                values: new object[] { 12, "Giáo dục thể chất", 70 });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 88,
                columns: new[] { "grade", "subject_name", "total_number_session" },
                values: new object[] { 10, "Giáo dục quốc phòng và an ninh", 35 });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 89,
                columns: new[] { "grade", "subject_name", "total_number_session" },
                values: new object[] { 11, "Giáo dục quốc phòng và an ninh", 35 });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 90,
                columns: new[] { "grade", "subject_name", "total_number_session" },
                values: new object[] { 12, "Giáo dục quốc phòng và an ninh", 35 });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 91,
                columns: new[] { "grade", "subject_name", "total_number_session", "is_compulsory" },
                values: new object[] { 10, "Địa lí", 70, false });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 92,
                columns: new[] { "grade", "subject_name", "total_number_session", "is_compulsory" },
                values: new object[] { 11, "Địa lí", 70, false });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 93,
                columns: new[] { "grade", "subject_name", "total_number_session", "is_compulsory" },
                values: new object[] { 12, "Địa lí", 70, false });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 94,
                columns: new[] { "grade", "subject_name", "total_number_session", "is_compulsory" },
                values: new object[] { 10, "Giáo dục kinh tế và pháp luật", 70, false });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 95,
                columns: new[] { "grade", "subject_name", "total_number_session", "is_compulsory" },
                values: new object[] { 11, "Giáo dục kinh tế và pháp luật", 70, false });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 96,
                columns: new[] { "grade", "subject_name", "total_number_session", "is_compulsory" },
                values: new object[] { 12, "Giáo dục kinh tế và pháp luật", 70, false });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 97,
                columns: new[] { "grade", "subject_name", "total_number_session", "is_compulsory" },
                values: new object[] { 10, "Vật lí", 70, false });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 98,
                columns: new[] { "grade", "subject_name", "total_number_session", "is_compulsory" },
                values: new object[] { 11, "Vật lí", 70, false });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 99,
                columns: new[] { "grade", "subject_name", "total_number_session", "is_compulsory" },
                values: new object[] { 12, "Vật lí", 70, false });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 100,
                columns: new[] { "grade", "subject_name", "total_number_session", "is_compulsory" },
                values: new object[] { 10, "Hóa học", 70, false });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 101,
                columns: new[] { "grade", "subject_name", "total_number_session", "is_compulsory" },
                values: new object[] { 11, "Hóa học", 70, false });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 102,
                columns: new[] { "grade", "subject_name", "total_number_session", "is_compulsory" },
                values: new object[] { 12, "Hóa học", 70, false });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 103,
                columns: new[] { "grade", "subject_name", "total_number_session", "is_compulsory" },
                values: new object[] { 10, "Sinh học", 70, false });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 104,
                columns: new[] { "grade", "subject_name", "total_number_session", "is_compulsory" },
                values: new object[] { 11, "Sinh học", 70, false });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 105,
                columns: new[] { "grade", "subject_name", "total_number_session", "is_compulsory" },
                values: new object[] { 12, "Sinh học", 70, false });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 106,
                columns: new[] { "grade", "subject_name", "total_number_session", "is_compulsory" },
                values: new object[] { 10, "Công nghệ", 70, false });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 107,
                columns: new[] { "grade", "subject_name", "total_number_session", "is_compulsory" },
                values: new object[] { 11, "Công nghệ", 70, false });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 108,
                columns: new[] { "grade", "subject_name", "total_number_session", "is_compulsory" },
                values: new object[] { 12, "Công nghệ", 70, false });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 109,
                columns: new[] { "grade", "subject_name", "total_number_session", "is_compulsory" },
                values: new object[] { 10, "Tin học", 70, false });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 110,
                columns: new[] { "grade", "subject_name", "total_number_session", "is_compulsory" },
                values: new object[] { 11, "Tin học", 70, false });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 111,
                columns: new[] { "grade", "subject_name", "total_number_session", "is_compulsory" },
                values: new object[] { 12, "Tin học", 70, false });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 112,
                columns: new[] { "grade", "total_number_session", "is_compulsory" },
                values: new object[] { 10, 70, false });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 113,
                columns: new[] { "grade", "total_number_session", "is_compulsory" },
                values: new object[] { 11, 70, false });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 114,
                columns: new[] { "grade", "total_number_session", "is_compulsory" },
                values: new object[] { 12, 70, false });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 115,
                columns: new[] { "grade", "subject_name", "total_number_session", "is_compulsory" },
                values: new object[] { 10, "Mĩ thuật", 70, false });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 116,
                columns: new[] { "grade", "total_number_session", "is_compulsory" },
                values: new object[] { 11, 70, false });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 117,
                columns: new[] { "grade", "total_number_session", "is_compulsory" },
                values: new object[] { 12, 70, false });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 118,
                columns: new[] { "grade", "subject_name", "total_number_session", "is_compulsory" },
                values: new object[] { 10, "Tiếng dân tộc thiểu số", 105, false });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 119,
                columns: new[] { "grade", "subject_name", "total_number_session", "is_compulsory" },
                values: new object[] { 11, "Tiếng dân tộc thiểu số", 105, false });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 120,
                columns: new[] { "grade", "total_number_session" },
                values: new object[] { 12, 105 });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 121,
                columns: new[] { "grade", "subject_name", "total_number_session" },
                values: new object[] { 10, "Ngoại ngữ 2", 105 });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 122,
                columns: new[] { "grade", "subject_name", "total_number_session" },
                values: new object[] { 11, "Ngoại ngữ 2", 105 });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 123,
                columns: new[] { "grade", "subject_name", "total_number_session" },
                values: new object[] { 12, "Ngoại ngữ 2", 105 });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 124,
                columns: new[] { "grade", "subject_name", "total_number_session", "is_compulsory" },
                values: new object[] { 10, "Hoạt động trải nghiệm, hướng nghiệp", 105, true });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 125,
                columns: new[] { "grade", "subject_name", "total_number_session", "is_compulsory" },
                values: new object[] { 11, "Hoạt động trải nghiệm, hướng nghiệp", 105, true });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 126,
                columns: new[] { "grade", "subject_name", "total_number_session", "is_compulsory" },
                values: new object[] { 12, "Hoạt động trải nghiệm, hướng nghiệp", 105, true });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 127,
                columns: new[] { "grade", "subject_name", "total_number_session", "is_compulsory" },
                values: new object[] { 10, "Nội dung địa phương", 35, true });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 128,
                columns: new[] { "grade", "subject_name", "total_number_session" },
                values: new object[] { 11, "Nội dung địa phương", 35 });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 129,
                columns: new[] { "grade", "subject_name", "total_number_session" },
                values: new object[] { 12, "Nội dung địa phương", 35 });

            migrationBuilder.UpdateData(
                table: "subject_plan",
                keyColumn: "id",
                keyValue: 1,
                columns: new[] { "Comment", "create_at" },
                values: new object[] { null, new DateTime(2024, 4, 9, 15, 54, 55, 83, DateTimeKind.Local).AddTicks(4202) });

            migrationBuilder.UpdateData(
                table: "subject_teacher_detail",
                keyColumn: "id",
                keyValue: 2,
                column: "teacher_id",
                value: 6);

            migrationBuilder.UpdateData(
                table: "subject_teacher_detail",
                keyColumn: "id",
                keyValue: 6,
                column: "teacher_id",
                value: 6);

            migrationBuilder.UpdateData(
                table: "user",
                keyColumn: "id",
                keyValue: 1,
                columns: new[] { "create_at", "dob", "password" },
                values: new object[] { new DateTime(2024, 4, 9, 15, 54, 55, 83, DateTimeKind.Local).AddTicks(3798), new DateOnly(1, 1, 1), "a665a45920422f9d417e4867efdc4fb8a04a1f3fff1fa07e998e86f7f7a27ae3" });

            migrationBuilder.UpdateData(
                table: "user",
                keyColumn: "id",
                keyValue: 2,
                columns: new[] { "create_at", "dob", "password" },
                values: new object[] { new DateTime(2024, 4, 9, 15, 54, 55, 83, DateTimeKind.Local).AddTicks(3803), new DateOnly(1, 1, 1), "a665a45920422f9d417e4867efdc4fb8a04a1f3fff1fa07e998e86f7f7a27ae3" });

            migrationBuilder.UpdateData(
                table: "user",
                keyColumn: "id",
                keyValue: 3,
                columns: new[] { "create_at", "dob", "password" },
                values: new object[] { new DateTime(2024, 4, 9, 15, 54, 55, 83, DateTimeKind.Local).AddTicks(3806), new DateOnly(1, 1, 1), "a665a45920422f9d417e4867efdc4fb8a04a1f3fff1fa07e998e86f7f7a27ae3" });

            migrationBuilder.UpdateData(
                table: "user",
                keyColumn: "id",
                keyValue: 4,
                columns: new[] { "create_at", "dob", "password" },
                values: new object[] { new DateTime(2024, 4, 9, 15, 54, 55, 83, DateTimeKind.Local).AddTicks(3809), new DateOnly(1, 1, 1), "a665a45920422f9d417e4867efdc4fb8a04a1f3fff1fa07e998e86f7f7a27ae3" });

            migrationBuilder.UpdateData(
                table: "user",
                keyColumn: "id",
                keyValue: 5,
                columns: new[] { "create_at", "dob", "password" },
                values: new object[] { new DateTime(2024, 4, 9, 15, 54, 55, 83, DateTimeKind.Local).AddTicks(3812), new DateOnly(1, 1, 1), "a665a45920422f9d417e4867efdc4fb8a04a1f3fff1fa07e998e86f7f7a27ae3" });

            migrationBuilder.UpdateData(
                table: "user",
                keyColumn: "id",
                keyValue: 6,
                columns: new[] { "create_at", "dob", "password" },
                values: new object[] { new DateTime(2024, 4, 9, 15, 54, 55, 83, DateTimeKind.Local).AddTicks(3815), new DateOnly(1, 1, 1), "a665a45920422f9d417e4867efdc4fb8a04a1f3fff1fa07e998e86f7f7a27ae3" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Comment",
                table: "subject_plan");

            migrationBuilder.DropColumn(
                name: "total_number_session",
                table: "subject_in_overall_program");

            migrationBuilder.DropColumn(
                name: "total_number_session",
                table: "subject");

            migrationBuilder.DropColumn(
                name: "Comment",
                table: "lesson_plan");

            migrationBuilder.DropColumn(
                name: "number_of_session",
                table: "lesson");

            migrationBuilder.DropColumn(
                name: "Comment",
                table: "department_subject_plan");

            migrationBuilder.DropColumn(
                name: "Comment",
                table: "department_plan");

            migrationBuilder.AddColumn<int>(
                name: "type_id",
                table: "subject_plan",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "type_id",
                table: "lesson_plan",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "type_id",
                table: "department_subject_plan",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "type_id",
                table: "department_plan",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AlterColumn<int>(
                name: "head_of_department_id",
                table: "department",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.CreateTable(
                name: "lesson_plan_type",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    type_name = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__lesson_p__3213E83F865D98AE", x => x.id);
                });

            migrationBuilder.UpdateData(
                table: "department_plan",
                keyColumn: "id",
                keyValue: 1,
                columns: new[] { "create_at", "type_id" },
                values: new object[] { new DateTime(2024, 3, 25, 20, 30, 41, 158, DateTimeKind.Local).AddTicks(3509), 2 });

            migrationBuilder.UpdateData(
                table: "department_subject_plan",
                keyColumn: "id",
                keyValue: 1,
                columns: new[] { "create_at", "type_id" },
                values: new object[] { new DateTime(2024, 3, 25, 20, 30, 41, 158, DateTimeKind.Local).AddTicks(3534), 1 });

            migrationBuilder.UpdateData(
                table: "lesson_plan",
                keyColumn: "id",
                keyValue: 1,
                columns: new[] { "create_at", "type_id" },
                values: new object[] { new DateTime(2024, 3, 25, 20, 30, 41, 158, DateTimeKind.Local).AddTicks(3445), 4 });

            migrationBuilder.UpdateData(
                table: "lesson_plan",
                keyColumn: "id",
                keyValue: 2,
                columns: new[] { "create_at", "type_id" },
                values: new object[] { new DateTime(2024, 3, 25, 20, 30, 41, 158, DateTimeKind.Local).AddTicks(3450), 4 });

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

            migrationBuilder.UpdateData(
                table: "school",
                keyColumn: "id",
                keyValue: 1,
                column: "create_at",
                value: new DateTime(2024, 3, 25, 20, 30, 41, 158, DateTimeKind.Local).AddTicks(2803));

            migrationBuilder.UpdateData(
                table: "subject",
                keyColumn: "id",
                keyValue: 1,
                column: "subject_name",
                value: "Văn");

            migrationBuilder.UpdateData(
                table: "subject",
                keyColumn: "id",
                keyValue: 4,
                column: "subject_name",
                value: "Văn");

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 1,
                columns: new[] { "grade", "subject_name" },
                values: new object[] { 1, "Tiếng Việt" });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 2,
                columns: new[] { "grade", "subject_name" },
                values: new object[] { 2, "Tiếng Việt" });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 3,
                columns: new[] { "grade", "subject_name" },
                values: new object[] { 3, "Tiếng Việt" });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 4,
                columns: new[] { "grade", "subject_name" },
                values: new object[] { 4, "Tiếng Việt" });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 5,
                columns: new[] { "grade", "subject_name" },
                values: new object[] { 5, "Tiếng Việt" });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 6,
                column: "grade",
                value: 1);

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 7,
                column: "grade",
                value: 2);

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 8,
                column: "grade",
                value: 3);

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 9,
                columns: new[] { "grade", "subject_name" },
                values: new object[] { 4, "Toán" });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 10,
                columns: new[] { "grade", "subject_name" },
                values: new object[] { 5, "Toán" });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 11,
                columns: new[] { "grade", "subject_name" },
                values: new object[] { 1, "Đạo đức" });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 12,
                columns: new[] { "grade", "subject_name" },
                values: new object[] { 2, "Đạo đức" });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 13,
                columns: new[] { "grade", "subject_name" },
                values: new object[] { 3, "Đạo đức" });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 14,
                columns: new[] { "grade", "subject_name" },
                values: new object[] { 4, "Đạo đức" });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 15,
                columns: new[] { "grade", "subject_name" },
                values: new object[] { 5, "Đạo đức" });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 16,
                columns: new[] { "grade", "subject_name", "is_compulsory" },
                values: new object[] { 1, "Ngoại ngữ 1", false });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 17,
                columns: new[] { "grade", "subject_name", "is_compulsory" },
                values: new object[] { 2, "Ngoại ngữ 1", false });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 18,
                columns: new[] { "grade", "subject_name" },
                values: new object[] { 3, "Ngoại ngữ 1" });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 19,
                columns: new[] { "grade", "subject_name" },
                values: new object[] { 4, "Ngoại ngữ 1" });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 20,
                columns: new[] { "grade", "subject_name" },
                values: new object[] { 5, "Ngoại ngữ 1" });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 21,
                columns: new[] { "grade", "subject_name" },
                values: new object[] { 1, "Giáo dục thể chất" });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 22,
                columns: new[] { "grade", "subject_name" },
                values: new object[] { 2, "Giáo dục thể chất" });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 23,
                columns: new[] { "grade", "subject_name" },
                values: new object[] { 3, "Giáo dục thể chất" });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 24,
                columns: new[] { "grade", "subject_name" },
                values: new object[] { 4, "Giáo dục thể chất" });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 25,
                columns: new[] { "grade", "subject_name" },
                values: new object[] { 5, "Giáo dục thể chất" });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 26,
                columns: new[] { "grade", "subject_name" },
                values: new object[] { 1, "Âm nhạc" });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 27,
                columns: new[] { "grade", "subject_name" },
                values: new object[] { 2, "Âm nhạc" });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 28,
                columns: new[] { "grade", "subject_name" },
                values: new object[] { 3, "Âm nhạc" });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 29,
                columns: new[] { "grade", "subject_name" },
                values: new object[] { 4, "Âm nhạc" });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 30,
                columns: new[] { "grade", "subject_name" },
                values: new object[] { 5, "Âm nhạc" });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 31,
                columns: new[] { "grade", "subject_name" },
                values: new object[] { 1, "Mĩ thuật" });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 32,
                columns: new[] { "grade", "subject_name" },
                values: new object[] { 2, "Mĩ thuật" });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 33,
                columns: new[] { "grade", "subject_name" },
                values: new object[] { 3, "Mĩ thuật" });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 34,
                columns: new[] { "grade", "subject_name" },
                values: new object[] { 4, "Mĩ thuật" });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 35,
                columns: new[] { "grade", "subject_name" },
                values: new object[] { 5, "Mĩ thuật" });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 36,
                columns: new[] { "grade", "subject_name" },
                values: new object[] { 1, "Hoạt động trải nghiệm" });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 37,
                columns: new[] { "grade", "subject_name" },
                values: new object[] { 2, "Hoạt động trải nghiệm" });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 38,
                columns: new[] { "grade", "subject_name" },
                values: new object[] { 3, "Hoạt động trải nghiệm" });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 39,
                columns: new[] { "grade", "subject_name" },
                values: new object[] { 4, "Hoạt động trải nghiệm" });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 40,
                columns: new[] { "grade", "subject_name" },
                values: new object[] { 5, "Hoạt động trải nghiệm" });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 41,
                columns: new[] { "grade", "subject_name", "is_compulsory" },
                values: new object[] { 1, "Tiếng dân tộc thiểu số", false });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 42,
                columns: new[] { "grade", "subject_name", "is_compulsory" },
                values: new object[] { 2, "Tiếng dân tộc thiểu số", false });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 43,
                columns: new[] { "grade", "subject_name", "is_compulsory" },
                values: new object[] { 3, "Tiếng dân tộc thiểu số", false });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 44,
                columns: new[] { "grade", "subject_name", "is_compulsory" },
                values: new object[] { 4, "Tiếng dân tộc thiểu số", false });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 45,
                columns: new[] { "grade", "subject_name", "is_compulsory" },
                values: new object[] { 5, "Tiếng dân tộc thiểu số", false });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 46,
                columns: new[] { "grade", "subject_name" },
                values: new object[] { 1, " Tự nhiên và Xã hội " });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 47,
                columns: new[] { "grade", "subject_name" },
                values: new object[] { 2, " Tự nhiên và Xã hội " });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 48,
                columns: new[] { "grade", "subject_name" },
                values: new object[] { 3, " Tự nhiên và Xã hội " });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 49,
                columns: new[] { "grade", "subject_name" },
                values: new object[] { 3, "Tin học và Công nghệ" });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 50,
                columns: new[] { "grade", "subject_name" },
                values: new object[] { 4, "Tin học và Công nghệ" });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 51,
                columns: new[] { "grade", "subject_name" },
                values: new object[] { 5, "Tin học và Công nghệ" });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 52,
                columns: new[] { "grade", "subject_name" },
                values: new object[] { 1, "Lịch sử" });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 53,
                columns: new[] { "grade", "subject_name" },
                values: new object[] { 2, "Lịch sử" });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 54,
                columns: new[] { "grade", "subject_name" },
                values: new object[] { 3, "Lịch sử" });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 55,
                columns: new[] { "grade", "subject_name" },
                values: new object[] { 4, "Lịch sử" });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 56,
                columns: new[] { "grade", "subject_name" },
                values: new object[] { 5, "Lịch sử" });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 57,
                columns: new[] { "grade", "subject_name", "is_compulsory" },
                values: new object[] { 1, "Địa lí", true });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 58,
                columns: new[] { "grade", "subject_name", "is_compulsory" },
                values: new object[] { 2, "Địa lí", true });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 59,
                columns: new[] { "grade", "subject_name", "is_compulsory" },
                values: new object[] { 3, "Địa lí", true });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 60,
                columns: new[] { "grade", "subject_name", "is_compulsory" },
                values: new object[] { 4, "Địa lí", true });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 61,
                columns: new[] { "grade", "subject_name", "is_compulsory" },
                values: new object[] { 5, "Địa lí", true });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 62,
                columns: new[] { "grade", "subject_name", "is_compulsory" },
                values: new object[] { 4, "Khoa học", true });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 63,
                columns: new[] { "grade", "subject_name", "is_compulsory" },
                values: new object[] { 5, "Khoa học", true });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 64,
                columns: new[] { "grade", "subject_name", "is_compulsory" },
                values: new object[] { 6, "Ngữ văn", true });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 65,
                columns: new[] { "grade", "subject_name" },
                values: new object[] { 7, "Ngữ văn" });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 66,
                columns: new[] { "grade", "subject_name" },
                values: new object[] { 8, "Ngữ văn" });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 67,
                columns: new[] { "grade", "subject_name" },
                values: new object[] { 9, "Ngữ văn" });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 68,
                columns: new[] { "grade", "subject_name" },
                values: new object[] { 6, "Toán" });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 69,
                columns: new[] { "grade", "subject_name" },
                values: new object[] { 7, "Toán" });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 70,
                columns: new[] { "grade", "subject_name" },
                values: new object[] { 8, "Toán" });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 71,
                columns: new[] { "grade", "subject_name" },
                values: new object[] { 9, "Toán" });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 72,
                columns: new[] { "grade", "subject_name" },
                values: new object[] { 6, "Ngoại ngữ 1" });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 73,
                columns: new[] { "grade", "subject_name" },
                values: new object[] { 7, "Ngoại ngữ 1" });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 74,
                columns: new[] { "grade", "subject_name" },
                values: new object[] { 8, "Ngoại ngữ 1" });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 75,
                columns: new[] { "grade", "subject_name" },
                values: new object[] { 9, "Ngoại ngữ 1" });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 76,
                columns: new[] { "grade", "subject_name" },
                values: new object[] { 6, "Giáo dục công dân" });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 77,
                columns: new[] { "grade", "subject_name" },
                values: new object[] { 7, "Giáo dục công dân" });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 78,
                columns: new[] { "grade", "subject_name" },
                values: new object[] { 8, "Giáo dục công dân" });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 79,
                columns: new[] { "grade", "subject_name" },
                values: new object[] { 9, "Giáo dục công dân" });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 80,
                columns: new[] { "grade", "subject_name" },
                values: new object[] { 6, "Lịch sử và Địa lí - Lịch Sử" });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 81,
                columns: new[] { "grade", "subject_name" },
                values: new object[] { 7, "Lịch sử và Địa lí - Lịch Sử" });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 82,
                columns: new[] { "grade", "subject_name" },
                values: new object[] { 8, "Lịch sử và Địa lí - Lịch Sử" });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 83,
                columns: new[] { "grade", "subject_name" },
                values: new object[] { 9, "Lịch sử và Địa lí - Lịch Sử" });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 84,
                columns: new[] { "grade", "subject_name" },
                values: new object[] { 6, "Lịch sử và Địa lí - Địa Lí" });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 85,
                columns: new[] { "grade", "subject_name" },
                values: new object[] { 7, "Lịch sử và Địa lí - Địa Lí" });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 86,
                columns: new[] { "grade", "subject_name" },
                values: new object[] { 8, "Lịch sử và Địa lí - Địa Lí" });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 87,
                columns: new[] { "grade", "subject_name" },
                values: new object[] { 9, "Lịch sử và Địa lí - Địa Lí" });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 88,
                columns: new[] { "grade", "subject_name" },
                values: new object[] { 6, "Khoa học tự nhiên - Vật Lí" });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 89,
                columns: new[] { "grade", "subject_name" },
                values: new object[] { 7, "Khoa học tự nhiên - Vật Lí" });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 90,
                columns: new[] { "grade", "subject_name" },
                values: new object[] { 8, "Khoa học tự nhiên - Vật Lí" });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 91,
                columns: new[] { "grade", "subject_name", "is_compulsory" },
                values: new object[] { 9, "Khoa học tự nhiên - Vật Lí", true });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 92,
                columns: new[] { "grade", "subject_name", "is_compulsory" },
                values: new object[] { 6, "Khoa học tự nhiên - Hóa Học", true });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 93,
                columns: new[] { "grade", "subject_name", "is_compulsory" },
                values: new object[] { 7, "Khoa học tự nhiên - Hóa Học", true });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 94,
                columns: new[] { "grade", "subject_name", "is_compulsory" },
                values: new object[] { 8, "Khoa học tự nhiên - Hóa Học", true });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 95,
                columns: new[] { "grade", "subject_name", "is_compulsory" },
                values: new object[] { 9, "Khoa học tự nhiên - Hóa Học", true });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 96,
                columns: new[] { "grade", "subject_name", "is_compulsory" },
                values: new object[] { 6, "Khoa học tự nhiên - Sinh Học", true });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 97,
                columns: new[] { "grade", "subject_name", "is_compulsory" },
                values: new object[] { 7, "Khoa học tự nhiên - Sinh Học", true });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 98,
                columns: new[] { "grade", "subject_name", "is_compulsory" },
                values: new object[] { 8, "Khoa học tự nhiên - Sinh Học", true });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 99,
                columns: new[] { "grade", "subject_name", "is_compulsory" },
                values: new object[] { 9, "Khoa học tự nhiên - Sinh Học", true });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 100,
                columns: new[] { "grade", "subject_name", "is_compulsory" },
                values: new object[] { 6, "Công nghệ", true });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 101,
                columns: new[] { "grade", "subject_name", "is_compulsory" },
                values: new object[] { 7, "Công nghệ", true });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 102,
                columns: new[] { "grade", "subject_name", "is_compulsory" },
                values: new object[] { 8, "Công nghệ", true });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 103,
                columns: new[] { "grade", "subject_name", "is_compulsory" },
                values: new object[] { 9, "Công nghệ", true });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 104,
                columns: new[] { "grade", "subject_name", "is_compulsory" },
                values: new object[] { 6, "Tin học", true });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 105,
                columns: new[] { "grade", "subject_name", "is_compulsory" },
                values: new object[] { 7, "Tin học", true });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 106,
                columns: new[] { "grade", "subject_name", "is_compulsory" },
                values: new object[] { 8, "Tin học", true });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 107,
                columns: new[] { "grade", "subject_name", "is_compulsory" },
                values: new object[] { 9, "Tin học", true });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 108,
                columns: new[] { "grade", "subject_name", "is_compulsory" },
                values: new object[] { 6, "Giáo dục thể chất", true });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 109,
                columns: new[] { "grade", "subject_name", "is_compulsory" },
                values: new object[] { 7, "Giáo dục thể chất", true });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 110,
                columns: new[] { "grade", "subject_name", "is_compulsory" },
                values: new object[] { 8, "Giáo dục thể chất", true });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 111,
                columns: new[] { "grade", "subject_name", "is_compulsory" },
                values: new object[] { 9, "Giáo dục thể chất", true });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 112,
                columns: new[] { "grade", "is_compulsory" },
                values: new object[] { 6, true });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 113,
                columns: new[] { "grade", "is_compulsory" },
                values: new object[] { 7, true });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 114,
                columns: new[] { "grade", "is_compulsory" },
                values: new object[] { 8, true });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 115,
                columns: new[] { "grade", "subject_name", "is_compulsory" },
                values: new object[] { 9, "Âm nhạc", true });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 116,
                columns: new[] { "grade", "is_compulsory" },
                values: new object[] { 6, true });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 117,
                columns: new[] { "grade", "is_compulsory" },
                values: new object[] { 7, true });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 118,
                columns: new[] { "grade", "subject_name", "is_compulsory" },
                values: new object[] { 8, "Mĩ thuật", true });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 119,
                columns: new[] { "grade", "subject_name", "is_compulsory" },
                values: new object[] { 9, "Mĩ thuật", true });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 120,
                column: "grade",
                value: 6);

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 121,
                columns: new[] { "grade", "subject_name" },
                values: new object[] { 7, "Tiếng dân tộc thiểu số" });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 122,
                columns: new[] { "grade", "subject_name" },
                values: new object[] { 8, "Tiếng dân tộc thiểu số" });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 123,
                columns: new[] { "grade", "subject_name" },
                values: new object[] { 9, "Tiếng dân tộc thiểu số" });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 124,
                columns: new[] { "grade", "subject_name", "is_compulsory" },
                values: new object[] { 6, "Ngoại ngữ 2", false });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 125,
                columns: new[] { "grade", "subject_name", "is_compulsory" },
                values: new object[] { 7, "Ngoại ngữ 2", false });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 126,
                columns: new[] { "grade", "subject_name", "is_compulsory" },
                values: new object[] { 8, "Ngoại ngữ 2", false });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 127,
                columns: new[] { "grade", "subject_name", "is_compulsory" },
                values: new object[] { 9, "Ngoại ngữ 2", false });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 128,
                columns: new[] { "grade", "subject_name" },
                values: new object[] { 10, "Ngữ văn" });

            migrationBuilder.UpdateData(
                table: "subject_in_overall_program",
                keyColumn: "id",
                keyValue: 129,
                columns: new[] { "grade", "subject_name" },
                values: new object[] { 11, "Ngữ văn" });

            migrationBuilder.InsertData(
                table: "subject_in_overall_program",
                columns: new[] { "id", "grade", "subject_name", "is_compulsory" },
                values: new object[,]
                {
                    { 130, 12, "Ngữ văn", true },
                    { 131, 10, "Toán", true },
                    { 132, 11, "Toán", true },
                    { 133, 12, "Toán", true },
                    { 134, 10, "Ngoại ngữ 1", true },
                    { 135, 11, "Ngoại ngữ 1", true },
                    { 136, 12, "Ngoại ngữ 1", true },
                    { 137, 10, "Lịch sử", true },
                    { 138, 11, "Lịch sử", true },
                    { 139, 12, "Lịch sử", true },
                    { 140, 10, "Giáo dục thể chất", true },
                    { 141, 11, "Giáo dục thể chất", true },
                    { 142, 12, "Giáo dục thể chất", true },
                    { 143, 10, "Giáo dục quốc phòng và an ninh", true },
                    { 144, 11, "Giáo dục quốc phòng và an ninh", true },
                    { 145, 12, "Giáo dục quốc phòng và an ninh", true },
                    { 146, 10, "Địa lí", false },
                    { 147, 11, "Địa lí", false },
                    { 148, 12, "Địa lí", false },
                    { 149, 10, "Giáo dục kinh tế và pháp luật", false },
                    { 150, 11, "Giáo dục kinh tế và pháp luật", false },
                    { 151, 12, "Giáo dục kinh tế và pháp luật", false },
                    { 152, 10, "Vật lí", false },
                    { 153, 11, "Vật lí", false },
                    { 154, 12, "Vật lí", false },
                    { 155, 10, "Hóa học", false },
                    { 156, 11, "Hóa học", false },
                    { 157, 12, "Hóa học", false },
                    { 158, 10, "Sinh học", false },
                    { 159, 11, "Sinh học", false },
                    { 160, 12, "Sinh học", false },
                    { 161, 10, "Công nghệ", false },
                    { 162, 11, "Công nghệ", false },
                    { 163, 12, "Công nghệ", false },
                    { 164, 10, "Tin học", false },
                    { 165, 11, "Tin học", false },
                    { 166, 12, "Tin học", false },
                    { 167, 10, "Âm nhạc", false },
                    { 168, 11, "Âm nhạc", false },
                    { 169, 12, "Âm nhạc", false },
                    { 170, 10, "Mĩ thuật", false },
                    { 171, 11, "Mĩ thuật", false },
                    { 172, 12, "Mĩ thuật", false }
                });

            migrationBuilder.UpdateData(
                table: "subject_plan",
                keyColumn: "id",
                keyValue: 1,
                columns: new[] { "create_at", "type_id" },
                values: new object[] { new DateTime(2024, 3, 25, 20, 30, 41, 158, DateTimeKind.Local).AddTicks(3480), 3 });

            migrationBuilder.UpdateData(
                table: "subject_teacher_detail",
                keyColumn: "id",
                keyValue: 2,
                column: "teacher_id",
                value: 4);

            migrationBuilder.UpdateData(
                table: "subject_teacher_detail",
                keyColumn: "id",
                keyValue: 6,
                column: "teacher_id",
                value: 4);

            migrationBuilder.UpdateData(
                table: "user",
                keyColumn: "id",
                keyValue: 1,
                columns: new[] { "create_at", "dob", "password" },
                values: new object[] { new DateTime(2024, 3, 25, 20, 30, 41, 158, DateTimeKind.Local).AddTicks(2858), new DateOnly(9999, 12, 31), "123" });

            migrationBuilder.UpdateData(
                table: "user",
                keyColumn: "id",
                keyValue: 2,
                columns: new[] { "create_at", "dob", "password" },
                values: new object[] { new DateTime(2024, 3, 25, 20, 30, 41, 158, DateTimeKind.Local).AddTicks(2863), new DateOnly(9999, 12, 31), "123" });

            migrationBuilder.UpdateData(
                table: "user",
                keyColumn: "id",
                keyValue: 3,
                columns: new[] { "create_at", "dob", "password" },
                values: new object[] { new DateTime(2024, 3, 25, 20, 30, 41, 158, DateTimeKind.Local).AddTicks(2866), new DateOnly(9999, 12, 31), "123" });

            migrationBuilder.UpdateData(
                table: "user",
                keyColumn: "id",
                keyValue: 4,
                columns: new[] { "create_at", "dob", "password" },
                values: new object[] { new DateTime(2024, 3, 25, 20, 30, 41, 158, DateTimeKind.Local).AddTicks(2869), new DateOnly(9999, 12, 31), "123" });

            migrationBuilder.UpdateData(
                table: "user",
                keyColumn: "id",
                keyValue: 5,
                columns: new[] { "create_at", "dob", "password" },
                values: new object[] { new DateTime(2024, 3, 25, 20, 30, 41, 158, DateTimeKind.Local).AddTicks(2871), new DateOnly(9999, 12, 31), "123" });

            migrationBuilder.UpdateData(
                table: "user",
                keyColumn: "id",
                keyValue: 6,
                columns: new[] { "create_at", "dob", "password" },
                values: new object[] { new DateTime(2024, 3, 25, 20, 30, 41, 158, DateTimeKind.Local).AddTicks(2875), new DateOnly(9999, 12, 31), "123" });

            migrationBuilder.CreateIndex(
                name: "IX_subject_plan_type_id",
                table: "subject_plan",
                column: "type_id");

            migrationBuilder.CreateIndex(
                name: "IX_lesson_plan_type_id",
                table: "lesson_plan",
                column: "type_id");

            migrationBuilder.CreateIndex(
                name: "IX_department_subject_plan_type_id",
                table: "department_subject_plan",
                column: "type_id");

            migrationBuilder.CreateIndex(
                name: "IX_department_plan_type_id",
                table: "department_plan",
                column: "type_id");

            migrationBuilder.AddForeignKey(
                name: "FK__depart_pl__type",
                table: "department_plan",
                column: "type_id",
                principalTable: "lesson_plan_type",
                principalColumn: "id");

            migrationBuilder.AddForeignKey(
                name: "FK__depart_subj_pl__type",
                table: "department_subject_plan",
                column: "type_id",
                principalTable: "lesson_plan_type",
                principalColumn: "id");

            migrationBuilder.AddForeignKey(
                name: "FK__lesson_pl__type___571DF1D5",
                table: "lesson_plan",
                column: "type_id",
                principalTable: "lesson_plan_type",
                principalColumn: "id");

            migrationBuilder.AddForeignKey(
                name: "FK__subject_pl__type",
                table: "subject_plan",
                column: "type_id",
                principalTable: "lesson_plan_type",
                principalColumn: "id");
        }
    }
}