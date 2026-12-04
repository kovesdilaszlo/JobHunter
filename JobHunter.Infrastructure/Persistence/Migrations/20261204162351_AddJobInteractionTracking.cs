
using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace JobHunter.Infrastructure.Persistence.Migrations;

public partial class AddJobInteractionTracking : Migration
{
    protected override void Up(
        MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<bool>(
            name: "IsViewed",
            table: "JobPostings",
            type: "bit",
            nullable: false,
            defaultValue: false);

        migrationBuilder.AddColumn<DateTimeOffset>(
            name: "FirstViewedAt",
            table: "JobPostings",
            type: "datetimeoffset",
            nullable: true);

        migrationBuilder.AddColumn<DateTimeOffset>(
            name: "LastViewedAt",
            table: "JobPostings",
            type: "datetimeoffset",
            nullable: true);

        migrationBuilder.AddColumn<bool>(
            name: "IsSaved",
            table: "JobPostings",
            type: "bit",
            nullable: false,
            defaultValue: false);

        migrationBuilder.AddColumn<bool>(
            name: "IsIgnored",
            table: "JobPostings",
            type: "bit",
            nullable: false,
            defaultValue: false);

        // Preserve legacy Saved postings.

        migrationBuilder.Sql(
            """
            UPDATE [dbo].[JobPostings]
            SET [IsSaved] = 1
            WHERE [Status] = 1;
            """);
    }

    protected override void Down(
        MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "IsViewed",
            table: "JobPostings");

        migrationBuilder.DropColumn(
            name: "FirstViewedAt",
            table: "JobPostings");

        migrationBuilder.DropColumn(
            name: "LastViewedAt",
            table: "JobPostings");

        migrationBuilder.DropColumn(
            name: "IsSaved",
            table: "JobPostings");

        migrationBuilder.DropColumn(
            name: "IsIgnored",
            table: "JobPostings");
    }
}
