using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Champion_Roleplaying_Project.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Characters",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    STR = table.Column<int>(type: "int", nullable: false),
                    DEX = table.Column<int>(type: "int", nullable: false),
                    CON = table.Column<int>(type: "int", nullable: false),
                    INT = table.Column<int>(type: "int", nullable: false),
                    EGO = table.Column<int>(type: "int", nullable: false),
                    PRE = table.Column<int>(type: "int", nullable: false),
                    OCV = table.Column<int>(type: "int", nullable: false),
                    DCV = table.Column<int>(type: "int", nullable: false),
                    OMCV = table.Column<int>(type: "int", nullable: false),
                    DMCV = table.Column<int>(type: "int", nullable: false),
                    SPD = table.Column<int>(type: "int", nullable: false),
                    PD = table.Column<int>(type: "int", nullable: false),
                    ED = table.Column<int>(type: "int", nullable: false),
                    REC = table.Column<int>(type: "int", nullable: false),
                    END = table.Column<int>(type: "int", nullable: false),
                    STUN = table.Column<int>(type: "int", nullable: false),
                    BODY = table.Column<int>(type: "int", nullable: false),
                    Power = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Perks = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Skill = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Talents = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Complication = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Characters", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Characters");
        }
    }
}
