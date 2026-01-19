using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.data.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterDatabase()
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "pm_tb_devices",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "char(36)", nullable: false, defaultValueSql: "UUID()", collation: "ascii_general_ci"),
                    device_id = table.Column<string>(type: "varchar(150)", maxLength: 150, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    plant_id = table.Column<Guid>(type: "char(36)", nullable: true, collation: "ascii_general_ci"),
                    created_at = table.Column<DateTime>(type: "datetime", nullable: false, defaultValueSql: "now()"),
                    created_by = table.Column<string>(type: "varchar(16)", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    updated_at = table.Column<DateTime>(type: "datetime", nullable: false, defaultValueSql: "now()"),
                    updated_by = table.Column<string>(type: "varchar(16)", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    deleted_at = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    deleted_by = table.Column<Guid>(type: "char(36)", nullable: true, collation: "ascii_general_ci"),
                    deleted = table.Column<bool>(type: "tinyint(1)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_pm_tb_devices", x => x.id);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "pm_tb_plants",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "char(36)", nullable: false, defaultValueSql: "UUID()", collation: "ascii_general_ci"),
                    name = table.Column<string>(type: "varchar(150)", maxLength: 150, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    scientific_name = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    solar_light = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    humidity_percent = table.Column<decimal>(type: "decimal(65,30)", nullable: false),
                    last_fertilization = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    created_at = table.Column<DateTime>(type: "datetime", nullable: false, defaultValueSql: "now()"),
                    created_by = table.Column<string>(type: "varchar(16)", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    updated_at = table.Column<DateTime>(type: "datetime", nullable: false, defaultValueSql: "now()"),
                    updated_by = table.Column<string>(type: "varchar(16)", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    deleted_at = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    deleted_by = table.Column<Guid>(type: "char(36)", nullable: true, collation: "ascii_general_ci"),
                    deleted = table.Column<bool>(type: "tinyint(1)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_pm_tb_plants", x => x.id);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "pm_tb_telemetries",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "char(36)", nullable: false, defaultValueSql: "UUID()", collation: "ascii_general_ci"),
                    device_id = table.Column<string>(type: "varchar(255)", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    temperature = table.Column<decimal>(type: "decimal(65,30)", nullable: true),
                    humidity = table.Column<decimal>(type: "decimal(65,30)", nullable: true),
                    timestamp = table.Column<DateTime>(type: "datetime(6)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_pm_tb_telemetries", x => x.id);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateIndex(
                name: "IX_pm_tb_devices_created_at",
                table: "pm_tb_devices",
                column: "created_at");

            migrationBuilder.CreateIndex(
                name: "IX_pm_tb_devices_deleted",
                table: "pm_tb_devices",
                column: "deleted");

            migrationBuilder.CreateIndex(
                name: "IX_pm_tb_devices_updated_at",
                table: "pm_tb_devices",
                column: "updated_at");

            migrationBuilder.CreateIndex(
                name: "IX_pm_tb_plants_created_at",
                table: "pm_tb_plants",
                column: "created_at");

            migrationBuilder.CreateIndex(
                name: "IX_pm_tb_plants_deleted",
                table: "pm_tb_plants",
                column: "deleted");

            migrationBuilder.CreateIndex(
                name: "IX_pm_tb_plants_id",
                table: "pm_tb_plants",
                column: "id");

            migrationBuilder.CreateIndex(
                name: "IX_pm_tb_plants_last_fertilization",
                table: "pm_tb_plants",
                column: "last_fertilization");

            migrationBuilder.CreateIndex(
                name: "IX_pm_tb_plants_updated_at",
                table: "pm_tb_plants",
                column: "updated_at");

            migrationBuilder.CreateIndex(
                name: "IX_pm_tb_telemetries_device_id",
                table: "pm_tb_telemetries",
                column: "device_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "pm_tb_devices");

            migrationBuilder.DropTable(
                name: "pm_tb_plants");

            migrationBuilder.DropTable(
                name: "pm_tb_telemetries");
        }
    }
}
