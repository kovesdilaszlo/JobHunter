using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace JobHunter.Infrastructure.Persistence.Migrations;

public partial class AddProfessionalProfile : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "ProfessionalProfiles",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false),
                Version = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                FullName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                Email = table.Column<string>(type: "nvarchar(320)", maxLength: 320, nullable: true),
                Phone = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: true),
                Location = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                Headline = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                Summary = table.Column<string>(type: "nvarchar(max)", maxLength: 5000, nullable: true),
                PortfolioUrl = table.Column<string>(type: "nvarchar(2048)", maxLength: 2048, nullable: true),
                LinkedInUrl = table.Column<string>(type: "nvarchar(2048)", maxLength: 2048, nullable: true),
                UpdatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ProfessionalProfiles", x => x.Id);
                table.CheckConstraint("CK_ProfessionalProfiles_Singleton", "[Id] = 1");
            });

        migrationBuilder.CreateTable(
            name: "ProfileEntries",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                ProfessionalProfileId = table.Column<int>(type: "int", nullable: false),
                Kind = table.Column<int>(type: "int", nullable: false),
                Title = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                Category = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                Organization = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                Level = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: true),
                Description = table.Column<string>(type: "nvarchar(max)", maxLength: 5000, nullable: true),
                Evidence = table.Column<string>(type: "nvarchar(3000)", maxLength: 3000, nullable: true),
                Url = table.Column<string>(type: "nvarchar(2048)", maxLength: 2048, nullable: true),
                StartDate = table.Column<DateOnly>(type: "date", nullable: true),
                EndDate = table.Column<DateOnly>(type: "date", nullable: true),
                EvidenceEntryId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                IsVerified = table.Column<bool>(type: "bit", nullable: false),
                SortOrder = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ProfileEntries", x => x.Id);
                table.ForeignKey("FK_ProfileEntries_ProfessionalProfiles_ProfessionalProfileId",
                    x => x.ProfessionalProfileId, "ProfessionalProfiles", "Id",
                    onDelete: ReferentialAction.Cascade);
            });
        migrationBuilder.CreateIndex(
            name: "IX_ProfileEntries_ProfessionalProfileId_Kind",
            table: "ProfileEntries", columns: new[] { "ProfessionalProfileId", "Kind" });
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(name: "ProfileEntries");
        migrationBuilder.DropTable(name: "ProfessionalProfiles");
    }
}
