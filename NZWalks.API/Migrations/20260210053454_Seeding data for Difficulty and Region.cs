using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace NZWalks.API.Migrations
{
    /// <inheritdoc />
    public partial class SeedingdataforDifficultyandRegion : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Difficulties",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { new Guid("3f2504e0-4f89-11d3-9a0c-0305e82c3301"), "Easy" },
                    { new Guid("9f4d3c77-1e28-4f2a-bc9f-3a7c5c1d6e4b"), "Medium" },
                    { new Guid("c8a2f1e3-7b6d-4d9a-9f12-3e5b7a6c4d21"), "Hard" }
                });

            migrationBuilder.InsertData(
                table: "Regions",
                columns: new[] { "Id", "Code", "Name", "RegionImageUrl" },
                values: new object[,]
                {
                    { new Guid("4b7e9c2a-6f13-4d88-a5c1-2e9f7b3d6a40"), "AKL", "Auckland", "https://www.pexels.com/photo/downtown-of-auckland-20290332/" },
                    { new Guid("6a1f3e9b-8d2c-4c7a-b5f0-9e3d1a4c2f68"), "AKL", "Auckland", "https://www.pexels.com/photo/vertical-shot-of-a-city-street-with-town-hall-6202346/" },
                    { new Guid("e3b9c7a2-5d4f-4a81-9b26-7f1c8d6e0a53"), "HML", "Hamilton", "http://stock.adobe.com/in/search?k=hamilton+ontario&asset_id=358360136" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Difficulties",
                keyColumn: "Id",
                keyValue: new Guid("3f2504e0-4f89-11d3-9a0c-0305e82c3301"));

            migrationBuilder.DeleteData(
                table: "Difficulties",
                keyColumn: "Id",
                keyValue: new Guid("9f4d3c77-1e28-4f2a-bc9f-3a7c5c1d6e4b"));

            migrationBuilder.DeleteData(
                table: "Difficulties",
                keyColumn: "Id",
                keyValue: new Guid("c8a2f1e3-7b6d-4d9a-9f12-3e5b7a6c4d21"));

            migrationBuilder.DeleteData(
                table: "Regions",
                keyColumn: "Id",
                keyValue: new Guid("4b7e9c2a-6f13-4d88-a5c1-2e9f7b3d6a40"));

            migrationBuilder.DeleteData(
                table: "Regions",
                keyColumn: "Id",
                keyValue: new Guid("6a1f3e9b-8d2c-4c7a-b5f0-9e3d1a4c2f68"));

            migrationBuilder.DeleteData(
                table: "Regions",
                keyColumn: "Id",
                keyValue: new Guid("e3b9c7a2-5d4f-4a81-9b26-7f1c8d6e0a53"));
        }
    }
}
