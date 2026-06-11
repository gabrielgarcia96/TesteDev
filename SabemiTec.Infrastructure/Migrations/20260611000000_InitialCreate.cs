using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using SabemiTec.Infrastructure.Db;

#nullable disable

namespace SabemiTec.Infrastructure.Migrations;

[DbContext(typeof(AppContextDb))]
[Migration("20260611000000_InitialCreate")]
public partial class InitialCreate : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "contract_status",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                ContractId = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                LastStatus = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                LastValue = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                LastPaymentDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table => table.PrimaryKey("PK_contract_status", x => x.Id));

        migrationBuilder.CreateTable(
            name: "payment_events",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                TransactionId = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                ContractId = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                Value = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                PaymentDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                BankStatus = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                RawPayload = table.Column<string>(type: "jsonb", nullable: false),
                ProcessingStatus = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                ErrorMessage = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                ProcessedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
            },
            constraints: table => table.PrimaryKey("PK_payment_events", x => x.Id));

        migrationBuilder.CreateIndex(
            name: "ux_contract_status_contract_id",
            table: "contract_status",
            column: "ContractId",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_payment_events_ProcessingStatus_CreatedAt",
            table: "payment_events",
            columns: new[] { "ProcessingStatus", "CreatedAt" });

        migrationBuilder.CreateIndex(
            name: "ux_payment_events_transaction_id",
            table: "payment_events",
            column: "TransactionId",
            unique: true);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(name: "contract_status");
        migrationBuilder.DropTable(name: "payment_events");
    }
}
