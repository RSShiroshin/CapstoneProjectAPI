using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ELP_DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class SeperateLessonPlanInto2Table : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK__lesson_pl__depart__35509",
                table: "lesson_plan");

            migrationBuilder.DropForeignKey(
                name: "FK__lesson_pl__lesso__5812160E",
                table: "lesson_plan");

            migrationBuilder.DropForeignKey(
                name: "FK__lesson_pl__subje__68487DD7",
                table: "lesson_plan");

            migrationBuilder.DropIndex(
                name: "IX_lesson_plan_subject_id",
                table: "lesson_plan");

            migrationBuilder.DeleteData(
                table: "lesson_plan",
                keyColumn: "id",
                keyValue: 1);

            migrationBuilder.DropColumn(
                name: "department_id",
                table: "lesson_plan");

            migrationBuilder.DropColumn(
                name: "subject_id",
                table: "lesson_plan");

            migrationBuilder.AlterColumn<int>(
                name: "lesson_id",
                table: "lesson_plan",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.CreateTable(
                name: "department_plan",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    type_id = table.Column<int>(type: "int", nullable: false),
                    department_plan_name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    saved_name = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    file_extension = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    file_url = table.Column<string>(type: "text", nullable: true),
                    is_done = table.Column<bool>(type: "bit", nullable: false),
                    is_approved = table.Column<bool>(type: "bit", nullable: false),
                    create_at = table.Column<DateTime>(type: "datetime", nullable: false),
                    update_at = table.Column<DateTime>(type: "datetime", nullable: true),
                    delete_at = table.Column<DateTime>(type: "datetime", nullable: true),
                    user_id = table.Column<int>(type: "int", nullable: false),
                    department_id = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__department_plan", x => x.id);
                    table.ForeignKey(
                        name: "FK__depart_pl__type",
                        column: x => x.type_id,
                        principalTable: "lesson_plan_type",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK__depart_pl__user",
                        column: x => x.user_id,
                        principalTable: "user",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK__department_pl__depart",
                        column: x => x.department_id,
                        principalTable: "department",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "subject_plan",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    type_id = table.Column<int>(type: "int", nullable: false),
                    subject_plan_name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    saved_name = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    file_extension = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    file_url = table.Column<string>(type: "text", nullable: true),
                    is_done = table.Column<bool>(type: "bit", nullable: false),
                    is_approved = table.Column<bool>(type: "bit", nullable: false),
                    create_at = table.Column<DateTime>(type: "datetime", nullable: false),
                    update_at = table.Column<DateTime>(type: "datetime", nullable: true),
                    delete_at = table.Column<DateTime>(type: "datetime", nullable: true),
                    user_id = table.Column<int>(type: "int", nullable: false),
                    subject_id = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__subject_plan", x => x.id);
                    table.ForeignKey(
                        name: "FK__subject_pl__subject",
                        column: x => x.subject_id,
                        principalTable: "subject",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK__subject_pl__type",
                        column: x => x.type_id,
                        principalTable: "lesson_plan_type",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK__subject_pl__user",
                        column: x => x.user_id,
                        principalTable: "user",
                        principalColumn: "id");
                });

            migrationBuilder.UpdateData(
                table: "school",
                keyColumn: "id",
                keyValue: 1,
                column: "create_at",
                value: new DateTime(2024, 3, 5, 22, 28, 19, 875, DateTimeKind.Local).AddTicks(3526));

            migrationBuilder.UpdateData(
                table: "user",
                keyColumn: "id",
                keyValue: 1,
                column: "create_at",
                value: new DateTime(2024, 3, 5, 22, 28, 19, 875, DateTimeKind.Local).AddTicks(3570));

            migrationBuilder.UpdateData(
                table: "user",
                keyColumn: "id",
                keyValue: 2,
                column: "create_at",
                value: new DateTime(2024, 3, 5, 22, 28, 19, 875, DateTimeKind.Local).AddTicks(3575));

            migrationBuilder.UpdateData(
                table: "user",
                keyColumn: "id",
                keyValue: 3,
                column: "create_at",
                value: new DateTime(2024, 3, 5, 22, 28, 19, 875, DateTimeKind.Local).AddTicks(3578));

            migrationBuilder.CreateIndex(
                name: "IX_department_plan_department_id",
                table: "department_plan",
                column: "department_id");

            migrationBuilder.CreateIndex(
                name: "IX_department_plan_type_id",
                table: "department_plan",
                column: "type_id");

            migrationBuilder.CreateIndex(
                name: "IX_department_plan_user_id",
                table: "department_plan",
                column: "user_id");

            migrationBuilder.CreateIndex(
                name: "IX_subject_plan_subject_id",
                table: "subject_plan",
                column: "subject_id");

            migrationBuilder.CreateIndex(
                name: "IX_subject_plan_type_id",
                table: "subject_plan",
                column: "type_id");

            migrationBuilder.CreateIndex(
                name: "IX_subject_plan_user_id",
                table: "subject_plan",
                column: "user_id");

            migrationBuilder.AddForeignKey(
                name: "FK__lesson_pl__lesso__5812160E",
                table: "lesson_plan",
                column: "lesson_id",
                principalTable: "lesson",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK__lesson_pl__lesso__5812160E",
                table: "lesson_plan");

            migrationBuilder.DropTable(
                name: "department_plan");

            migrationBuilder.DropTable(
                name: "subject_plan");

            migrationBuilder.AlterColumn<int>(
                name: "lesson_id",
                table: "lesson_plan",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<int>(
                name: "department_id",
                table: "lesson_plan",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "subject_id",
                table: "lesson_plan",
                type: "int",
                nullable: true);

            migrationBuilder.InsertData(
                table: "lesson_plan",
                columns: new[] { "id", "create_at", "delete_at", "department_id", "file_extension", "file_url", "is_approved", "is_done", "lesson_id", "lesson_plan_name", "saved_name", "subject_id", "type_id", "update_at", "user_id" },
                values: new object[] { 1, new DateTime(2024, 3, 5, 17, 10, 49, 447, DateTimeKind.Local).AddTicks(6465), null, 0, null, "https://www.youtube.com/watch?v=dQw4w9WgXcQ", false, false, 1, "Sample", "Sample", 1, 1, null, 3 });

            migrationBuilder.UpdateData(
                table: "school",
                keyColumn: "id",
                keyValue: 1,
                column: "create_at",
                value: new DateTime(2024, 3, 5, 17, 10, 49, 447, DateTimeKind.Local).AddTicks(6312));

            migrationBuilder.UpdateData(
                table: "user",
                keyColumn: "id",
                keyValue: 1,
                column: "create_at",
                value: new DateTime(2024, 3, 5, 17, 10, 49, 447, DateTimeKind.Local).AddTicks(6362));

            migrationBuilder.UpdateData(
                table: "user",
                keyColumn: "id",
                keyValue: 2,
                column: "create_at",
                value: new DateTime(2024, 3, 5, 17, 10, 49, 447, DateTimeKind.Local).AddTicks(6367));

            migrationBuilder.UpdateData(
                table: "user",
                keyColumn: "id",
                keyValue: 3,
                column: "create_at",
                value: new DateTime(2024, 3, 5, 17, 10, 49, 447, DateTimeKind.Local).AddTicks(6369));

            migrationBuilder.CreateIndex(
                name: "IX_lesson_plan_subject_id",
                table: "lesson_plan",
                column: "subject_id");

            migrationBuilder.AddForeignKey(
                name: "FK__lesson_pl__depart__35509",
                table: "lesson_plan",
                column: "subject_id",
                principalTable: "department",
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
        }
    }
}