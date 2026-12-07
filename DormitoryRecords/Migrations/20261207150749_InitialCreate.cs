using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace DormitoryRecords.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Dormitories",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Number = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Address = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Capacity = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Dormitories", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Residents",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FullName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    DormitoryName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    RoomNumber = table.Column<int>(type: "int", nullable: false),
                    CheckInDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Phone = table.Column<string>(type: "nvarchar(13)", maxLength: 13, nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    IsCheckedOut = table.Column<bool>(type: "bit", nullable: false),
                    DormitoryId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Residents", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Residents_Dormitories_DormitoryId",
                        column: x => x.DormitoryId,
                        principalTable: "Dormitories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "Dormitories",
                columns: new[] { "Id", "Address", "Capacity", "Number" },
                values: new object[,]
                {
                    { 1, "вул. Студентська, 10", 320, "Гуртожиток №1" },
                    { 2, "вул. Студентська, 12", 280, "Гуртожиток №2" },
                    { 3, "пр. Молодіжний, 5", 400, "Гуртожиток №3" }
                });

            migrationBuilder.InsertData(
                table: "Residents",
                columns: new[] { "Id", "CheckInDate", "DormitoryId", "DormitoryName", "FullName", "IsCheckedOut", "Notes", "Phone", "RoomNumber" },
                values: new object[,]
                {
                    { 1, new DateTime(2025, 9, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, "Гуртожиток №1", "Коваленко Іван Петрович", false, "Староста поверху", "+380671112233", 304 },
                    { 2, new DateTime(2026, 2, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, "Гуртожиток №2", "Шевченко Марія Олександрівна", false, null, "+380502223344", 112 },
                    { 3, new DateTime(2024, 9, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, "Гуртожиток №1", "Бондар Олег Сергійович", false, "Потрібно продовжити договір", "+380933334455", 418 },
                    { 4, new DateTime(2026, 9, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, "Гуртожиток №3", "Мельник Олена Ігорівна", false, null, "+380664445566", 205 },
                    { 5, new DateTime(2025, 3, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, "Гуртожиток №2", "Ткаченко Дмитро Андрійович", false, null, "+380975556677", 310 },
                    { 6, new DateTime(2026, 5, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, "Гуртожиток №1", "Савченко Анна Миколаївна", false, null, "+380636667788", 109 },
                    { 7, new DateTime(2025, 10, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, "Гуртожиток №3", "Кравченко Артем Вікторович", false, null, "+380957778899", 402 },
                    { 8, new DateTime(2026, 9, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, "Гуртожиток №2", "Поліщук Софія Русланівна", false, null, "+380688889900", 214 },
                    { 9, new DateTime(2026, 9, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, "Гуртожиток №1", "Лисенко Максим Юрійович", false, null, "+380991112200", 304 },
                    { 10, new DateTime(2026, 1, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, "Гуртожиток №3", "Гончаренко Дарина Василівна", false, null, "+380732223311", 118 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Residents_DormitoryId",
                table: "Residents",
                column: "DormitoryId");

            migrationBuilder.CreateIndex(
                name: "IX_Residents_Phone",
                table: "Residents",
                column: "Phone",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Residents");

            migrationBuilder.DropTable(
                name: "Dormitories");
        }
    }
}
