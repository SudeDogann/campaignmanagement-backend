using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Agate.Data.Migrations
{
    /// <inheritdoc />
    public partial class CompleteAgateSchema : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Company",
                table: "Clients");

            migrationBuilder.DropColumn(
                name: "Email",
                table: "Clients");

            migrationBuilder.DropColumn(
                name: "Phone",
                table: "Clients");

            migrationBuilder.DropColumn(
                name: "Status",
                table: "Clients");

            migrationBuilder.DropColumn(
                name: "CampaignName",
                table: "Campaigns");

            migrationBuilder.DropColumn(
                name: "Description",
                table: "Campaigns");

            migrationBuilder.RenameColumn(
                name: "FullName",
                table: "Clients",
                newName: "Name");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "Clients",
                newName: "ClientId");

            migrationBuilder.RenameColumn(
                name: "TargetAudience",
                table: "Campaigns",
                newName: "Title");

            migrationBuilder.RenameColumn(
                name: "Status",
                table: "Campaigns",
                newName: "CurrentState");

            migrationBuilder.RenameColumn(
                name: "StartDate",
                table: "Campaigns",
                newName: "PlannedStartDate");

            migrationBuilder.RenameColumn(
                name: "EndDate",
                table: "Campaigns",
                newName: "PlannedFinishDate");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "Campaigns",
                newName: "CampaignId");

            migrationBuilder.AddColumn<string>(
                name: "Address",
                table: "Clients",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "ContactDetails",
                table: "Clients",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<decimal>(
                name: "ActualCost",
                table: "Campaigns",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<DateTime>(
                name: "ActualFinishDate",
                table: "Campaigns",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ClientId",
                table: "Campaigns",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<decimal>(
                name: "EstimatedCost",
                table: "Campaigns",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<int>(
                name: "ManagerStaffId",
                table: "Campaigns",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "Adverts",
                columns: table => new
                {
                    AdvertId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CampaignId = table.Column<int>(type: "int", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Type = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TargetCompletionDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EstimatedCost = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    CompletionDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    RunDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Adverts", x => x.AdvertId);
                    table.ForeignKey(
                        name: "FK_Adverts_Campaigns_CampaignId",
                        column: x => x.CampaignId,
                        principalTable: "Campaigns",
                        principalColumn: "CampaignId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "CampaignPayments",
                columns: table => new
                {
                    PaymentId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CampaignId = table.Column<int>(type: "int", nullable: false),
                    Amount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    PaymentDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CampaignPayments", x => x.PaymentId);
                    table.ForeignKey(
                        name: "FK_CampaignPayments_Campaigns_CampaignId",
                        column: x => x.CampaignId,
                        principalTable: "Campaigns",
                        principalColumn: "CampaignId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "StaffGrades",
                columns: table => new
                {
                    GradeId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StaffGrades", x => x.GradeId);
                });

            migrationBuilder.CreateTable(
                name: "GradeRates",
                columns: table => new
                {
                    GradeRateId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    GradeId = table.Column<int>(type: "int", nullable: false),
                    Rate = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    StartDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    FinishDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GradeRates", x => x.GradeRateId);
                    table.ForeignKey(
                        name: "FK_GradeRates_StaffGrades_GradeId",
                        column: x => x.GradeId,
                        principalTable: "StaffGrades",
                        principalColumn: "GradeId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "StaffMembers",
                columns: table => new
                {
                    StaffId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    StaffNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    StartDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    GradeId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StaffMembers", x => x.StaffId);
                    table.ForeignKey(
                        name: "FK_StaffMembers_StaffGrades_GradeId",
                        column: x => x.GradeId,
                        principalTable: "StaffGrades",
                        principalColumn: "GradeId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ClientContacts",
                columns: table => new
                {
                    ClientContactId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ClientId = table.Column<int>(type: "int", nullable: false),
                    StaffId = table.Column<int>(type: "int", nullable: false),
                    StaffMemberStaffId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ClientContacts", x => x.ClientContactId);
                    table.ForeignKey(
                        name: "FK_ClientContacts_Clients_ClientId",
                        column: x => x.ClientId,
                        principalTable: "Clients",
                        principalColumn: "ClientId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ClientContacts_StaffMembers_StaffMemberStaffId",
                        column: x => x.StaffMemberStaffId,
                        principalTable: "StaffMembers",
                        principalColumn: "StaffId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ConceptNotes",
                columns: table => new
                {
                    NoteId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CampaignId = table.Column<int>(type: "int", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TextContent = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatorStaffId = table.Column<int>(type: "int", nullable: false),
                    CreationDateTime = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ConceptNotes", x => x.NoteId);
                    table.ForeignKey(
                        name: "FK_ConceptNotes_Campaigns_CampaignId",
                        column: x => x.CampaignId,
                        principalTable: "Campaigns",
                        principalColumn: "CampaignId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ConceptNotes_StaffMembers_CreatorStaffId",
                        column: x => x.CreatorStaffId,
                        principalTable: "StaffMembers",
                        principalColumn: "StaffId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "StaffAssignments",
                columns: table => new
                {
                    StaffAssignmentId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    StaffId = table.Column<int>(type: "int", nullable: false),
                    CampaignId = table.Column<int>(type: "int", nullable: false),
                    StaffMemberStaffId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StaffAssignments", x => x.StaffAssignmentId);
                    table.ForeignKey(
                        name: "FK_StaffAssignments_Campaigns_CampaignId",
                        column: x => x.CampaignId,
                        principalTable: "Campaigns",
                        principalColumn: "CampaignId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_StaffAssignments_StaffMembers_StaffMemberStaffId",
                        column: x => x.StaffMemberStaffId,
                        principalTable: "StaffMembers",
                        principalColumn: "StaffId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Campaigns_ClientId",
                table: "Campaigns",
                column: "ClientId");

            migrationBuilder.CreateIndex(
                name: "IX_Campaigns_ManagerStaffId",
                table: "Campaigns",
                column: "ManagerStaffId");

            migrationBuilder.CreateIndex(
                name: "IX_Adverts_CampaignId",
                table: "Adverts",
                column: "CampaignId");

            migrationBuilder.CreateIndex(
                name: "IX_CampaignPayments_CampaignId",
                table: "CampaignPayments",
                column: "CampaignId");

            migrationBuilder.CreateIndex(
                name: "IX_ClientContacts_ClientId",
                table: "ClientContacts",
                column: "ClientId");

            migrationBuilder.CreateIndex(
                name: "IX_ClientContacts_StaffMemberStaffId",
                table: "ClientContacts",
                column: "StaffMemberStaffId");

            migrationBuilder.CreateIndex(
                name: "IX_ConceptNotes_CampaignId",
                table: "ConceptNotes",
                column: "CampaignId");

            migrationBuilder.CreateIndex(
                name: "IX_ConceptNotes_CreatorStaffId",
                table: "ConceptNotes",
                column: "CreatorStaffId");

            migrationBuilder.CreateIndex(
                name: "IX_GradeRates_GradeId",
                table: "GradeRates",
                column: "GradeId");

            migrationBuilder.CreateIndex(
                name: "IX_StaffAssignments_CampaignId",
                table: "StaffAssignments",
                column: "CampaignId");

            migrationBuilder.CreateIndex(
                name: "IX_StaffAssignments_StaffMemberStaffId",
                table: "StaffAssignments",
                column: "StaffMemberStaffId");

            migrationBuilder.CreateIndex(
                name: "IX_StaffMembers_GradeId",
                table: "StaffMembers",
                column: "GradeId");

            migrationBuilder.AddForeignKey(
                name: "FK_Campaigns_Clients_ClientId",
                table: "Campaigns",
                column: "ClientId",
                principalTable: "Clients",
                principalColumn: "ClientId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Campaigns_StaffMembers_ManagerStaffId",
                table: "Campaigns",
                column: "ManagerStaffId",
                principalTable: "StaffMembers",
                principalColumn: "StaffId",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Campaigns_Clients_ClientId",
                table: "Campaigns");

            migrationBuilder.DropForeignKey(
                name: "FK_Campaigns_StaffMembers_ManagerStaffId",
                table: "Campaigns");

            migrationBuilder.DropTable(
                name: "Adverts");

            migrationBuilder.DropTable(
                name: "CampaignPayments");

            migrationBuilder.DropTable(
                name: "ClientContacts");

            migrationBuilder.DropTable(
                name: "ConceptNotes");

            migrationBuilder.DropTable(
                name: "GradeRates");

            migrationBuilder.DropTable(
                name: "StaffAssignments");

            migrationBuilder.DropTable(
                name: "StaffMembers");

            migrationBuilder.DropTable(
                name: "StaffGrades");

            migrationBuilder.DropIndex(
                name: "IX_Campaigns_ClientId",
                table: "Campaigns");

            migrationBuilder.DropIndex(
                name: "IX_Campaigns_ManagerStaffId",
                table: "Campaigns");

            migrationBuilder.DropColumn(
                name: "Address",
                table: "Clients");

            migrationBuilder.DropColumn(
                name: "ContactDetails",
                table: "Clients");

            migrationBuilder.DropColumn(
                name: "ActualCost",
                table: "Campaigns");

            migrationBuilder.DropColumn(
                name: "ActualFinishDate",
                table: "Campaigns");

            migrationBuilder.DropColumn(
                name: "ClientId",
                table: "Campaigns");

            migrationBuilder.DropColumn(
                name: "EstimatedCost",
                table: "Campaigns");

            migrationBuilder.DropColumn(
                name: "ManagerStaffId",
                table: "Campaigns");

            migrationBuilder.RenameColumn(
                name: "Name",
                table: "Clients",
                newName: "FullName");

            migrationBuilder.RenameColumn(
                name: "ClientId",
                table: "Clients",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "Title",
                table: "Campaigns",
                newName: "TargetAudience");

            migrationBuilder.RenameColumn(
                name: "PlannedStartDate",
                table: "Campaigns",
                newName: "StartDate");

            migrationBuilder.RenameColumn(
                name: "PlannedFinishDate",
                table: "Campaigns",
                newName: "EndDate");

            migrationBuilder.RenameColumn(
                name: "CurrentState",
                table: "Campaigns",
                newName: "Status");

            migrationBuilder.RenameColumn(
                name: "CampaignId",
                table: "Campaigns",
                newName: "Id");

            migrationBuilder.AddColumn<string>(
                name: "Company",
                table: "Clients",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Email",
                table: "Clients",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Phone",
                table: "Clients",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Status",
                table: "Clients",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CampaignName",
                table: "Campaigns",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Description",
                table: "Campaigns",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }
    }
}
