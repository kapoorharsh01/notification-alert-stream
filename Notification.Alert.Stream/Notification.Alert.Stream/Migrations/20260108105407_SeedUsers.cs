using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Notification.Alert.Stream.Migrations
{
    /// <inheritdoc />
    public partial class SeedUsers : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AllUsers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Email = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Password = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AllUsers", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "AllUsers",
                columns: new[] { "Id", "Email", "Password" },
                values: new object[,]
                {
                    { 1, "harsh@gmail.com", "harsh@123" },
                    { 2, "admin@test.com", "admin@123" },
                    { 3, "ben@test.com", "ben@123" },
                    { 4, "jack@test.com", "jack@456" },
                    { 5, "max@test.com", "max@789" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_AllUsers_Email",
                table: "AllUsers",
                column: "Email",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AllUsers");
        }
    }
}
