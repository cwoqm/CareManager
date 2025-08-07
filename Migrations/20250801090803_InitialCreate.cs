using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CareReportManager.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Patients",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FirstName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    LastName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    DateOfBirth = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Gender = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    Address = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    PhoneNumber = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    EmergencyContact = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    EmergencyContactPhone = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    MedicalNotes = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    RegistrationDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Patients", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "CareReports",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PatientId = table.Column<int>(type: "int", nullable: false),
                    ReportDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CaregiverName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    MorningCare = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    AfternoonCare = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    EveningCare = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    MedicationsGiven = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    MealsProvided = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    PhysicalCondition = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    MentalState = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    SpecialNotes = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    Incidents = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    VitalSigns = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CareReports", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CareReports_Patients_PatientId",
                        column: x => x.PatientId,
                        principalTable: "Patients",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_CareReports_PatientId",
                table: "CareReports",
                column: "PatientId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CareReports");

            migrationBuilder.DropTable(
                name: "Patients");
        }
    }
}
