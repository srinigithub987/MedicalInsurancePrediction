using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PolicyApi.Migrations
{
    /// <inheritdoc />
    public partial class InitialPolicyDBsetup : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "PolicyMasters",
                columns: table => new
                {
                    PolicyId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PolicyCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PolicyName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PolicySummary = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CoverageType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SumAssured = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    AnnualPremium = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    PolicyType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Riders = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PreExistingConditions = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BlobUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Verified = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PolicyMasters", x => x.PolicyId);
                });

            migrationBuilder.CreateTable(
                name: "Questionaires",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    QuestionSchemaJson = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Questionaires", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "QuestionnaireMasters",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DisplayOrder = table.Column<int>(type: "int", nullable: false),
                    Question = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Type = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Options = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Tag = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_QuestionnaireMasters", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PolicySuggestions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    QuesId = table.Column<int>(type: "int", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Age = table.Column<int>(type: "int", nullable: false),
                    Smoker = table.Column<bool>(type: "bit", nullable: false),
                    Dependents = table.Column<int>(type: "int", nullable: false),
                    PreExistingConditions = table.Column<bool>(type: "bit", nullable: false),
                    PreConditions = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CovPoints = table.Column<int>(type: "int", nullable: false),
                    CoverageType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    InsuranceTypeSuggested = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EstimatedPremium = table.Column<double>(type: "float", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PolicySuggestions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PolicySuggestions_Questionaires_QuesId",
                        column: x => x.QuesId,
                        principalTable: "Questionaires",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_PolicySuggestions_QuesId",
                table: "PolicySuggestions",
                column: "QuesId",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PolicyMasters");

            migrationBuilder.DropTable(
                name: "PolicySuggestions");

            migrationBuilder.DropTable(
                name: "QuestionnaireMasters");

            migrationBuilder.DropTable(
                name: "Questionaires");
        }
    }
}
