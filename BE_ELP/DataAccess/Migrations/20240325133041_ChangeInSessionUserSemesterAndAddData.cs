using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace ELP_DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class ChangeInSessionUserSemesterAndAddData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "facebook_token",
                table: "user");

            migrationBuilder.RenameColumn(
                name: "google_token",
                table: "user",
                newName: "refresh_token");

            migrationBuilder.AlterColumn<string>(
                name: "password",
                table: "user",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50);

            migrationBuilder.AddColumn<string>(
                name: "gmail",
                table: "user",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "subject_plan_name",
                table: "subject_plan",
                type: "nvarchar(255)",
                maxLength: 255,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<int>(
                name: "RepeatId",
                table: "session",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<int>(
                name: "school_id",
                table: "semester",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AlterColumn<string>(
                name: "lesson_plan_name",
                table: "lesson_plan",
                type: "nvarchar(255)",
                maxLength: 255,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<string>(
                name: "department_subject_plan_name",
                table: "department_subject_plan",
                type: "nvarchar(255)",
                maxLength: 255,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<string>(
                name: "department_plan_name",
                table: "department_plan",
                type: "nvarchar(255)",
                maxLength: 255,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50);

            migrationBuilder.InsertData(
                table: "class",
                columns: new[] { "id", "class_name", "grade", "homeroom_teacher_id", "school_id" },
                values: new object[,]
                {
                    { 1, "10A", 10, 2, 1 },
                    { 2, "10B", 10, 3, 1 }
                });

            migrationBuilder.InsertData(
                table: "department_plan",
                columns: new[] { "id", "create_at", "delete_at", "department_id", "file_extension", "file_url", "department_plan_name", "saved_name", "status", "type_id", "update_at", "user_id" },
                values: new object[] { 1, new DateTime(2024, 3, 25, 20, 30, 41, 158, DateTimeKind.Local).AddTicks(3509), null, 1, ".docx", "https://storage.googleapis.com/download/storage/v1/b/departmentplan/o/User__2__Department__1__Type_2.docx?generation=1710962601217690&alt=media", "PHỤ LỤC II - TỔ KHXH.docx", "User__2__Department__1__Type_2", 2, 2, null, 2 });

            migrationBuilder.InsertData(
                table: "department_subject_plan",
                columns: new[] { "id", "create_at", "delete_at", "department_id", "file_extension", "file_url", "department_subject_plan_name", "saved_name", "status", "subject_id", "type_id", "update_at", "user_id" },
                values: new object[] { 1, new DateTime(2024, 3, 25, 20, 30, 41, 158, DateTimeKind.Local).AddTicks(3534), null, 1, ".pdf", "https://storage.googleapis.com/download/storage/v1/b/departmentplan/o/User_2__Depart__1__Subject__1__Type_1.pdf?generation=1710962722217449&alt=media", "KH ANH 6 ,7,8,9  23-24.pdf", "User_2__Depart__1__Subject__1__Type_1", 2, 1, 1, null, 2 });

            migrationBuilder.UpdateData(
                table: "lesson",
                keyColumn: "id",
                keyValue: 1,
                column: "description",
                value: "Đây là Bài học đầu tiên");

            migrationBuilder.InsertData(
                table: "lesson_plan",
                columns: new[] { "id", "create_at", "delete_at", "file_extension", "file_url", "lesson_id", "lesson_plan_name", "saved_name", "status", "type_id", "update_at", "user_id" },
                values: new object[,]
                {
                    { 1, new DateTime(2024, 3, 25, 20, 30, 41, 158, DateTimeKind.Local).AddTicks(3445), null, ".zip", "https://storage.googleapis.com/download/storage/v1/b/ziplessonplan/o/User_3__Lesson__1__Type_4?generation=1710961259273821&alt=media", 1, "CourseTemplate.zip", "User_3__Lesson__1__Type_4", 2, 4, null, 3 },
                    { 2, new DateTime(2024, 3, 25, 20, 30, 41, 158, DateTimeKind.Local).AddTicks(3450), null, ".docx", "https://storage.googleapis.com/download/storage/v1/b/lessonplan/o/User_3__Lesson__1__Type_4.docx?generation=1710962223512642&alt=media", 1, "PL4-TUẦN 19 - VĂN 6 - HUỆ.docx", "User_3__Lesson__1__Type_4", 2, 4, null, 3 }
                });

            migrationBuilder.UpdateData(
                table: "school",
                keyColumn: "id",
                keyValue: 1,
                columns: new[] { "create_at", "school_level" },
                values: new object[] { new DateTime(2024, 3, 25, 20, 30, 41, 158, DateTimeKind.Local).AddTicks(2803), 3 });

            migrationBuilder.InsertData(
                table: "semester",
                columns: new[] { "id", "end_time", "school_id", "semester_name", "start_time" },
                values: new object[] { 1, new DateTime(2024, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, "Kỳ 1- 2024", new DateTime(2024, 3, 4, 0, 0, 0, 0, DateTimeKind.Unspecified) });

            migrationBuilder.UpdateData(
                table: "subject",
                keyColumn: "id",
                keyValue: 1,
                columns: new[] { "grade", "subject_name" },
                values: new object[] { 10, "Văn" });

            migrationBuilder.InsertData(
                table: "subject",
                columns: new[] { "id", "department_id", "grade", "is_disabled", "school_id", "subject_name" },
                values: new object[] { 4, 1, 12, false, 1, "Văn" });

            migrationBuilder.InsertData(
                table: "subject_plan",
                columns: new[] { "id", "create_at", "delete_at", "file_extension", "file_url", "subject_plan_name", "saved_name", "status", "subject_id", "type_id", "update_at", "user_id" },
                values: new object[] { 1, new DateTime(2024, 3, 25, 20, 30, 41, 158, DateTimeKind.Local).AddTicks(3480), null, ".docx", "https://storage.googleapis.com/download/storage/v1/b/subjectplan/o/User__3__Subject__1__Type_3.docx?generation=1710962489704172&alt=media", "PL3   NGỮ  VĂN 8  23-24.docx", "User__3__Subject__1__Type_3", 2, 1, 3, null, 3 });

            migrationBuilder.InsertData(
                table: "subject_teacher_detail",
                columns: new[] { "id", "subject_id", "teacher_id" },
                values: new object[] { 1, 1, 3 });

            migrationBuilder.UpdateData(
                table: "user",
                keyColumn: "id",
                keyValue: 1,
                columns: new[] { "create_at", "gmail" },
                values: new object[] { new DateTime(2024, 3, 25, 20, 30, 41, 158, DateTimeKind.Local).AddTicks(2858), null });

            migrationBuilder.UpdateData(
                table: "user",
                keyColumn: "id",
                keyValue: 2,
                columns: new[] { "create_at", "gmail" },
                values: new object[] { new DateTime(2024, 3, 25, 20, 30, 41, 158, DateTimeKind.Local).AddTicks(2863), null });

            migrationBuilder.UpdateData(
                table: "user",
                keyColumn: "id",
                keyValue: 3,
                columns: new[] { "create_at", "gmail" },
                values: new object[] { new DateTime(2024, 3, 25, 20, 30, 41, 158, DateTimeKind.Local).AddTicks(2866), null });

            migrationBuilder.UpdateData(
                table: "user",
                keyColumn: "id",
                keyValue: 4,
                columns: new[] { "create_at", "gmail" },
                values: new object[] { new DateTime(2024, 3, 25, 20, 30, 41, 158, DateTimeKind.Local).AddTicks(2869), null });

            migrationBuilder.InsertData(
                table: "user",
                columns: new[] { "id", "academic_level", "address", "create_at", "delete_at", "dob", "email", "fullname", "gender", "gmail", "password", "phone_number", "refresh_token", "school_id", "update_at" },
                values: new object[,]
                {
                    { 5, null, null, new DateTime(2024, 3, 25, 20, 30, 41, 158, DateTimeKind.Local).AddTicks(2871), null, new DateOnly(9999, 12, 31), "ducdthe161204@fpt.edu.vn", "Đức", false, "ducdthe161204@fpt.edu.vn", "123", "0123456789", null, 1, null },
                    { 6, null, null, new DateTime(2024, 3, 25, 20, 30, 41, 158, DateTimeKind.Local).AddTicks(2875), null, new DateOnly(9999, 12, 31), "kienvthe163577@fpt.edu.vn", "Kiên", false, "kienvthe163577@fpt.edu.vn", "123", "0123456789", null, 1, null }
                });

            migrationBuilder.InsertData(
                table: "department",
                columns: new[] { "id", "create_at", "department_name", "head_of_department_id", "is_disabled", "school_id" },
                values: new object[] { 2, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Tổ Khoa Học Tự Nhiên", 5, false, 1 });

            migrationBuilder.InsertData(
                table: "subject_teacher_detail",
                columns: new[] { "id", "subject_id", "teacher_id" },
                values: new object[,]
                {
                    { 5, 1, 5 },
                    { 6, 4, 4 }
                });

            migrationBuilder.InsertData(
                table: "teaching_information",
                columns: new[] { "id", "class_id", "semester_id", "subject_id", "teacher_id" },
                values: new object[,]
                {
                    { 1, 1, 1, 1, 3 },
                    { 2, 2, 1, 1, 2 }
                });

            migrationBuilder.InsertData(
                table: "user_role",
                columns: new[] { "id", "roleId", "userId" },
                values: new object[,]
                {
                    { 7, 3, 5 },
                    { 8, 2, 5 },
                    { 9, 3, 6 }
                });

            migrationBuilder.InsertData(
                table: "session",
                columns: new[] { "id", "RepeatId", "sesion_date", "session_number", "teaching_information_id" },
                values: new object[,]
                {
                    { 1, null, new DateTime(2024, 3, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 1 },
                    { 2, null, new DateTime(2024, 3, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 1 },
                    { 3, null, new DateTime(2024, 3, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 1 },
                    { 4, null, new DateTime(2024, 3, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, 1 },
                    { 5, null, new DateTime(2024, 3, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 2 },
                    { 6, null, new DateTime(2024, 3, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, 2 }
                });

            migrationBuilder.InsertData(
                table: "subject",
                columns: new[] { "id", "department_id", "grade", "is_disabled", "school_id", "subject_name" },
                values: new object[,]
                {
                    { 2, 2, 10, false, 1, "Toán" },
                    { 3, 2, 12, false, 1, "Toán" }
                });

            migrationBuilder.InsertData(
                table: "subject_teacher_detail",
                columns: new[] { "id", "subject_id", "teacher_id" },
                values: new object[,]
                {
                    { 2, 2, 4 },
                    { 3, 3, 5 },
                    { 4, 2, 3 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_semester_school_id",
                table: "semester",
                column: "school_id");

            migrationBuilder.AddForeignKey(
                name: "FK_semester_school",
                table: "semester",
                column: "school_id",
                principalTable: "school",
                principalColumn: "id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_semester_school",
                table: "semester");

            migrationBuilder.DropIndex(
                name: "IX_semester_school_id",
                table: "semester");

            migrationBuilder.DeleteData(
                table: "department_plan",
                keyColumn: "id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "department_subject_plan",
                keyColumn: "id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "lesson_plan",
                keyColumn: "id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "lesson_plan",
                keyColumn: "id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "session",
                keyColumn: "id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "session",
                keyColumn: "id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "session",
                keyColumn: "id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "session",
                keyColumn: "id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "session",
                keyColumn: "id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "session",
                keyColumn: "id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "subject_plan",
                keyColumn: "id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "subject_teacher_detail",
                keyColumn: "id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "subject_teacher_detail",
                keyColumn: "id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "subject_teacher_detail",
                keyColumn: "id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "subject_teacher_detail",
                keyColumn: "id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "subject_teacher_detail",
                keyColumn: "id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "subject_teacher_detail",
                keyColumn: "id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "user_role",
                keyColumn: "id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "user_role",
                keyColumn: "id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "user_role",
                keyColumn: "id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "subject",
                keyColumn: "id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "subject",
                keyColumn: "id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "subject",
                keyColumn: "id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "teaching_information",
                keyColumn: "id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "teaching_information",
                keyColumn: "id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "user",
                keyColumn: "id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "class",
                keyColumn: "id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "class",
                keyColumn: "id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "department",
                keyColumn: "id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "semester",
                keyColumn: "id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "user",
                keyColumn: "id",
                keyValue: 5);

            migrationBuilder.DropColumn(
                name: "gmail",
                table: "user");

            migrationBuilder.DropColumn(
                name: "school_id",
                table: "semester");

            migrationBuilder.RenameColumn(
                name: "refresh_token",
                table: "user",
                newName: "google_token");

            migrationBuilder.AlterColumn<string>(
                name: "password",
                table: "user",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(500)",
                oldMaxLength: 500);

            migrationBuilder.AddColumn<string>(
                name: "facebook_token",
                table: "user",
                type: "varchar(255)",
                unicode: false,
                maxLength: 255,
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "subject_plan_name",
                table: "subject_plan",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(255)",
                oldMaxLength: 255);

            migrationBuilder.AlterColumn<int>(
                name: "RepeatId",
                table: "session",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "lesson_plan_name",
                table: "lesson_plan",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(255)",
                oldMaxLength: 255);

            migrationBuilder.AlterColumn<string>(
                name: "department_subject_plan_name",
                table: "department_subject_plan",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(255)",
                oldMaxLength: 255);

            migrationBuilder.AlterColumn<string>(
                name: "department_plan_name",
                table: "department_plan",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(255)",
                oldMaxLength: 255);

            migrationBuilder.UpdateData(
                table: "lesson",
                keyColumn: "id",
                keyValue: 1,
                column: "description",
                value: "Đây là Bài học đầu tiên: Đừng như Nguyễn Quang Khải");

            migrationBuilder.UpdateData(
                table: "school",
                keyColumn: "id",
                keyValue: 1,
                columns: new[] { "create_at", "school_level" },
                values: new object[] { new DateTime(2024, 3, 16, 23, 4, 31, 601, DateTimeKind.Local).AddTicks(6786), 2 });

            migrationBuilder.UpdateData(
                table: "subject",
                keyColumn: "id",
                keyValue: 1,
                columns: new[] { "grade", "subject_name" },
                values: new object[] { 6, "Văn 6" });

            migrationBuilder.UpdateData(
                table: "user",
                keyColumn: "id",
                keyValue: 1,
                columns: new[] { "create_at", "facebook_token" },
                values: new object[] { new DateTime(2024, 3, 16, 23, 4, 31, 601, DateTimeKind.Local).AddTicks(6840), null });

            migrationBuilder.UpdateData(
                table: "user",
                keyColumn: "id",
                keyValue: 2,
                columns: new[] { "create_at", "facebook_token" },
                values: new object[] { new DateTime(2024, 3, 16, 23, 4, 31, 601, DateTimeKind.Local).AddTicks(6846), null });

            migrationBuilder.UpdateData(
                table: "user",
                keyColumn: "id",
                keyValue: 3,
                columns: new[] { "create_at", "facebook_token" },
                values: new object[] { new DateTime(2024, 3, 16, 23, 4, 31, 601, DateTimeKind.Local).AddTicks(6849), null });

            migrationBuilder.UpdateData(
                table: "user",
                keyColumn: "id",
                keyValue: 4,
                columns: new[] { "create_at", "facebook_token" },
                values: new object[] { new DateTime(2024, 3, 16, 23, 4, 31, 601, DateTimeKind.Local).AddTicks(6852), null });
        }
    }
}