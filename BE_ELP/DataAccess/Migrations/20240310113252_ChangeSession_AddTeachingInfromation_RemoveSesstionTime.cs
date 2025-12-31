using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ELP_DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class ChangeSession_AddTeachingInfromation_RemoveSesstionTime : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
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

            migrationBuilder.DropTable(
                name: "session_time");

            migrationBuilder.DropIndex(
                name: "IX_session_class_id",
                table: "session");

            migrationBuilder.DropIndex(
                name: "IX_session_semester_id",
                table: "session");

            migrationBuilder.DropIndex(
                name: "IX_session_teacher_id",
                table: "session");

            migrationBuilder.DropColumn(
                name: "class_id",
                table: "session");

            migrationBuilder.DropColumn(
                name: "semester_id",
                table: "session");

            migrationBuilder.DropColumn(
                name: "teacher_id",
                table: "session");

            migrationBuilder.RenameColumn(
                name: "subject_id",
                table: "session",
                newName: "teaching_information_id");

            migrationBuilder.RenameIndex(
                name: "IX_session_subject_id",
                table: "session",
                newName: "IX_session_teaching_information_id");

            migrationBuilder.CreateTable(
                name: "teaching_information",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    class_id = table.Column<int>(type: "int", nullable: false),
                    subject_id = table.Column<int>(type: "int", nullable: false),
                    semester_id = table.Column<int>(type: "int", nullable: false),
                    teacher_id = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_teaching_information", x => x.id);
                    table.ForeignKey(
                        name: "FK__teaching__infor__class",
                        column: x => x.class_id,
                        principalTable: "class",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK__teaching__infor__semeste",
                        column: x => x.semester_id,
                        principalTable: "semester",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK__teaching__infor__subject",
                        column: x => x.subject_id,
                        principalTable: "subject",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK__teaching__infor__teacher",
                        column: x => x.teacher_id,
                        principalTable: "user",
                        principalColumn: "id");
                });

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

            migrationBuilder.CreateIndex(
                name: "IX_teaching_information_class_id",
                table: "teaching_information",
                column: "class_id");

            migrationBuilder.CreateIndex(
                name: "IX_teaching_information_semester_id",
                table: "teaching_information",
                column: "semester_id");

            migrationBuilder.CreateIndex(
                name: "IX_teaching_information_subject_id",
                table: "teaching_information",
                column: "subject_id");

            migrationBuilder.CreateIndex(
                name: "IX_teaching_information_teacher_id",
                table: "teaching_information",
                column: "teacher_id");

            migrationBuilder.AddForeignKey(
                name: "FK_session_teaching_information",
                table: "session",
                column: "teaching_information_id",
                principalTable: "teaching_information",
                principalColumn: "id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_session_teaching_information",
                table: "session");

            migrationBuilder.DropTable(
                name: "teaching_information");

            migrationBuilder.RenameColumn(
                name: "teaching_information_id",
                table: "session",
                newName: "subject_id");

            migrationBuilder.RenameIndex(
                name: "IX_session_teaching_information_id",
                table: "session",
                newName: "IX_session_subject_id");

            migrationBuilder.AddColumn<int>(
                name: "class_id",
                table: "session",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "semester_id",
                table: "session",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "teacher_id",
                table: "session",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "session_time",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    school_id = table.Column<int>(type: "int", nullable: false),
                    end_time = table.Column<DateTime>(type: "datetime", nullable: false),
                    start_time = table.Column<DateTime>(type: "datetime", nullable: false)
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
                table: "school",
                keyColumn: "id",
                keyValue: 1,
                column: "create_at",
                value: new DateTime(2024, 3, 9, 0, 33, 55, 988, DateTimeKind.Local).AddTicks(3629));

            migrationBuilder.UpdateData(
                table: "user",
                keyColumn: "id",
                keyValue: 1,
                column: "create_at",
                value: new DateTime(2024, 3, 9, 0, 33, 55, 988, DateTimeKind.Local).AddTicks(3677));

            migrationBuilder.UpdateData(
                table: "user",
                keyColumn: "id",
                keyValue: 2,
                column: "create_at",
                value: new DateTime(2024, 3, 9, 0, 33, 55, 988, DateTimeKind.Local).AddTicks(3682));

            migrationBuilder.UpdateData(
                table: "user",
                keyColumn: "id",
                keyValue: 3,
                column: "create_at",
                value: new DateTime(2024, 3, 9, 0, 33, 55, 988, DateTimeKind.Local).AddTicks(3685));

            migrationBuilder.CreateIndex(
                name: "IX_session_class_id",
                table: "session",
                column: "class_id");

            migrationBuilder.CreateIndex(
                name: "IX_session_semester_id",
                table: "session",
                column: "semester_id");

            migrationBuilder.CreateIndex(
                name: "IX_session_teacher_id",
                table: "session",
                column: "teacher_id");

            migrationBuilder.CreateIndex(
                name: "IX_session_time_school_id",
                table: "session_time",
                column: "school_id");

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
        }
    }
}