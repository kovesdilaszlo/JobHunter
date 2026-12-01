using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace JobHunter.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddApiQuotaUsage : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "UrlFingerprint",
                table: "JobPostingSources",
                type: "varchar(64)",
                unicode: false,
                maxLength: 64,
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateTable(
                name: "ApiQuotaUsages",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SourceType = table.Column<int>(type: "int", nullable: false),
                    UsageDate = table.Column<DateOnly>(type: "date", nullable: false),
                    RequestCount = table.Column<int>(type: "int", nullable: false),
                    LastRequestAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ApiQuotaUsages", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_JobPostingSources_SourceType_UrlFingerprint",
                table: "JobPostingSources",
                columns: new[] { "SourceType", "UrlFingerprint" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_JobPostingSources_UrlFingerprint",
                table: "JobPostingSources",
                column: "UrlFingerprint");

            migrationBuilder.CreateIndex(
                name: "IX_ApiQuotaUsages_SourceType_UsageDate",
                table: "ApiQuotaUsages",
                columns: new[] { "SourceType", "UsageDate" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ApiQuotaUsages_UsageDate",
                table: "ApiQuotaUsages",
                column: "UsageDate");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ApiQuotaUsages");

            migrationBuilder.DropIndex(
                name: "IX_JobPostingSources_SourceType_UrlFingerprint",
                table: "JobPostingSources");

            migrationBuilder.DropIndex(
                name: "IX_JobPostingSources_UrlFingerprint",
                table: "JobPostingSources");

            migrationBuilder.DropColumn(
                name: "UrlFingerprint",
                table: "JobPostingSources");
        }
    }
}
