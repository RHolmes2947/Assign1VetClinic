using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Assign1VetClinic.Migrations
{
    /// <inheritdoc />
    public partial class SeedData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "VetDoctors",
                columns: new[] { "Id", "Name", "Specialty" },
                values: new object[,]
                {
                    { 1, "Dr. Smith", "General" },
                    { 2, "Dr. Lee", "Surgery" },
                    { 3, "Dr. Patel", "Dermatology" }
                });

            migrationBuilder.InsertData(
                table: "Pets",
                columns: new[] { "Id", "MicrochipId", "Name", "Species", "VetDoctorId" },
                values: new object[,]
                {
                    { 1, "MC1001", "Buddy", "Dog", 1 },
                    { 2, "MC1002", "Mittens", "Cat", 2 },
                    { 3, "MC1003", "Charlie", "Dog", 2 },
                    { 4, "MC1004", "Luna", "Rabbit", 3 }
                });

            migrationBuilder.InsertData(
                table: "PetProfiles",
                columns: new[] { "Id", "PetId", "VetNotes" },
                values: new object[,]
                {
                    { 1, 1, "Healthy. Annual checkup completed." },
                    { 2, 2, "Mild allergy. Prescribed hypoallergenic diet." },
                    { 3, 3, "Post-surgery follow-up. Healing well." },
                    { 4, 4, "Routine vaccination done." }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "PetProfiles",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "PetProfiles",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "PetProfiles",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "PetProfiles",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Pets",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Pets",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Pets",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Pets",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "VetDoctors",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "VetDoctors",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "VetDoctors",
                keyColumn: "Id",
                keyValue: 3);
        }
    }
}
