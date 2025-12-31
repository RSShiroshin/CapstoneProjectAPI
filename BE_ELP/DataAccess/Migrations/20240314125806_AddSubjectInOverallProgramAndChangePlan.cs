using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace ELP_DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class AddSubjectInOverallProgramAndChangePlan : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "is_approved",
                table: "subject_plan");

            migrationBuilder.DropColumn(
                name: "is_done",
                table: "subject_plan");

            migrationBuilder.DropColumn(
                name: "is_approved",
                table: "lesson_plan");

            migrationBuilder.DropColumn(
                name: "is_done",
                table: "lesson_plan");

            migrationBuilder.DropColumn(
                name: "is_approved",
                table: "department_plan");

            migrationBuilder.DropColumn(
                name: "is_done",
                table: "department_plan");

            migrationBuilder.AddColumn<int>(
                name: "status",
                table: "subject_plan",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AlterColumn<int>(
                name: "teaching_information_id",
                table: "session",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<int>(
                name: "status",
                table: "lesson_plan",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "status",
                table: "department_plan",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "department_subject_plan",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    department_id = table.Column<int>(type: "int", nullable: false),
                    subject_id = table.Column<int>(type: "int", nullable: false),
                    type_id = table.Column<int>(type: "int", nullable: false),
                    department_subject_plan_name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    saved_name = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    file_extension = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    file_url = table.Column<string>(type: "text", nullable: true),
                    status = table.Column<int>(type: "int", nullable: false),
                    create_at = table.Column<DateTime>(type: "datetime", nullable: false),
                    update_at = table.Column<DateTime>(type: "datetime", nullable: true),
                    delete_at = table.Column<DateTime>(type: "datetime", nullable: true),
                    user_id = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__department_subject_plan", x => x.id);
                    table.ForeignKey(
                        name: "FK__depart_subj_pl__type",
                        column: x => x.type_id,
                        principalTable: "lesson_plan_type",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK__depart_subj_pl__user",
                        column: x => x.user_id,
                        principalTable: "user",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK__department_subj_pl__depart",
                        column: x => x.department_id,
                        principalTable: "department",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK__department_subj_pl__subj",
                        column: x => x.subject_id,
                        principalTable: "subject",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "subject_in_overall_program",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    subject_name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    grade = table.Column<int>(type: "int", nullable: false),
                    is_compulsory = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__subject__overall", x => x.id);
                });

            migrationBuilder.UpdateData(
                table: "school",
                keyColumn: "id",
                keyValue: 1,
                column: "create_at",
                value: new DateTime(2024, 3, 14, 19, 58, 6, 284, DateTimeKind.Local).AddTicks(1216));

            migrationBuilder.InsertData(
                table: "subject_in_overall_program",
                columns: new[] { "id", "grade", "subject_name", "is_compulsory" },
                values: new object[,]
                {
                    { 1, 1, "Tiếng Việt", true },
                    { 2, 2, "Tiếng Việt", true },
                    { 3, 3, "Tiếng Việt", true },
                    { 4, 4, "Tiếng Việt", true },
                    { 5, 5, "Tiếng Việt", true },
                    { 6, 1, "Toán", true },
                    { 7, 2, "Toán", true },
                    { 8, 3, "Toán", true },
                    { 9, 4, "Toán", true },
                    { 10, 5, "Toán", true },
                    { 11, 1, "Đạo đức", true },
                    { 12, 2, "Đạo đức", true },
                    { 13, 3, "Đạo đức", true },
                    { 14, 4, "Đạo đức", true },
                    { 15, 5, "Đạo đức", true },
                    { 16, 1, "Ngoại ngữ 1", false },
                    { 17, 2, "Ngoại ngữ 1", false },
                    { 18, 3, "Ngoại ngữ 1", true },
                    { 19, 4, "Ngoại ngữ 1", true },
                    { 20, 5, "Ngoại ngữ 1", true },
                    { 21, 1, "Giáo dục thể chất", true },
                    { 22, 2, "Giáo dục thể chất", true },
                    { 23, 3, "Giáo dục thể chất", true },
                    { 24, 4, "Giáo dục thể chất", true },
                    { 25, 5, "Giáo dục thể chất", true },
                    { 26, 1, "Âm nhạc", true },
                    { 27, 2, "Âm nhạc", true },
                    { 28, 3, "Âm nhạc", true },
                    { 29, 4, "Âm nhạc", true },
                    { 30, 5, "Âm nhạc", true },
                    { 31, 1, "Mĩ thuật", true },
                    { 32, 2, "Mĩ thuật", true },
                    { 33, 3, "Mĩ thuật", true },
                    { 34, 4, "Mĩ thuật", true },
                    { 35, 5, "Mĩ thuật", true },
                    { 36, 1, "Hoạt động trải nghiệm", true },
                    { 37, 2, "Hoạt động trải nghiệm", true },
                    { 38, 3, "Hoạt động trải nghiệm", true },
                    { 39, 4, "Hoạt động trải nghiệm", true },
                    { 40, 5, "Hoạt động trải nghiệm", true },
                    { 41, 1, "Tiếng dân tộc thiểu số", false },
                    { 42, 2, "Tiếng dân tộc thiểu số", false },
                    { 43, 3, "Tiếng dân tộc thiểu số", false },
                    { 44, 4, "Tiếng dân tộc thiểu số", false },
                    { 45, 5, "Tiếng dân tộc thiểu số", false },
                    { 46, 1, " Tự nhiên và Xã hội ", true },
                    { 47, 2, " Tự nhiên và Xã hội ", true },
                    { 48, 3, " Tự nhiên và Xã hội ", true },
                    { 49, 3, "Tin học và Công nghệ", true },
                    { 50, 4, "Tin học và Công nghệ", true },
                    { 51, 5, "Tin học và Công nghệ", true },
                    { 52, 1, "Lịch sử", true },
                    { 53, 2, "Lịch sử", true },
                    { 54, 3, "Lịch sử", true },
                    { 55, 4, "Lịch sử", true },
                    { 56, 5, "Lịch sử", true },
                    { 57, 1, "Địa lí", true },
                    { 58, 2, "Địa lí", true },
                    { 59, 3, "Địa lí", true },
                    { 60, 4, "Địa lí", true },
                    { 61, 5, "Địa lí", true },
                    { 62, 4, "Khoa học", true },
                    { 63, 5, "Khoa học", true },
                    { 64, 6, "Ngữ văn", true },
                    { 65, 7, "Ngữ văn", true },
                    { 66, 8, "Ngữ văn", true },
                    { 67, 9, "Ngữ văn", true },
                    { 68, 6, "Toán", true },
                    { 69, 7, "Toán", true },
                    { 70, 8, "Toán", true },
                    { 71, 9, "Toán", true },
                    { 72, 6, "Ngoại ngữ 1", true },
                    { 73, 7, "Ngoại ngữ 1", true },
                    { 74, 8, "Ngoại ngữ 1", true },
                    { 75, 9, "Ngoại ngữ 1", true },
                    { 76, 6, "Giáo dục công dân", true },
                    { 77, 7, "Giáo dục công dân", true },
                    { 78, 8, "Giáo dục công dân", true },
                    { 79, 9, "Giáo dục công dân", true },
                    { 80, 6, "Lịch sử và Địa lí - Lịch Sử", true },
                    { 81, 7, "Lịch sử và Địa lí - Lịch Sử", true },
                    { 82, 8, "Lịch sử và Địa lí - Lịch Sử", true },
                    { 83, 9, "Lịch sử và Địa lí - Lịch Sử", true },
                    { 84, 6, "Lịch sử và Địa lí - Địa Lí", true },
                    { 85, 7, "Lịch sử và Địa lí - Địa Lí", true },
                    { 86, 8, "Lịch sử và Địa lí - Địa Lí", true },
                    { 87, 9, "Lịch sử và Địa lí - Địa Lí", true },
                    { 88, 6, "Khoa học tự nhiên - Vật Lí", true },
                    { 89, 7, "Khoa học tự nhiên - Vật Lí", true },
                    { 90, 8, "Khoa học tự nhiên - Vật Lí", true },
                    { 91, 9, "Khoa học tự nhiên - Vật Lí", true },
                    { 92, 6, "Khoa học tự nhiên - Hóa Học", true },
                    { 93, 7, "Khoa học tự nhiên - Hóa Học", true },
                    { 94, 8, "Khoa học tự nhiên - Hóa Học", true },
                    { 95, 9, "Khoa học tự nhiên - Hóa Học", true },
                    { 96, 6, "Khoa học tự nhiên - Sinh Học", true },
                    { 97, 7, "Khoa học tự nhiên - Sinh Học", true },
                    { 98, 8, "Khoa học tự nhiên - Sinh Học", true },
                    { 99, 9, "Khoa học tự nhiên - Sinh Học", true },
                    { 100, 6, "Công nghệ", true },
                    { 101, 7, "Công nghệ", true },
                    { 102, 8, "Công nghệ", true },
                    { 103, 9, "Công nghệ", true },
                    { 104, 6, "Tin học", true },
                    { 105, 7, "Tin học", true },
                    { 106, 8, "Tin học", true },
                    { 107, 9, "Tin học", true },
                    { 108, 6, "Giáo dục thể chất", true },
                    { 109, 7, "Giáo dục thể chất", true },
                    { 110, 8, "Giáo dục thể chất", true },
                    { 111, 9, "Giáo dục thể chất", true },
                    { 112, 6, "Âm nhạc", true },
                    { 113, 7, "Âm nhạc", true },
                    { 114, 8, "Âm nhạc", true },
                    { 115, 9, "Âm nhạc", true },
                    { 116, 6, "Mĩ thuật", true },
                    { 117, 7, "Mĩ thuật", true },
                    { 118, 8, "Mĩ thuật", true },
                    { 119, 9, "Mĩ thuật", true },
                    { 120, 6, "Tiếng dân tộc thiểu số", false },
                    { 121, 7, "Tiếng dân tộc thiểu số", false },
                    { 122, 8, "Tiếng dân tộc thiểu số", false },
                    { 123, 9, "Tiếng dân tộc thiểu số", false },
                    { 124, 6, "Ngoại ngữ 2", false },
                    { 125, 7, "Ngoại ngữ 2", false },
                    { 126, 8, "Ngoại ngữ 2", false },
                    { 127, 9, "Ngoại ngữ 2", false },
                    { 128, 10, "Ngữ văn", true },
                    { 129, 11, "Ngữ văn", true },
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
                table: "user",
                keyColumn: "id",
                keyValue: 1,
                column: "create_at",
                value: new DateTime(2024, 3, 14, 19, 58, 6, 284, DateTimeKind.Local).AddTicks(1271));

            migrationBuilder.UpdateData(
                table: "user",
                keyColumn: "id",
                keyValue: 2,
                column: "create_at",
                value: new DateTime(2024, 3, 14, 19, 58, 6, 284, DateTimeKind.Local).AddTicks(1276));

            migrationBuilder.UpdateData(
                table: "user",
                keyColumn: "id",
                keyValue: 3,
                column: "create_at",
                value: new DateTime(2024, 3, 14, 19, 58, 6, 284, DateTimeKind.Local).AddTicks(1279));

            migrationBuilder.CreateIndex(
                name: "IX_department_subject_plan_department_id",
                table: "department_subject_plan",
                column: "department_id");

            migrationBuilder.CreateIndex(
                name: "IX_department_subject_plan_subject_id",
                table: "department_subject_plan",
                column: "subject_id");

            migrationBuilder.CreateIndex(
                name: "IX_department_subject_plan_type_id",
                table: "department_subject_plan",
                column: "type_id");

            migrationBuilder.CreateIndex(
                name: "IX_department_subject_plan_user_id",
                table: "department_subject_plan",
                column: "user_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "department_subject_plan");

            migrationBuilder.DropTable(
                name: "subject_in_overall_program");

            migrationBuilder.DropColumn(
                name: "status",
                table: "subject_plan");

            migrationBuilder.DropColumn(
                name: "status",
                table: "lesson_plan");

            migrationBuilder.DropColumn(
                name: "status",
                table: "department_plan");

            migrationBuilder.AddColumn<bool>(
                name: "is_approved",
                table: "subject_plan",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "is_done",
                table: "subject_plan",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AlterColumn<int>(
                name: "teaching_information_id",
                table: "session",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "is_approved",
                table: "lesson_plan",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "is_done",
                table: "lesson_plan",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "is_approved",
                table: "department_plan",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "is_done",
                table: "department_plan",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.UpdateData(
                table: "school",
                keyColumn: "id",
                keyValue: 1,
                column: "create_at",
                value: new DateTime(2024, 3, 10, 18, 32, 52, 169, DateTimeKind.Local).AddTicks(2476));

            migrationBuilder.UpdateData(
                table: "user",
                keyColumn: "id",
                keyValue: 1,
                column: "create_at",
                value: new DateTime(2024, 3, 10, 18, 32, 52, 169, DateTimeKind.Local).AddTicks(2523));

            migrationBuilder.UpdateData(
                table: "user",
                keyColumn: "id",
                keyValue: 2,
                column: "create_at",
                value: new DateTime(2024, 3, 10, 18, 32, 52, 169, DateTimeKind.Local).AddTicks(2529));

            migrationBuilder.UpdateData(
                table: "user",
                keyColumn: "id",
                keyValue: 3,
                column: "create_at",
                value: new DateTime(2024, 3, 10, 18, 32, 52, 169, DateTimeKind.Local).AddTicks(2531));
        }
    }
}