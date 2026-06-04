// =============================================================
// EF Core Migration: InitialCreate
// Generated for CustomerSupport.API / AppDbContext
// Equivalent to: dotnet ef migrations add InitialCreate
// =============================================================
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CustomerSupport.API.Migrations
{
    public partial class InitialCreate : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Customers",
                columns: table => new
                {
                    CustomerId   = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name         = table.Column<string>(maxLength: 100,  nullable: false),
                    Email        = table.Column<string>(maxLength: 150,  nullable: false),
                    PasswordHash = table.Column<string>(nullable: false),
                    Role         = table.Column<string>(maxLength: 20,   nullable: false, defaultValue: "Customer")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Customers", x => x.CustomerId);
                });

            migrationBuilder.CreateTable(
                name: "Tickets",
                columns: table => new
                {
                    TicketId    = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title       = table.Column<string>(maxLength: 150,  nullable: false),
                    Description = table.Column<string>(maxLength: 2000, nullable: false),
                    Status      = table.Column<int>(nullable: false, defaultValue: 0),
                    CreatedDate = table.Column<System.DateTime>(nullable: false,
                                    defaultValueSql: "SYSUTCDATETIME()"),
                    UpdatedDate = table.Column<System.DateTime>(nullable: true),
                    CustomerId  = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Tickets", x => x.TicketId);
                    table.ForeignKey(
                        name: "FK_Tickets_Customers_CustomerId",
                        column: x => x.CustomerId,
                        principalTable: "Customers",
                        principalColumn: "CustomerId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Customers_Email",
                table: "Customers",
                column: "Email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Tickets_CustomerId",
                table: "Tickets",
                column: "CustomerId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(name: "Tickets");
            migrationBuilder.DropTable(name: "Customers");
        }
    }
}
