using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ELP_DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class BigUpdateDatabase : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK__departmen__head___5070F446",
                table: "department");

            migrationBuilder.DropForeignKey(
                name: "FK__departmen__schoo__4D94879B",
                table: "department");

            migrationBuilder.DropForeignKey(
                name: "FK_district_province",
                table: "district");

            migrationBuilder.DropForeignKey(
                name: "FK_lesson_subject_subject_id",
                table: "lesson");

            migrationBuilder.DropForeignKey(
                name: "FK__lesson_pl__lesso__4CA06362",
                table: "lesson_plan");

            migrationBuilder.DropForeignKey(
                name: "FK__lesson_pl__type___4BAC3F29",
                table: "lesson_plan");

            migrationBuilder.DropForeignKey(
                name: "FK__lesson_pl__user___4AB81AF0",
                table: "lesson_plan");

            migrationBuilder.DropForeignKey(
                name: "FK_notification_user_user_id",
                table: "notification");

            migrationBuilder.DropForeignKey(
                name: "FK_school_district",
                table: "school");

            migrationBuilder.DropForeignKey(
                name: "FK_school_province",
                table: "school");

            migrationBuilder.DropForeignKey(
                name: "FK_session_class",
                table: "session");

            migrationBuilder.DropForeignKey(
                name: "FK_session_semester",
                table: "session");

            migrationBuilder.DropForeignKey(
                name: "FK_session_subject",
                table: "session");

            migrationBuilder.DropForeignKey(
                name: "FK_session_user",
                table: "session");

            migrationBuilder.DropForeignKey(
                name: "FK__subject__departm__4E88ABD4",
                table: "subject");

            migrationBuilder.DropForeignKey(
                name: "FK_subject_school",
                table: "subject");

            migrationBuilder.DropForeignKey(
                name: "FK__subject_t__subje__5165187F",
                table: "subject_teacher_detail");

            migrationBuilder.DropForeignKey(
                name: "FK__subject_t__teach__52593CB8",
                table: "subject_teacher_detail");

            migrationBuilder.DropForeignKey(
                name: "FK__user__school_id__49C3F6B7",
                table: "user");

            migrationBuilder.DropForeignKey(
                name: "FK__user_role__roleI__48CFD27E",
                table: "user_role");

            migrationBuilder.DropForeignKey(
                name: "FK__user_role__userI__47DBAE45",
                table: "user_role");

            migrationBuilder.DropPrimaryKey(
                name: "PK_user_role",
                table: "user_role");

            migrationBuilder.DropPrimaryKey(
                name: "PK_session",
                table: "session");

            migrationBuilder.DropPrimaryKey(
                name: "PK_semester",
                table: "semester");

            migrationBuilder.DropPrimaryKey(
                name: "PK_province",
                table: "province");

            migrationBuilder.DropPrimaryKey(
                name: "PK__lesson_p__3213E83FABE13751",
                table: "lesson_plan_type");

            migrationBuilder.DropPrimaryKey(
                name: "PK_district",
                table: "district");

            migrationBuilder.DropPrimaryKey(
                name: "PK_class",
                table: "class");

            migrationBuilder.RenameColumn(
                name: "is_disable",
                table: "subject",
                newName: "is_disabled");

            migrationBuilder.RenameColumn(
                name: "Time",
                table: "notification",
                newName: "time");

            migrationBuilder.RenameColumn(
                name: "is_read",
                table: "notification",
                newName: "is_readed");

            migrationBuilder.RenameColumn(
                name: "is_approve",
                table: "lesson_plan",
                newName: "is_approved");

            migrationBuilder.RenameColumn(
                name: "CreateAt",
                table: "department",
                newName: "create_at");

            migrationBuilder.RenameColumn(
                name: "is_disable",
                table: "department",
                newName: "is_disabled");

            migrationBuilder.RenameIndex(
                name: "IX_department_head_of_depart_id",
                table: "department",
                newName: "IX_department_head_of_department_id");

            migrationBuilder.AlterColumn<string>(
                name: "phone_number",
                table: "user",
                type: "nvarchar(15)",
                maxLength: 15,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "varchar(15)",
                oldUnicode: false,
                oldMaxLength: 15);

            migrationBuilder.AlterColumn<int>(
                name: "school_id",
                table: "subject",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "department_id",
                table: "subject",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddColumn<int>(
                name: "repeat_id",
                table: "session",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "session_name",
                table: "session",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AlterColumn<string>(
                name: "semester_name",
                table: "semester",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<string>(
                name: "province_code",
                table: "school",
                type: "nchar(5)",
                fixedLength: true,
                maxLength: 5,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(5)",
                oldMaxLength: 5,
                oldDefaultValueSql: "((0))");

            migrationBuilder.AlterColumn<string>(
                name: "district_code",
                table: "school",
                type: "nchar(5)",
                fixedLength: true,
                maxLength: 5,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(5)",
                oldMaxLength: 5,
                oldDefaultValueSql: "((0))");

            migrationBuilder.AlterColumn<string>(
                name: "role_name",
                table: "role",
                type: "nvarchar(30)",
                maxLength: 30,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(20)",
                oldMaxLength: 20);

            migrationBuilder.AlterColumn<string>(
                name: "province_code",
                table: "province",
                type: "nchar(5)",
                fixedLength: true,
                maxLength: 5,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(5)",
                oldMaxLength: 5);

            migrationBuilder.AlterColumn<string>(
                name: "saved_name",
                table: "lesson_plan",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50);

            migrationBuilder.AddColumn<int>(
                name: "subject_id",
                table: "lesson_plan",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AlterColumn<string>(
                name: "lesson_name",
                table: "lesson",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(200)",
                oldMaxLength: 200);

            migrationBuilder.AlterColumn<string>(
                name: "description",
                table: "lesson",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "province_code",
                table: "district",
                type: "nchar(5)",
                fixedLength: true,
                maxLength: 5,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(5)",
                oldMaxLength: 5);

            migrationBuilder.AlterColumn<string>(
                name: "district_code",
                table: "district",
                type: "nchar(5)",
                fixedLength: true,
                maxLength: 5,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(5)",
                oldMaxLength: 5);

            migrationBuilder.AlterColumn<int>(
                name: "grade",
                table: "class",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "class_name",
                table: "class",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50);

            migrationBuilder.AddColumn<int>(
                name: "homeroom_teacher_id",
                table: "class",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddPrimaryKey(
                name: "PK__user_rol__3213E83F508AD0EC",
                table: "user_role",
                column: "id");

            migrationBuilder.AddPrimaryKey(
                name: "PK__session__3213E83F2D638260",
                table: "session",
                column: "id");

            migrationBuilder.AddPrimaryKey(
                name: "PK__semester__3213E83F99CFC393",
                table: "semester",
                column: "id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_province_code",
                table: "province",
                column: "province_code")
                .Annotation("SqlServer:Clustered", false);

            migrationBuilder.AddPrimaryKey(
                name: "PK__lesson_p__3213E83F865D98AE",
                table: "lesson_plan_type",
                column: "id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_district",
                table: "district",
                column: "district_code")
                .Annotation("SqlServer:Clustered", false);

            migrationBuilder.AddPrimaryKey(
                name: "PK__class__3213E83F862BAAA7",
                table: "class",
                column: "id");

            migrationBuilder.CreateTable(
                name: "session_repeat",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    freq = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    repeat_gap = table.Column<int>(type: "int", nullable: false),
                    by_day = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    until = table.Column<DateTime>(type: "datetime", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__session___3213E83FC7D0EA48", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "session_time",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    start_time = table.Column<DateTime>(type: "datetime", nullable: false),
                    end_time = table.Column<DateTime>(type: "datetime", nullable: false),
                    school_id = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__session___3213E83FCEC55B36", x => x.id);
                    table.ForeignKey(
                        name: "FK__session_t__schoo__66603565",
                        column: x => x.school_id,
                        principalTable: "school",
                        principalColumn: "id");
                });

            migrationBuilder.UpdateData(
                table: "lesson_plan",
                keyColumn: "id",
                keyValue: 1,
                columns: new[] { "create_at", "subject_id" },
                values: new object[] { new DateTime(2024, 3, 5, 3, 19, 37, 399, DateTimeKind.Local).AddTicks(6388), 1 });

            migrationBuilder.UpdateData(
                table: "school",
                keyColumn: "id",
                keyValue: 1,
                column: "create_at",
                value: new DateTime(2024, 3, 5, 3, 19, 37, 399, DateTimeKind.Local).AddTicks(6238));

            migrationBuilder.UpdateData(
                table: "subject",
                keyColumn: "id",
                keyValue: 1,
                column: "school_id",
                value: 1);

            migrationBuilder.UpdateData(
                table: "user",
                keyColumn: "id",
                keyValue: 1,
                column: "create_at",
                value: new DateTime(2024, 3, 5, 3, 19, 37, 399, DateTimeKind.Local).AddTicks(6282));

            migrationBuilder.UpdateData(
                table: "user",
                keyColumn: "id",
                keyValue: 2,
                column: "create_at",
                value: new DateTime(2024, 3, 5, 3, 19, 37, 399, DateTimeKind.Local).AddTicks(6287));

            migrationBuilder.UpdateData(
                table: "user",
                keyColumn: "id",
                keyValue: 3,
                column: "create_at",
                value: new DateTime(2024, 3, 5, 3, 19, 37, 399, DateTimeKind.Local).AddTicks(6289));

            migrationBuilder.CreateIndex(
                name: "IX_session_repeat_id",
                table: "session",
                column: "repeat_id");

            migrationBuilder.CreateIndex(
                name: "IX_lesson_plan_subject_id",
                table: "lesson_plan",
                column: "subject_id");

            migrationBuilder.CreateIndex(
                name: "IX_class_homeroom_teacher_id",
                table: "class",
                column: "homeroom_teacher_id");

            migrationBuilder.CreateIndex(
                name: "IX_session_time_school_id",
                table: "session_time",
                column: "school_id");

            migrationBuilder.AddForeignKey(
                name: "FK_class_user",
                table: "class",
                column: "homeroom_teacher_id",
                principalTable: "user",
                principalColumn: "id");

            migrationBuilder.AddForeignKey(
                name: "FK__departmen__head___5BE2A6F2",
                table: "department",
                column: "head_of_department_id",
                principalTable: "user",
                principalColumn: "id");

            migrationBuilder.AddForeignKey(
                name: "FK__departmen__schoo__59063A47",
                table: "department",
                column: "school_id",
                principalTable: "school",
                principalColumn: "id");

            migrationBuilder.AddForeignKey(
                name: "FK_province_district",
                table: "district",
                column: "province_code",
                principalTable: "province",
                principalColumn: "province_code");

            migrationBuilder.AddForeignKey(
                name: "FK__lesson__subject___5AEE82B9",
                table: "lesson",
                column: "subject_id",
                principalTable: "subject",
                principalColumn: "id");

            migrationBuilder.AddForeignKey(
                name: "FK__lesson_pl__lesso__5812160E",
                table: "lesson_plan",
                column: "lesson_id",
                principalTable: "lesson",
                principalColumn: "id");

            migrationBuilder.AddForeignKey(
                name: "FK__lesson_pl__subje__68487DD7",
                table: "lesson_plan",
                column: "subject_id",
                principalTable: "subject",
                principalColumn: "id");

            migrationBuilder.AddForeignKey(
                name: "FK__lesson_pl__type___571DF1D5",
                table: "lesson_plan",
                column: "type_id",
                principalTable: "lesson_plan_type",
                principalColumn: "id");

            migrationBuilder.AddForeignKey(
                name: "FK__lesson_pl__user___5629CD9C",
                table: "lesson_plan",
                column: "user_id",
                principalTable: "user",
                principalColumn: "id");

            migrationBuilder.AddForeignKey(
                name: "FK__notificat__user___60A75C0F",
                table: "notification",
                column: "user_id",
                principalTable: "user",
                principalColumn: "id");

            migrationBuilder.AddForeignKey(
                name: "FK_district_school",
                table: "school",
                column: "district_code",
                principalTable: "district",
                principalColumn: "district_code");

            migrationBuilder.AddForeignKey(
                name: "FK_province_school",
                table: "school",
                column: "province_code",
                principalTable: "province",
                principalColumn: "province_code");

            migrationBuilder.AddForeignKey(
                name: "FK__session__class_i__619B8048",
                table: "session",
                column: "class_id",
                principalTable: "class",
                principalColumn: "id");

            migrationBuilder.AddForeignKey(
                name: "FK__session__semeste__628FA481",
                table: "session",
                column: "semester_id",
                principalTable: "semester",
                principalColumn: "id");

            migrationBuilder.AddForeignKey(
                name: "FK__session__subject__6383C8BA",
                table: "session",
                column: "subject_id",
                principalTable: "subject",
                principalColumn: "id");

            migrationBuilder.AddForeignKey(
                name: "FK__session__teacher__6477ECF3",
                table: "session",
                column: "teacher_id",
                principalTable: "user",
                principalColumn: "id");

            migrationBuilder.AddForeignKey(
                name: "FK_session_session_repeat",
                table: "session",
                column: "repeat_id",
                principalTable: "session_repeat",
                principalColumn: "id");

            migrationBuilder.AddForeignKey(
                name: "FK__subject__departm__59FA5E80",
                table: "subject",
                column: "department_id",
                principalTable: "department",
                principalColumn: "id");

            migrationBuilder.AddForeignKey(
                name: "FK__subject__school___656C112C",
                table: "subject",
                column: "school_id",
                principalTable: "school",
                principalColumn: "id");

            migrationBuilder.AddForeignKey(
                name: "FK__subject_t__subje__5CD6CB2B",
                table: "subject_teacher_detail",
                column: "subject_id",
                principalTable: "subject",
                principalColumn: "id");

            migrationBuilder.AddForeignKey(
                name: "FK__subject_t__teach__5DCAEF64",
                table: "subject_teacher_detail",
                column: "teacher_id",
                principalTable: "user",
                principalColumn: "id");

            migrationBuilder.AddForeignKey(
                name: "FK__user__school_id__5535A963",
                table: "user",
                column: "school_id",
                principalTable: "school",
                principalColumn: "id");

            migrationBuilder.AddForeignKey(
                name: "FK__user_role__roleI__5441852A",
                table: "user_role",
                column: "roleId",
                principalTable: "role",
                principalColumn: "id");

            migrationBuilder.AddForeignKey(
                name: "FK__user_role__userI__534D60F1",
                table: "user_role",
                column: "userId",
                principalTable: "user",
                principalColumn: "id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_class_user",
                table: "class");

            migrationBuilder.DropForeignKey(
                name: "FK__departmen__head___5BE2A6F2",
                table: "department");

            migrationBuilder.DropForeignKey(
                name: "FK__departmen__schoo__59063A47",
                table: "department");

            migrationBuilder.DropForeignKey(
                name: "FK_province_district",
                table: "district");

            migrationBuilder.DropForeignKey(
                name: "FK__lesson__subject___5AEE82B9",
                table: "lesson");

            migrationBuilder.DropForeignKey(
                name: "FK__lesson_pl__lesso__5812160E",
                table: "lesson_plan");

            migrationBuilder.DropForeignKey(
                name: "FK__lesson_pl__subje__68487DD7",
                table: "lesson_plan");

            migrationBuilder.DropForeignKey(
                name: "FK__lesson_pl__type___571DF1D5",
                table: "lesson_plan");

            migrationBuilder.DropForeignKey(
                name: "FK__lesson_pl__user___5629CD9C",
                table: "lesson_plan");

            migrationBuilder.DropForeignKey(
                name: "FK__notificat__user___60A75C0F",
                table: "notification");

            migrationBuilder.DropForeignKey(
                name: "FK_district_school",
                table: "school");

            migrationBuilder.DropForeignKey(
                name: "FK_province_school",
                table: "school");

            migrationBuilder.DropForeignKey(
                name: "FK__session__class_i__619B8048",
                table: "session");

            migrationBuilder.DropForeignKey(
                name: "FK__session__semeste__628FA481",
                table: "session");

            migrationBuilder.DropForeignKey(
                name: "FK__session__subject__6383C8BA",
                table: "session");

            migrationBuilder.DropForeignKey(
                name: "FK__session__teacher__6477ECF3",
                table: "session");

            migrationBuilder.DropForeignKey(
                name: "FK_session_session_repeat",
                table: "session");

            migrationBuilder.DropForeignKey(
                name: "FK__subject__departm__59FA5E80",
                table: "subject");

            migrationBuilder.DropForeignKey(
                name: "FK__subject__school___656C112C",
                table: "subject");

            migrationBuilder.DropForeignKey(
                name: "FK__subject_t__subje__5CD6CB2B",
                table: "subject_teacher_detail");

            migrationBuilder.DropForeignKey(
                name: "FK__subject_t__teach__5DCAEF64",
                table: "subject_teacher_detail");

            migrationBuilder.DropForeignKey(
                name: "FK__user__school_id__5535A963",
                table: "user");

            migrationBuilder.DropForeignKey(
                name: "FK__user_role__roleI__5441852A",
                table: "user_role");

            migrationBuilder.DropForeignKey(
                name: "FK__user_role__userI__534D60F1",
                table: "user_role");

            migrationBuilder.DropTable(
                name: "session_repeat");

            migrationBuilder.DropTable(
                name: "session_time");

            migrationBuilder.DropPrimaryKey(
                name: "PK__user_rol__3213E83F508AD0EC",
                table: "user_role");

            migrationBuilder.DropPrimaryKey(
                name: "PK__session__3213E83F2D638260",
                table: "session");

            migrationBuilder.DropIndex(
                name: "IX_session_repeat_id",
                table: "session");

            migrationBuilder.DropPrimaryKey(
                name: "PK__semester__3213E83F99CFC393",
                table: "semester");

            migrationBuilder.DropPrimaryKey(
                name: "PK_province_code",
                table: "province");

            migrationBuilder.DropPrimaryKey(
                name: "PK__lesson_p__3213E83F865D98AE",
                table: "lesson_plan_type");

            migrationBuilder.DropIndex(
                name: "IX_lesson_plan_subject_id",
                table: "lesson_plan");

            migrationBuilder.DropPrimaryKey(
                name: "PK_district",
                table: "district");

            migrationBuilder.DropPrimaryKey(
                name: "PK__class__3213E83F862BAAA7",
                table: "class");

            migrationBuilder.DropIndex(
                name: "IX_class_homeroom_teacher_id",
                table: "class");

            migrationBuilder.DropColumn(
                name: "repeat_id",
                table: "session");

            migrationBuilder.DropColumn(
                name: "session_name",
                table: "session");

            migrationBuilder.DropColumn(
                name: "subject_id",
                table: "lesson_plan");

            migrationBuilder.DropColumn(
                name: "homeroom_teacher_id",
                table: "class");

            migrationBuilder.RenameColumn(
                name: "is_disabled",
                table: "subject",
                newName: "is_disable");

            migrationBuilder.RenameColumn(
                name: "time",
                table: "notification",
                newName: "Time");

            migrationBuilder.RenameColumn(
                name: "is_readed",
                table: "notification",
                newName: "is_read");

            migrationBuilder.RenameColumn(
                name: "is_approved",
                table: "lesson_plan",
                newName: "is_approve");

            migrationBuilder.RenameColumn(
                name: "create_at",
                table: "department",
                newName: "CreateAt");

            migrationBuilder.RenameColumn(
                name: "is_disabled",
                table: "department",
                newName: "is_disable");

            migrationBuilder.RenameIndex(
                name: "IX_department_head_of_department_id",
                table: "department",
                newName: "IX_department_head_of_depart_id");

            migrationBuilder.AlterColumn<string>(
                name: "phone_number",
                table: "user",
                type: "varchar(15)",
                unicode: false,
                maxLength: 15,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(15)",
                oldMaxLength: 15);

            migrationBuilder.AlterColumn<int>(
                name: "school_id",
                table: "subject",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<int>(
                name: "department_id",
                table: "subject",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<string>(
                name: "semester_name",
                table: "semester",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(20)",
                oldMaxLength: 20);

            migrationBuilder.AlterColumn<string>(
                name: "province_code",
                table: "school",
                type: "nvarchar(5)",
                maxLength: 5,
                nullable: false,
                defaultValueSql: "((0))",
                oldClrType: typeof(string),
                oldType: "nchar(5)",
                oldFixedLength: true,
                oldMaxLength: 5);

            migrationBuilder.AlterColumn<string>(
                name: "district_code",
                table: "school",
                type: "nvarchar(5)",
                maxLength: 5,
                nullable: false,
                defaultValueSql: "((0))",
                oldClrType: typeof(string),
                oldType: "nchar(5)",
                oldFixedLength: true,
                oldMaxLength: 5);

            migrationBuilder.AlterColumn<string>(
                name: "role_name",
                table: "role",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(30)",
                oldMaxLength: 30);

            migrationBuilder.AlterColumn<string>(
                name: "province_code",
                table: "province",
                type: "nvarchar(5)",
                maxLength: 5,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nchar(5)",
                oldFixedLength: true,
                oldMaxLength: 5);

            migrationBuilder.AlterColumn<string>(
                name: "saved_name",
                table: "lesson_plan",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(20)",
                oldMaxLength: 20);

            migrationBuilder.AlterColumn<string>(
                name: "lesson_name",
                table: "lesson",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100);

            migrationBuilder.AlterColumn<string>(
                name: "description",
                table: "lesson",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(500)",
                oldMaxLength: 500);

            migrationBuilder.AlterColumn<string>(
                name: "province_code",
                table: "district",
                type: "nvarchar(5)",
                maxLength: 5,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nchar(5)",
                oldFixedLength: true,
                oldMaxLength: 5);

            migrationBuilder.AlterColumn<string>(
                name: "district_code",
                table: "district",
                type: "nvarchar(5)",
                maxLength: 5,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nchar(5)",
                oldFixedLength: true,
                oldMaxLength: 5);

            migrationBuilder.AlterColumn<int>(
                name: "grade",
                table: "class",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<string>(
                name: "class_name",
                table: "class",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(20)",
                oldMaxLength: 20);

            migrationBuilder.AddPrimaryKey(
                name: "PK_user_role",
                table: "user_role",
                column: "id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_session",
                table: "session",
                column: "id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_semester",
                table: "semester",
                column: "id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_province",
                table: "province",
                column: "province_code");

            migrationBuilder.AddPrimaryKey(
                name: "PK__lesson_p__3213E83FABE13751",
                table: "lesson_plan_type",
                column: "id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_district",
                table: "district",
                column: "district_code");

            migrationBuilder.AddPrimaryKey(
                name: "PK_class",
                table: "class",
                column: "id");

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
                table: "subject",
                keyColumn: "id",
                keyValue: 1,
                column: "school_id",
                value: null);

            migrationBuilder.UpdateData(
                table: "user",
                keyColumn: "id",
                keyValue: 1,
                column: "create_at",
                value: new DateTime(2024, 3, 3, 23, 47, 52, 998, DateTimeKind.Local).AddTicks(2620));

            migrationBuilder.UpdateData(
                table: "user",
                keyColumn: "id",
                keyValue: 2,
                column: "create_at",
                value: new DateTime(2024, 3, 3, 23, 47, 52, 998, DateTimeKind.Local).AddTicks(2626));

            migrationBuilder.UpdateData(
                table: "user",
                keyColumn: "id",
                keyValue: 3,
                column: "create_at",
                value: new DateTime(2024, 3, 3, 23, 47, 52, 998, DateTimeKind.Local).AddTicks(2629));

            migrationBuilder.AddForeignKey(
                name: "FK__departmen__head___5070F446",
                table: "department",
                column: "head_of_department_id",
                principalTable: "user",
                principalColumn: "id");

            migrationBuilder.AddForeignKey(
                name: "FK__departmen__schoo__4D94879B",
                table: "department",
                column: "school_id",
                principalTable: "school",
                principalColumn: "id");

            migrationBuilder.AddForeignKey(
                name: "FK_district_province",
                table: "district",
                column: "province_code",
                principalTable: "province",
                principalColumn: "province_code");

            migrationBuilder.AddForeignKey(
                name: "FK_lesson_subject_subject_id",
                table: "lesson",
                column: "subject_id",
                principalTable: "subject",
                principalColumn: "id");

            migrationBuilder.AddForeignKey(
                name: "FK__lesson_pl__lesso__4CA06362",
                table: "lesson_plan",
                column: "lesson_id",
                principalTable: "lesson",
                principalColumn: "id");

            migrationBuilder.AddForeignKey(
                name: "FK__lesson_pl__type___4BAC3F29",
                table: "lesson_plan",
                column: "type_id",
                principalTable: "lesson_plan_type",
                principalColumn: "id");

            migrationBuilder.AddForeignKey(
                name: "FK__lesson_pl__user___4AB81AF0",
                table: "lesson_plan",
                column: "user_id",
                principalTable: "user",
                principalColumn: "id");

            migrationBuilder.AddForeignKey(
                name: "FK_notification_user_user_id",
                table: "notification",
                column: "user_id",
                principalTable: "user",
                principalColumn: "id");

            migrationBuilder.AddForeignKey(
                name: "FK_school_district",
                table: "school",
                column: "district_code",
                principalTable: "district",
                principalColumn: "district_code");

            migrationBuilder.AddForeignKey(
                name: "FK_school_province",
                table: "school",
                column: "province_code",
                principalTable: "province",
                principalColumn: "province_code");

            migrationBuilder.AddForeignKey(
                name: "FK_session_class",
                table: "session",
                column: "class_id",
                principalTable: "class",
                principalColumn: "id");

            migrationBuilder.AddForeignKey(
                name: "FK_session_semester",
                table: "session",
                column: "semester_id",
                principalTable: "semester",
                principalColumn: "id");

            migrationBuilder.AddForeignKey(
                name: "FK_session_subject",
                table: "session",
                column: "subject_id",
                principalTable: "subject",
                principalColumn: "id");

            migrationBuilder.AddForeignKey(
                name: "FK_session_user",
                table: "session",
                column: "teacher_id",
                principalTable: "user",
                principalColumn: "id");

            migrationBuilder.AddForeignKey(
                name: "FK__subject__departm__4E88ABD4",
                table: "subject",
                column: "department_id",
                principalTable: "department",
                principalColumn: "id");

            migrationBuilder.AddForeignKey(
                name: "FK_subject_school",
                table: "subject",
                column: "school_id",
                principalTable: "school",
                principalColumn: "id");

            migrationBuilder.AddForeignKey(
                name: "FK__subject_t__subje__5165187F",
                table: "subject_teacher_detail",
                column: "subject_id",
                principalTable: "subject",
                principalColumn: "id");

            migrationBuilder.AddForeignKey(
                name: "FK__subject_t__teach__52593CB8",
                table: "subject_teacher_detail",
                column: "teacher_id",
                principalTable: "user",
                principalColumn: "id");

            migrationBuilder.AddForeignKey(
                name: "FK__user__school_id__49C3F6B7",
                table: "user",
                column: "school_id",
                principalTable: "school",
                principalColumn: "id");

            migrationBuilder.AddForeignKey(
                name: "FK__user_role__roleI__48CFD27E",
                table: "user_role",
                column: "roleId",
                principalTable: "role",
                principalColumn: "id");

            migrationBuilder.AddForeignKey(
                name: "FK__user_role__userI__47DBAE45",
                table: "user_role",
                column: "userId",
                principalTable: "user",
                principalColumn: "id");
        }
    }
}