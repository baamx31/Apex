using Apex.Events.Data;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Apex.Events.Migrations
{
    [DbContext(typeof(EventsDbContext))]
    [Migration("20260105160000_AddStaffRole")]
    public partial class AddStaffRole : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Role",
                table: "Staff",
                type: "TEXT",
                maxLength: 20,
                nullable: false,
                defaultValue: "TeamLeader");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Role",
                table: "Staff");
        }
    }
}
