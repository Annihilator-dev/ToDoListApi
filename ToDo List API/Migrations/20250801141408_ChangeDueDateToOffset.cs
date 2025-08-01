using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TodoListApi.Migrations
{
    /// <inheritdoc />
    public partial class ChangeDueDateToOffset : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<DateTimeOffset?>(
                name: "DueDate",
                table: "TodoItems",
                type: "timestamp with time zone",
                nullable: true,
                oldClrType: typeof(DateTime?),
                oldType: "timestamp without time zone",
                oldNullable: true);
        }
        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<DateTime?>(
                name: "DueDate",
                table: "TodoItems",
                type: "timestamp without time zone",
                nullable: true,
                oldClrType: typeof(DateTimeOffset?),
                oldType: "timestamp with time zone",
                oldNullable: true);
        }
    }
}