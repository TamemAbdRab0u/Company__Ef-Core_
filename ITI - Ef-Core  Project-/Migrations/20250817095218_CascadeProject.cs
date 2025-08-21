using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ITI___Ef_Core__Project_.Migrations
{
    /// <inheritdoc />
    public partial class CascadeProject : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Emp_Projects_Employees_EmployeeId",
                table: "Emp_Projects");

            migrationBuilder.DropForeignKey(
                name: "FK_Emp_Projects_Projects_ProjectId",
                table: "Emp_Projects");

            migrationBuilder.AddForeignKey(
                name: "FK_Emp_Projects_Employees_EmployeeId",
                table: "Emp_Projects",
                column: "EmployeeId",
                principalTable: "Employees",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Emp_Projects_Projects_ProjectId",
                table: "Emp_Projects",
                column: "ProjectId",
                principalTable: "Projects",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Emp_Projects_Employees_EmployeeId",
                table: "Emp_Projects");

            migrationBuilder.DropForeignKey(
                name: "FK_Emp_Projects_Projects_ProjectId",
                table: "Emp_Projects");

            migrationBuilder.AddForeignKey(
                name: "FK_Emp_Projects_Employees_EmployeeId",
                table: "Emp_Projects",
                column: "EmployeeId",
                principalTable: "Employees",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_Emp_Projects_Projects_ProjectId",
                table: "Emp_Projects",
                column: "ProjectId",
                principalTable: "Projects",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }
    }
}
