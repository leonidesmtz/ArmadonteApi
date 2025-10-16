using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PSKanban.data.Migrations
{
    /// <inheritdoc />
    public partial class Initial_2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "ActivityDescription",
                table: "Activitie",
                type: "varchar(200)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "varchar(200)",
                oldNullable: true);

            migrationBuilder.CreateTable(
                name: "GameSessionDetails",
                columns: table => new
                {
                    GameSessionId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ScoreSession = table.Column<int>(type: "int", nullable: false),
                    CollectionsCompleted = table.Column<int>(type: "int", nullable: false),
                    GamerTag = table.Column<string>(type: "varchar(30)", nullable: false),
                    GameStarted = table.Column<DateTime>(type: "datetime", nullable: true),
                    GameFinished = table.Column<DateTime>(type: "datetime", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GameSessionDetails", x => x.GameSessionId);
                });

            migrationBuilder.CreateTable(
                name: "ImageCollection",
                columns: table => new
                {
                    CollectionId = table.Column<string>(type: "varchar(20)", nullable: false),
                    ImageUrl = table.Column<string>(type: "varchar(200)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ImageCollection", x => x.CollectionId);
                });

            migrationBuilder.CreateTable(
                name: "ImageCollectionItem",
                columns: table => new
                {
                    CollectionItemId = table.Column<string>(type: "varchar(20)", nullable: false),
                    CollectionId = table.Column<string>(type: "varchar(20)", nullable: false),
                    ImageItemUrl = table.Column<string>(type: "varchar(200)", nullable: true)
                },
                constraints: table =>
                {
                    table.ForeignKey(
                        name: "FK_ImageCollectionItem_ImageCollection_CollectionId",
                        column: x => x.CollectionId,
                        principalTable: "ImageCollection",
                        principalColumn: "CollectionId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Activitie_ResponsibleId",
                table: "Activitie",
                column: "ResponsibleId");

            migrationBuilder.CreateIndex(
                name: "IX_Activitie_StatusId",
                table: "Activitie",
                column: "StatusId");

            migrationBuilder.CreateIndex(
                name: "IX_ImageCollectionItem_CollectionId",
                table: "ImageCollectionItem",
                column: "CollectionId");

            migrationBuilder.AddForeignKey(
                name: "FK_Activitie_Responsible_ResponsibleId",
                table: "Activitie",
                column: "ResponsibleId",
                principalTable: "Responsible",
                principalColumn: "ResponsibleId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Activitie_StatusCatalog_StatusId",
                table: "Activitie",
                column: "StatusId",
                principalTable: "StatusCatalog",
                principalColumn: "StatusId",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Activitie_Responsible_ResponsibleId",
                table: "Activitie");

            migrationBuilder.DropForeignKey(
                name: "FK_Activitie_StatusCatalog_StatusId",
                table: "Activitie");

            migrationBuilder.DropTable(
                name: "GameSessionDetails");

            migrationBuilder.DropTable(
                name: "ImageCollectionItem");

            migrationBuilder.DropTable(
                name: "ImageCollection");

            migrationBuilder.DropIndex(
                name: "IX_Activitie_ResponsibleId",
                table: "Activitie");

            migrationBuilder.DropIndex(
                name: "IX_Activitie_StatusId",
                table: "Activitie");

            migrationBuilder.AlterColumn<string>(
                name: "ActivityDescription",
                table: "Activitie",
                type: "varchar(200)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "varchar(200)");
        }
    }
}
