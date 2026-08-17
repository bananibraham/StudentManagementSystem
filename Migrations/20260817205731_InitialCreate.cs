using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace StudentManagement.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Courses",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "varchar(150)", maxLength: 150, nullable: false),
                    DurationInHours = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Courses", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Students",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Age = table.Column<int>(type: "int", nullable: false),
                    Percentage = table.Column<decimal>(type: "decimal(4,2)", precision: 4, scale: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Students", x => x.Id);
                    table.CheckConstraint("CK_Student_Age", "[Age] >= 16");
                    table.CheckConstraint("CK_Student_Email", "[Email] LIKE '%@%._%'");
                });

            migrationBuilder.InsertData(
                table: "Courses",
                columns: new[] { "Id", "Description", "DurationInHours", "Name" },
                values: new object[,]
                {
                    { 1, "Learn C# programming.", 30, "C# Programming" },
                    { 2, "Learn SQL Server.", 25, "Database" },
                    { 3, "Learn EF Core Code First.", 20, "Entity Framework Core" },
                    { 4, "Learn web development.", 35, "Web Development" },
                    { 5, "Learn OOP concepts.", 25, "Object Oriented Programming" }
                });

            migrationBuilder.InsertData(
                table: "Students",
                columns: new[] { "Id", "Age", "Email", "Name", "Percentage" },
                values: new object[,]
                {
                    { 1, 20, "ahmed@gmail.com", "Ahmed Ali", 85.50m },
                    { 2, 19, "sara@gmail.com", "Sara Mohamed", 90.25m },
                    { 3, 21, "omar@gmail.com", "Omar Hassan", 78.75m },
                    { 4, 18, "mariam@gmail.com", "Mariam Ahmed", 92.00m },
                    { 5, 22, "youssef@gmail.com", "Youssef Samir", 81.50m },
                    { 6, 20, "nour@gmail.com", "Nour Khaled", 88.25m },
                    { 7, 23, "adam@gmail.com", "Adam Mostafa", 76.50m },
                    { 8, 19, "laila@gmail.com", "Laila Mahmoud", 95.75m },
                    { 9, 21, "kareem@gmail.com", "Kareem Tarek", 84.00m },
                    { 10, 18, "hana@gmail.com", "Hana Ibrahim", 89.50m }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Courses");

            migrationBuilder.DropTable(
                name: "Students");
        }
    }
}
