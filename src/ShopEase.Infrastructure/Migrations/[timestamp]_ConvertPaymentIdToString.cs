using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace ShopEase.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class ConvertPaymentIdToString : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Step 1: Drop foreign key constraint
            migrationBuilder.DropForeignKey(
                name: "FK_Orders_Payments_PaymentId",
                table: "Orders");

            // Step 2: Create a temporary column for new string IDs
            migrationBuilder.AddColumn<string>(
                name: "PaymentId_temp",
                table: "Payments",
                type: "text",
                nullable: false,
                defaultValue: "");

            // Step 3: Populate the temporary column with converted values
            migrationBuilder.Sql(@"
                UPDATE ""Payments"" 
                SET ""PaymentId_temp"" = ""PaymentId""::text
            ");

            // Step 4: Update Orders table to use string references
            migrationBuilder.AddColumn<string>(
                name: "PaymentId_temp",
                table: "Orders",
                type: "text",
                nullable: true);

            migrationBuilder.Sql(@"
                UPDATE ""Orders"" 
                SET ""PaymentId_temp"" = ""PaymentId""::text
                WHERE ""PaymentId"" IS NOT NULL
            ");

            // Step 5: Drop the old integer columns
            migrationBuilder.DropColumn(
                name: "PaymentId",
                table: "Orders");

            migrationBuilder.DropColumn(
                name: "PaymentId",
                table: "Payments");

            // Step 6: Rename temporary columns to final names
            migrationBuilder.RenameColumn(
                name: "PaymentId_temp",
                table: "Payments",
                newName: "PaymentId");

            migrationBuilder.RenameColumn(
                name: "PaymentId_temp",
                table: "Orders",
                newName: "PaymentId");

            // Step 7: Add primary key constraint back
            migrationBuilder.AddPrimaryKey(
                name: "PK_Payments",
                table: "Payments",
                column: "PaymentId");

            // Step 8: Recreate foreign key constraint
            migrationBuilder.AddForeignKey(
                name: "FK_Orders_Payments_PaymentId",
                table: "Orders",
                column: "PaymentId",
                principalTable: "Payments",
                principalColumn: "PaymentId",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Reverse the process - convert back to integers
            migrationBuilder.DropForeignKey(
                name: "FK_Orders_Payments_PaymentId",
                table: "Orders");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Payments",
                table: "Payments");

            migrationBuilder.AddColumn<int>(
                name: "PaymentId_temp",
                table: "Payments",
                type: "integer",
                nullable: false)
                .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn);

            migrationBuilder.AddColumn<int>(
                name: "PaymentId_temp",
                table: "Orders",
                type: "integer",
                nullable: true);

            // Convert back to integers (this might lose data if strings aren't numeric)
            migrationBuilder.Sql(@"
                UPDATE ""Payments"" 
                SET ""PaymentId_temp"" = CASE 
                    WHEN ""PaymentId"" ~ '^[0-9]+$' THEN ""PaymentId""::integer 
                    ELSE 1 
                END
            ");

            migrationBuilder.Sql(@"
                UPDATE ""Orders"" 
                SET ""PaymentId_temp"" = CASE 
                    WHEN ""PaymentId"" ~ '^[0-9]+$' THEN ""PaymentId""::integer 
                    ELSE NULL 
                END
                WHERE ""PaymentId"" IS NOT NULL
            ");

            migrationBuilder.DropColumn(name: "PaymentId", table: "Payments");
            migrationBuilder.DropColumn(name: "PaymentId", table: "Orders");

            migrationBuilder.RenameColumn(name: "PaymentId_temp", table: "Payments", newName: "PaymentId");
            migrationBuilder.RenameColumn(name: "PaymentId_temp", table: "Orders", newName: "PaymentId");

            migrationBuilder.AddPrimaryKey(name: "PK_Payments", table: "Payments", column: "PaymentId");

            migrationBuilder.AddForeignKey(
                name: "FK_Orders_Payments_PaymentId",
                table: "Orders",
                column: "PaymentId",
                principalTable: "Payments",
                principalColumn: "PaymentId",
                onDelete: ReferentialAction.SetNull);
        }
    }
}