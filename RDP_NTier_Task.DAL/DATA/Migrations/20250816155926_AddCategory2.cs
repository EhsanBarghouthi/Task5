using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RDP_NTier_Task.DAL.DATA.Migrations
{
    /// <inheritdoc />
    public partial class AddCategory2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_BaseModels",
                table: "BaseModels");

            migrationBuilder.DropColumn(
                name: "Discriminator",
                table: "BaseModels");

            migrationBuilder.RenameTable(
                name: "BaseModels",
                newName: "Categories");

            migrationBuilder.AlterColumn<string>(
                name: "categoryName",
                table: "Categories",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_Categories",
                table: "Categories",
                column: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_Categories",
                table: "Categories");

            migrationBuilder.RenameTable(
                name: "Categories",
                newName: "BaseModels");

            migrationBuilder.AlterColumn<string>(
                name: "categoryName",
                table: "BaseModels",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddColumn<string>(
                name: "Discriminator",
                table: "BaseModels",
                type: "nvarchar(13)",
                maxLength: 13,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddPrimaryKey(
                name: "PK_BaseModels",
                table: "BaseModels",
                column: "Id");
        }
    }
}
