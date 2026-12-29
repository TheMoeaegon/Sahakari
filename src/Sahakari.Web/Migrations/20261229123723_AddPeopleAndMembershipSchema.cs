using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Sahakari.Web.Migrations;

/// <inheritdoc />
public partial class _20261229123723_AddPeopleAndMembershipSchema : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropIndex(
            name: "IX_members_MemberNo",
            table: "members");

        migrationBuilder.DropColumn(
            name: "Address",
            table: "members");

        migrationBuilder.DropColumn(
            name: "CreatedAtUtc",
            table: "members");

        migrationBuilder.DropColumn(
            name: "CreatedBy",
            table: "members");

        migrationBuilder.DropColumn(
            name: "FullName",
            table: "members");

        migrationBuilder.DropColumn(
            name: "IsActive",
            table: "members");

        migrationBuilder.DropColumn(
            name: "MemberNo",
            table: "members");

        migrationBuilder.DropColumn(
            name: "Phone",
            table: "members");

        migrationBuilder.DropColumn(
            name: "UpdatedAtUtc",
            table: "members");

        migrationBuilder.DropColumn(
            name: "UpdatedBy",
            table: "members");

        migrationBuilder.RenameColumn(
            name: "user_id",
            table: "users",
            newName: "id");

        migrationBuilder.RenameColumn(
            name: "Id",
            table: "members",
            newName: "id");

        migrationBuilder.RenameColumn(
            name: "MembershipDate",
            table: "members",
            newName: "joined_at");

        migrationBuilder.AddColumn<DateTimeOffset>(
            name: "created_at",
            table: "members",
            type: "timestamp with time zone",
            nullable: false,
            defaultValueSql: "now()");

        migrationBuilder.AddColumn<int>(
            name: "created_by",
            table: "members",
            type: "integer",
            nullable: false);

        migrationBuilder.AddColumn<string>(
            name: "membership_no",
            table: "members",
            type: "character varying(50)",
            maxLength: 50,
            nullable: false);

        migrationBuilder.AddColumn<int>(
            name: "person_id",
            table: "members",
            type: "integer",
            nullable: false);

        migrationBuilder.AddColumn<string>(
            name: "status",
            table: "members",
            type: "character varying(30)",
            maxLength: 30,
            nullable: false);

        migrationBuilder.AddColumn<DateTimeOffset>(
            name: "updated_at",
            table: "members",
            type: "timestamp with time zone",
            nullable: false,
            defaultValueSql: "now()");

        migrationBuilder.AddColumn<int>(
            name: "updated_by",
            table: "members",
            type: "integer",
            nullable: false);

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

        migrationBuilder.AddForeignKey(
            name: "FK_members_people_person_id",
            table: "members",
            column: "person_id",
            principalTable: "people",
            principalColumn: "id",
            onDelete: ReferentialAction.Restrict);

        migrationBuilder.AddForeignKey(
            name: "FK_members_users_created_by",
            table: "members",
            column: "created_by",
            principalTable: "users",
            principalColumn: "id",
            onDelete: ReferentialAction.Restrict);

        migrationBuilder.AddForeignKey(
            name: "FK_members_users_updated_by",
            table: "members",
            column: "updated_by",
            principalTable: "users",
            principalColumn: "id",
            onDelete: ReferentialAction.Restrict);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_members_people_person_id",
            table: "members");

        migrationBuilder.DropForeignKey(
            name: "FK_members_users_created_by",
            table: "members");

        migrationBuilder.DropForeignKey(
            name: "FK_members_users_updated_by",
            table: "members");

        migrationBuilder.DropTable(
            name: "member_guardians");

        migrationBuilder.DropTable(
            name: "person_documents");

        migrationBuilder.DropTable(
            name: "people");

        migrationBuilder.DropIndex(
            name: "IX_members_created_by",
            table: "members");

        migrationBuilder.DropIndex(
            name: "IX_members_membership_no",
            table: "members");

        migrationBuilder.DropIndex(
            name: "IX_members_person_id",
            table: "members");

        migrationBuilder.DropIndex(
            name: "IX_members_updated_by",
            table: "members");

        migrationBuilder.DropColumn(
            name: "created_at",
            table: "members");

        migrationBuilder.DropColumn(
            name: "created_by",
            table: "members");

        migrationBuilder.DropColumn(
            name: "membership_no",
            table: "members");

        migrationBuilder.DropColumn(
            name: "person_id",
            table: "members");

        migrationBuilder.DropColumn(
            name: "status",
            table: "members");

        migrationBuilder.DropColumn(
            name: "updated_at",
            table: "members");

        migrationBuilder.DropColumn(
            name: "updated_by",
            table: "members");

        migrationBuilder.RenameColumn(
            name: "id",
            table: "users",
            newName: "user_id");

        migrationBuilder.RenameColumn(
            name: "id",
            table: "members",
            newName: "Id");

        migrationBuilder.RenameColumn(
            name: "joined_at",
            table: "members",
            newName: "MembershipDate");

        migrationBuilder.AddColumn<string>(
            name: "MemberNo",
            table: "members",
            type: "character varying(30)",
            maxLength: 30,
            nullable: false,
            defaultValue: "");

        migrationBuilder.AddColumn<string>(
            name: "Address",
            table: "members",
            type: "character varying(500)",
            maxLength: 500,
            nullable: true);

        migrationBuilder.AddColumn<DateTime>(
            name: "CreatedAtUtc",
            table: "members",
            type: "timestamp with time zone",
            nullable: false,
            defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

        migrationBuilder.AddColumn<string>(
            name: "CreatedBy",
            table: "members",
            type: "character varying(100)",
            maxLength: 100,
            nullable: false,
            defaultValue: "");

        migrationBuilder.AddColumn<string>(
            name: "FullName",
            table: "members",
            type: "character varying(200)",
            maxLength: 200,
            nullable: false,
            defaultValue: "");

        migrationBuilder.AddColumn<bool>(
            name: "IsActive",
            table: "members",
            type: "boolean",
            nullable: false,
            defaultValue: false);

        migrationBuilder.AddColumn<string>(
            name: "Phone",
            table: "members",
            type: "character varying(30)",
            maxLength: 30,
            nullable: true);

        migrationBuilder.AddColumn<DateTime>(
            name: "UpdatedAtUtc",
            table: "members",
            type: "timestamp with time zone",
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "UpdatedBy",
            table: "members",
            type: "character varying(100)",
            maxLength: 100,
            nullable: true);

        migrationBuilder.CreateIndex(
            name: "IX_members_MemberNo",
            table: "members",
            column: "MemberNo",
            unique: true);
    }
}
