using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace OrderManagement.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddProductsCatalog : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<int>(
                name: "Status",
                table: "Orders",
                type: "INTEGER",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "TEXT",
                oldMaxLength: 50);

            migrationBuilder.AddColumn<string>(
                name: "PaymentMethod",
                table: "Orders",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TableId",
                table: "Orders",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ProductId",
                table: "OrderItems",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "Products",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", nullable: false),
                    UnitPrice = table.Column<decimal>(type: "TEXT", nullable: false),
                    Stock = table.Column<int>(type: "INTEGER", nullable: false),
                    Category = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Products", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Tables",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Number = table.Column<int>(type: "INTEGER", nullable: false),
                    Name = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    Status = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Tables", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "Customers",
                columns: new[] { "Id", "CreatedAt", "Email", "FirstName", "LastName" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 4, 14, 17, 6, 29, 60, DateTimeKind.Utc).AddTicks(6922), "mesa.anonima@restaurant.com", "Restaurante", "Local" },
                    { 2, new DateTime(2026, 4, 14, 17, 6, 29, 60, DateTimeKind.Utc).AddTicks(6930), "cliente.vip@example.com", "Cliente", "Frecuente" }
                });

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "Id", "Category", "Name", "Stock", "UnitPrice" },
                values: new object[,]
                {
                    { 1, "Entradas", "Nachos Supremos", 50, 12.50m },
                    { 2, "Entradas", "Alitas BBQ (10 unidades)", 40, 15.00m },
                    { 3, "Entradas", "Papas Fritas Grandes", 100, 8.00m },
                    { 4, "Entradas", "Palitos de Mozzarella", 30, 10.50m },
                    { 5, "Entradas", "Bruschetta Napolitana", 25, 9.00m },
                    { 6, "Fuertes", "Hamburguesa Angus", 60, 18.00m },
                    { 7, "Fuertes", "Pizza Pepperoni (Mediana)", 35, 22.00m },
                    { 8, "Fuertes", "Pasta Carbonara", 30, 16.50m },
                    { 9, "Fuertes", "Ribeye Steak (300g)", 20, 28.00m },
                    { 10, "Fuertes", "Ensalada César con Pollo", 45, 14.00m },
                    { 11, "Fuertes", "Tacos de Al Pastor (3 unidades)", 80, 12.00m },
                    { 12, "Fuertes", "Sándwich de Pollo Crispy", 55, 13.50m },
                    { 13, "Bebidas", "Coca-Cola Original 600ml", 120, 3.50m },
                    { 14, "Bebidas", "Jugo de Naranja Natural", 40, 4.50m },
                    { 15, "Bebidas", "Cerveza Artesanal (Lager)", 90, 6.00m },
                    { 16, "Bebidas", "Limonada de Coco", 35, 5.50m },
                    { 17, "Bebidas", "Café Americano", 200, 3.00m },
                    { 18, "Postres", "Brownie con Helado", 25, 7.50m },
                    { 19, "Postres", "Cheesecake de Frutos Rojos", 20, 8.50m },
                    { 20, "Postres", "Flan de la Casa", 30, 6.00m }
                });

            migrationBuilder.InsertData(
                table: "Tables",
                columns: new[] { "Id", "Name", "Number", "Status" },
                values: new object[,]
                {
                    { 1, "Terraza 1", 1, 0 },
                    { 2, "Terraza 2", 2, 0 },
                    { 3, "Salón A-1", 3, 0 },
                    { 4, "Salón A-2", 4, 0 },
                    { 5, "Salón Principal", 5, 0 },
                    { 6, "Bar Barra", 6, 0 },
                    { 7, "VIP Gold", 7, 0 },
                    { 8, "Ventanal 1", 8, 0 },
                    { 9, "Ventanal 2", 9, 0 },
                    { 10, "Patio Trasero", 10, 0 },
                    { 11, "Mesa Familiar", 11, 0 },
                    { 12, "Chef Table", 12, 0 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Orders_TableId",
                table: "Orders",
                column: "TableId");

            migrationBuilder.CreateIndex(
                name: "IX_OrderItems_ProductId",
                table: "OrderItems",
                column: "ProductId");

            migrationBuilder.AddForeignKey(
                name: "FK_OrderItems_Products_ProductId",
                table: "OrderItems",
                column: "ProductId",
                principalTable: "Products",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Orders_Tables_TableId",
                table: "Orders",
                column: "TableId",
                principalTable: "Tables",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_OrderItems_Products_ProductId",
                table: "OrderItems");

            migrationBuilder.DropForeignKey(
                name: "FK_Orders_Tables_TableId",
                table: "Orders");

            migrationBuilder.DropTable(
                name: "Products");

            migrationBuilder.DropTable(
                name: "Tables");

            migrationBuilder.DropIndex(
                name: "IX_Orders_TableId",
                table: "Orders");

            migrationBuilder.DropIndex(
                name: "IX_OrderItems_ProductId",
                table: "OrderItems");

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DropColumn(
                name: "PaymentMethod",
                table: "Orders");

            migrationBuilder.DropColumn(
                name: "TableId",
                table: "Orders");

            migrationBuilder.DropColumn(
                name: "ProductId",
                table: "OrderItems");

            migrationBuilder.AlterColumn<string>(
                name: "Status",
                table: "Orders",
                type: "TEXT",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(int),
                oldType: "INTEGER",
                oldMaxLength: 50);
        }
    }
}
