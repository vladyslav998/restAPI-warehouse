using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Infrastructure.Persistence.Migrations;

[DbContext(typeof(ApplicationDbContext))]
[Migration("20261214130000_InitialCreate")]
public sealed class InitialCreate : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "categories",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                name = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table => table.PrimaryKey("pk_categories", x => x.id));

        migrationBuilder.CreateTable(
            name: "warehouses",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                name = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                address = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table => table.PrimaryKey("pk_warehouses", x => x.id));

        migrationBuilder.CreateTable(
            name: "items",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                title = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                description = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                quantity = table.Column<decimal>(type: "numeric(18,3)", precision: 18, scale: 3, nullable: false),
                created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                warehouse_id = table.Column<Guid>(type: "uuid", nullable: false),
                attributes = table.Column<string>(type: "jsonb", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_items", x => x.id);
                table.CheckConstraint("ck_items_quantity_nonnegative", "quantity >= 0");
                table.ForeignKey(
                    name: "fk_items_warehouses_warehouse_id",
                    column: x => x.warehouse_id,
                    principalTable: "warehouses",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "item_categories",
            columns: table => new
            {
                item_id = table.Column<Guid>(type: "uuid", nullable: false),
                category_id = table.Column<Guid>(type: "uuid", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_item_categories", x => new { x.item_id, x.category_id });
                table.ForeignKey(
                    name: "fk_item_categories_categories_category_id",
                    column: x => x.category_id,
                    principalTable: "categories",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "fk_item_categories_items_item_id",
                    column: x => x.item_id,
                    principalTable: "items",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "item_attachments",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                original_name = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                storage_path = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                item_id = table.Column<Guid>(type: "uuid", nullable: false),
                created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_item_attachments", x => x.id);
                table.ForeignKey(
                    name: "fk_item_attachments_items_item_id",
                    column: x => x.item_id,
                    principalTable: "items",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(name: "ix_categories_name", table: "categories", column: "name", unique: true);
        migrationBuilder.CreateIndex(name: "ix_warehouses_name", table: "warehouses", column: "name", unique: true);
        migrationBuilder.CreateIndex(name: "ix_items_title", table: "items", column: "title", unique: true);
        migrationBuilder.CreateIndex(name: "ix_items_warehouse_id", table: "items", column: "warehouse_id");
        migrationBuilder.CreateIndex(name: "ix_item_categories_category_id", table: "item_categories", column: "category_id");
        migrationBuilder.CreateIndex(name: "ix_item_attachments_item_id", table: "item_attachments", column: "item_id");
    }

    protected override void BuildTargetModel(ModelBuilder modelBuilder)
    {
        modelBuilder.HasAnnotation("ProductVersion", "10.0.12");
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(name: "item_attachments");
        migrationBuilder.DropTable(name: "item_categories");
        migrationBuilder.DropTable(name: "categories");
        migrationBuilder.DropTable(name: "items");
        migrationBuilder.DropTable(name: "warehouses");
    }
}
