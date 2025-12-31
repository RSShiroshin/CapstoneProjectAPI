using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ELP_DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class ChangeSemesterToSchoolYear : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_semester_school",
                table: "semester");

            migrationBuilder.DropForeignKey(
                name: "FK__teaching__infor__semeste",
                table: "teaching_information");

            migrationBuilder.DropPrimaryKey(
                name: "PK__semester__3213E83F99CFC393",
                table: "semester");

            migrationBuilder.RenameTable(
                name: "semester",
                newName: "school_year");

            migrationBuilder.RenameColumn(
                name: "semester_id",
                table: "teaching_information",
                newName: "school_year_id");

            migrationBuilder.RenameIndex(
                name: "IX_teaching_information_semester_id",
                table: "teaching_information",
                newName: "IX_teaching_information_school_year_id");

            migrationBuilder.RenameColumn(
                name: "semester_name",
                table: "school_year",
                newName: "school_year_name");

            migrationBuilder.RenameIndex(
                name: "IX_semester_school_id",
                table: "school_year",
                newName: "IX_school_year_school_id");

            migrationBuilder.AddPrimaryKey(
                name: "PK__school__year",
                table: "school_year",
                column: "id");

            migrationBuilder.UpdateData(
                table: "department_plan",
                keyColumn: "id",
                keyValue: 1,
                column: "create_at",
                value: new DateTime(2024, 4, 11, 15, 43, 16, 790, DateTimeKind.Local).AddTicks(4298));

            migrationBuilder.UpdateData(
                table: "department_subject_plan",
                keyColumn: "id",
                keyValue: 1,
                column: "create_at",
                value: new DateTime(2024, 4, 11, 15, 43, 16, 790, DateTimeKind.Local).AddTicks(4319));

            migrationBuilder.UpdateData(
                table: "lesson_plan",
                keyColumn: "id",
                keyValue: 1,
                column: "create_at",
                value: new DateTime(2024, 4, 11, 15, 43, 16, 790, DateTimeKind.Local).AddTicks(4246));

            migrationBuilder.UpdateData(
                table: "lesson_plan",
                keyColumn: "id",
                keyValue: 2,
                column: "create_at",
                value: new DateTime(2024, 4, 11, 15, 43, 16, 790, DateTimeKind.Local).AddTicks(4252));

            migrationBuilder.UpdateData(
                table: "school",
                keyColumn: "id",
                keyValue: 1,
                column: "create_at",
                value: new DateTime(2024, 4, 11, 15, 43, 16, 790, DateTimeKind.Local).AddTicks(3790));

            migrationBuilder.UpdateData(
                table: "school_year",
                keyColumn: "id",
                keyValue: 1,
                column: "school_year_name",
                value: "Kỳ 1- 2024");

            migrationBuilder.UpdateData(
                table: "subject_plan",
                keyColumn: "id",
                keyValue: 1,
                column: "create_at",
                value: new DateTime(2024, 4, 11, 15, 43, 16, 790, DateTimeKind.Local).AddTicks(4275));

            migrationBuilder.UpdateData(
                table: "teaching_information",
                keyColumn: "id",
                keyValue: 1,
                column: "school_year_id",
                value: 1);

            migrationBuilder.UpdateData(
                table: "teaching_information",
                keyColumn: "id",
                keyValue: 2,
                column: "school_year_id",
                value: 1);

            migrationBuilder.UpdateData(
                table: "user",
                keyColumn: "id",
                keyValue: 1,
                column: "create_at",
                value: new DateTime(2024, 4, 11, 15, 43, 16, 790, DateTimeKind.Local).AddTicks(3841));

            migrationBuilder.UpdateData(
                table: "user",
                keyColumn: "id",
                keyValue: 2,
                column: "create_at",
                value: new DateTime(2024, 4, 11, 15, 43, 16, 790, DateTimeKind.Local).AddTicks(3847));

            migrationBuilder.UpdateData(
                table: "user",
                keyColumn: "id",
                keyValue: 3,
                column: "create_at",
                value: new DateTime(2024, 4, 11, 15, 43, 16, 790, DateTimeKind.Local).AddTicks(3851));

            migrationBuilder.UpdateData(
                table: "user",
                keyColumn: "id",
                keyValue: 4,
                column: "create_at",
                value: new DateTime(2024, 4, 11, 15, 43, 16, 790, DateTimeKind.Local).AddTicks(3854));

            migrationBuilder.UpdateData(
                table: "user",
                keyColumn: "id",
                keyValue: 5,
                column: "create_at",
                value: new DateTime(2024, 4, 11, 15, 43, 16, 790, DateTimeKind.Local).AddTicks(3856));

            migrationBuilder.UpdateData(
                table: "user",
                keyColumn: "id",
                keyValue: 6,
                column: "create_at",
                value: new DateTime(2024, 4, 11, 15, 43, 16, 790, DateTimeKind.Local).AddTicks(3860));

            migrationBuilder.AddForeignKey(
                name: "FK_school_year_school",
                table: "school_year",
                column: "school_id",
                principalTable: "school",
                principalColumn: "id");

            migrationBuilder.AddForeignKey(
                name: "FK__teaching__infor__school_yea",
                table: "teaching_information",
                column: "school_year_id",
                principalTable: "school_year",
                principalColumn: "id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_school_year_school",
                table: "school_year");

            migrationBuilder.DropForeignKey(
                name: "FK__teaching__infor__school_yea",
                table: "teaching_information");

            migrationBuilder.DropPrimaryKey(
                name: "PK__school__year",
                table: "school_year");

            migrationBuilder.RenameTable(
                name: "school_year",
                newName: "semester");

            migrationBuilder.RenameColumn(
                name: "school_year_id",
                table: "teaching_information",
                newName: "semester_id");

            migrationBuilder.RenameIndex(
                name: "IX_teaching_information_school_year_id",
                table: "teaching_information",
                newName: "IX_teaching_information_semester_id");

            migrationBuilder.RenameColumn(
                name: "school_year_name",
                table: "semester",
                newName: "semester_name");

            migrationBuilder.RenameIndex(
                name: "IX_school_year_school_id",
                table: "semester",
                newName: "IX_semester_school_id");

            migrationBuilder.AddPrimaryKey(
                name: "PK__semester__3213E83F99CFC393",
                table: "semester",
                column: "id");

            migrationBuilder.UpdateData(
                table: "department_plan",
                keyColumn: "id",
                keyValue: 1,
                column: "create_at",
                value: new DateTime(2024, 4, 9, 15, 54, 55, 83, DateTimeKind.Local).AddTicks(4229));

            migrationBuilder.UpdateData(
                table: "department_subject_plan",
                keyColumn: "id",
                keyValue: 1,
                column: "create_at",
                value: new DateTime(2024, 4, 9, 15, 54, 55, 83, DateTimeKind.Local).AddTicks(4249));

            migrationBuilder.UpdateData(
                table: "lesson_plan",
                keyColumn: "id",
                keyValue: 1,
                column: "create_at",
                value: new DateTime(2024, 4, 9, 15, 54, 55, 83, DateTimeKind.Local).AddTicks(4173));

            migrationBuilder.UpdateData(
                table: "lesson_plan",
                keyColumn: "id",
                keyValue: 2,
                column: "create_at",
                value: new DateTime(2024, 4, 9, 15, 54, 55, 83, DateTimeKind.Local).AddTicks(4177));

            migrationBuilder.UpdateData(
                table: "school",
                keyColumn: "id",
                keyValue: 1,
                column: "create_at",
                value: new DateTime(2024, 4, 9, 15, 54, 55, 83, DateTimeKind.Local).AddTicks(3742));

            migrationBuilder.UpdateData(
                table: "semester",
                keyColumn: "id",
                keyValue: 1,
                column: "semester_name",
                value: null);

            migrationBuilder.UpdateData(
                table: "subject_plan",
                keyColumn: "id",
                keyValue: 1,
                column: "create_at",
                value: new DateTime(2024, 4, 9, 15, 54, 55, 83, DateTimeKind.Local).AddTicks(4202));

            migrationBuilder.UpdateData(
                table: "teaching_information",
                keyColumn: "id",
                keyValue: 1,
                column: "semester_id",
                value: 0);

            migrationBuilder.UpdateData(
                table: "teaching_information",
                keyColumn: "id",
                keyValue: 2,
                column: "semester_id",
                value: 0);

            migrationBuilder.UpdateData(
                table: "user",
                keyColumn: "id",
                keyValue: 1,
                column: "create_at",
                value: new DateTime(2024, 4, 9, 15, 54, 55, 83, DateTimeKind.Local).AddTicks(3798));

            migrationBuilder.UpdateData(
                table: "user",
                keyColumn: "id",
                keyValue: 2,
                column: "create_at",
                value: new DateTime(2024, 4, 9, 15, 54, 55, 83, DateTimeKind.Local).AddTicks(3803));

            migrationBuilder.UpdateData(
                table: "user",
                keyColumn: "id",
                keyValue: 3,
                column: "create_at",
                value: new DateTime(2024, 4, 9, 15, 54, 55, 83, DateTimeKind.Local).AddTicks(3806));

            migrationBuilder.UpdateData(
                table: "user",
                keyColumn: "id",
                keyValue: 4,
                column: "create_at",
                value: new DateTime(2024, 4, 9, 15, 54, 55, 83, DateTimeKind.Local).AddTicks(3809));

            migrationBuilder.UpdateData(
                table: "user",
                keyColumn: "id",
                keyValue: 5,
                column: "create_at",
                value: new DateTime(2024, 4, 9, 15, 54, 55, 83, DateTimeKind.Local).AddTicks(3812));

            migrationBuilder.UpdateData(
                table: "user",
                keyColumn: "id",
                keyValue: 6,
                column: "create_at",
                value: new DateTime(2024, 4, 9, 15, 54, 55, 83, DateTimeKind.Local).AddTicks(3815));

            migrationBuilder.AddForeignKey(
                name: "FK_semester_school",
                table: "semester",
                column: "school_id",
                principalTable: "school",
                principalColumn: "id");

            migrationBuilder.AddForeignKey(
                name: "FK__teaching__infor__semeste",
                table: "teaching_information",
                column: "semester_id",
                principalTable: "semester",
                principalColumn: "id");
        }
    }
}