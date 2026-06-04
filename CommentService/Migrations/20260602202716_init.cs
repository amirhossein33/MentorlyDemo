using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CommentService.Migrations;

/// <inheritdoc />
public partial class Init : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.EnsureSchema(
            name: "cm");

        migrationBuilder.CreateTable(
            name: "comment_summaries",
            columns: table => new
            {
                id = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                text = table.Column<string>(type: "text", nullable: false),
                user_id = table.Column<Guid>(type: "uuid", nullable: false),
                average_score = table.Column<double>(type: "double precision", nullable: false),
                modified_date = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_comment_summaries", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "comments",
            schema: "cm",
            columns: table => new
            {
                id = table.Column<string>(type: "character varying(26)", maxLength: 26, nullable: false),
                user_id = table.Column<Guid>(type: "uuid", nullable: false),
                commenter_id = table.Column<Guid>(type: "uuid", nullable: false),
                score = table.Column<double>(type: "double precision", nullable: false),
                text = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: false),
                comment_date = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_comments", x => x.id);
            });

        migrationBuilder.CreateIndex(
            name: "ix_comment_summaries_user_id",
            table: "comment_summaries",
            column: "user_id");

        migrationBuilder.CreateIndex(
            name: "ix_comments_commenter_id",
            schema: "cm",
            table: "comments",
            column: "commenter_id");

        migrationBuilder.CreateIndex(
            name: "ix_comments_user_id",
            schema: "cm",
            table: "comments",
            column: "user_id");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "comment_summaries");

        migrationBuilder.DropTable(
            name: "comments",
            schema: "cm");
    }
}
