using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Sahakari.Web.Migrations;

/// <inheritdoc />
public partial class _20261229130019_InitialCreate : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "users",
            columns: table => new
            {
                id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                username = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                password_hash = table.Column<string>(type: "text", nullable: false),
                full_name = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                is_active = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()"),
                updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()")
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_users", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "people",
            columns: table => new
            {
                id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                first_name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                middle_name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                last_name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                date_of_birth = table.Column<DateOnly>(type: "date", nullable: false),
                gender = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                phone = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                email = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                address = table.Column<string>(type: "text", nullable: false),
                created_by = table.Column<int>(type: "integer", nullable: false),
                created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()"),
                updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()"),
                updated_by = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_people", x => x.id);
                table.ForeignKey(
                    name: "FK_people_users_created_by",
                    column: x => x.created_by,
                    principalTable: "users",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_people_users_updated_by",
                    column: x => x.updated_by,
                    principalTable: "users",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "members",
            columns: table => new
            {
                id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                person_id = table.Column<int>(type: "integer", nullable: false),
                membership_no = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                joined_at = table.Column<DateOnly>(type: "date", nullable: false),
                status = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()"),
                created_by = table.Column<int>(type: "integer", nullable: false),
                updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()"),
                updated_by = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_members", x => x.id);
                table.ForeignKey(
                    name: "FK_members_people_person_id",
                    column: x => x.person_id,
                    principalTable: "people",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_members_users_created_by",
                    column: x => x.created_by,
                    principalTable: "users",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_members_users_updated_by",
                    column: x => x.updated_by,
                    principalTable: "users",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "person_documents",
            columns: table => new
            {
                id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                person_id = table.Column<int>(type: "integer", nullable: false),
                document_type = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                document_number = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                normalized_document_number = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                issued_date = table.Column<DateOnly>(type: "date", nullable: true),
                expiry_date = table.Column<DateOnly>(type: "date", nullable: true),
                created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()"),
                created_by = table.Column<int>(type: "integer", nullable: false),
                updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()"),
                updated_by = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_person_documents", x => x.id);
                table.ForeignKey(
                    name: "FK_person_documents_people_person_id",
                    column: x => x.person_id,
                    principalTable: "people",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_person_documents_users_created_by",
                    column: x => x.created_by,
                    principalTable: "users",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_person_documents_users_updated_by",
                    column: x => x.updated_by,
                    principalTable: "users",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "member_guardians",
            columns: table => new
            {
                id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                member_id = table.Column<int>(type: "integer", nullable: false),
                guardian_person_id = table.Column<int>(type: "integer", nullable: false),
                relationship = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                valid_from = table.Column<DateOnly>(type: "date", nullable: false),
                valid_until = table.Column<DateOnly>(type: "date", nullable: true),
                consent_date = table.Column<DateOnly>(type: "date", nullable: true),
                notes = table.Column<string>(type: "text", nullable: true),
                created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()"),
                created_by = table.Column<int>(type: "integer", nullable: false),
                updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()"),
                updated_by = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_member_guardians", x => x.id);
                table.ForeignKey(
                    name: "FK_member_guardians_members_member_id",
                    column: x => x.member_id,
                    principalTable: "members",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_member_guardians_people_guardian_person_id",
                    column: x => x.guardian_person_id,
                    principalTable: "people",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_member_guardians_users_created_by",
                    column: x => x.created_by,
                    principalTable: "users",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_member_guardians_users_updated_by",
                    column: x => x.updated_by,
                    principalTable: "users",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateIndex(
            name: "IX_member_guardians_created_by",
            table: "member_guardians",
            column: "created_by");

        migrationBuilder.CreateIndex(
            name: "IX_member_guardians_guardian_person_id",
            table: "member_guardians",
            column: "guardian_person_id");

        migrationBuilder.CreateIndex(
            name: "IX_member_guardians_member_id",
            table: "member_guardians",
            column: "member_id",
            unique: true,
            filter: "\"valid_until\" IS NULL");

        migrationBuilder.CreateIndex(
            name: "IX_member_guardians_updated_by",
            table: "member_guardians",
            column: "updated_by");

        migrationBuilder.CreateIndex(
            name: "IX_members_created_by",
            table: "members",
            column: "created_by");

        migrationBuilder.CreateIndex(
            name: "IX_members_membership_no",
            table: "members",
            column: "membership_no",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_members_person_id",
            table: "members",
            column: "person_id",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_members_updated_by",
            table: "members",
            column: "updated_by");

        migrationBuilder.CreateIndex(
            name: "IX_people_created_by",
            table: "people",
            column: "created_by");

        migrationBuilder.CreateIndex(
            name: "IX_people_updated_by",
            table: "people",
            column: "updated_by");

        migrationBuilder.CreateIndex(
            name: "IX_person_documents_created_by",
            table: "person_documents",
            column: "created_by");

        migrationBuilder.CreateIndex(
            name: "IX_person_documents_document_type_normalized_document_number",
            table: "person_documents",
            columns: new[] { "document_type", "normalized_document_number" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_person_documents_person_id",
            table: "person_documents",
            column: "person_id");

        migrationBuilder.CreateIndex(
            name: "IX_person_documents_updated_by",
            table: "person_documents",
            column: "updated_by");

        migrationBuilder.CreateIndex(
            name: "IX_users_username",
            table: "users",
            column: "username",
            unique: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "member_guardians");

        migrationBuilder.DropTable(
            name: "person_documents");

        migrationBuilder.DropTable(
            name: "members");

        migrationBuilder.DropTable(
            name: "people");

        migrationBuilder.DropTable(
            name: "users");
    }
}
