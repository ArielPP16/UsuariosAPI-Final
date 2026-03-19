using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace UsuariosAPI.Migrations
{
    /// <inheritdoc />
    // 'public partial class ProductosTables': Clase de migración que define la estructura de las tablas de negocio.
    // Hereda de 'Migration' para que Entity Framework pueda traducir este código C# a comandos SQL.
    public partial class ProductosTables : Migration
    {
        /// <inheritdoc />
        // 'Up': Método que se ejecuta al aplicar la migración. Crea las tablas de Categorías, Proveedores y Productos.
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Crea la tabla física "Categorias" en la base de datos.
            migrationBuilder.CreateTable(
                name: "Categorias",
                columns: table => new
                {
                    // 'Id': Entero, no nulo, configurado como Autoincremental (Identity 1,1).
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    // 'Nombre': Columna de texto para la categoría.
                    Nombre = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    // Define la Llave Primaria (PK) para la tabla Categorias.
                    table.PrimaryKey("PK_Categorias", x => x.Id);
                });

            // Crea la tabla física "Proveedores".
            migrationBuilder.CreateTable(
                name: "Proveedores",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Contacto = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    // Define la Llave Primaria (PK) para la tabla Proveedores.
                    table.PrimaryKey("PK_Proveedores", x => x.Id);
                });

            // Crea la tabla física "Productos", la cual depende de las dos anteriores.
            migrationBuilder.CreateTable(
                name: "Productos",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    // 'decimal(18,2)': Define precisión para moneda (18 dígitos en total, 2 decimales).
                    Precio = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Stock = table.Column<int>(type: "int", nullable: false),
                    // Columnas que actuarán como llaves foráneas para relacionar las tablas.
                    IdProveedor = table.Column<int>(type: "int", nullable: false),
                    IdCategoria = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    // Define la Llave Primaria de Productos.
                    table.PrimaryKey("PK_Productos", x => x.Id);
                    // 'ForeignKey': Establece la relación con la tabla 'Categorias'.
                    // 'onDelete: ReferentialAction.Cascade': Si se borra una categoría, se borran sus productos automáticamente.
                    table.ForeignKey(
                        name: "FK_Productos_Categorias_IdCategoria",
                        column: x => x.IdCategoria,
                        principalTable: "Categorias",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    // 'ForeignKey': Establece la relación con la tabla 'Proveedores'.
                    table.ForeignKey(
                        name: "FK_Productos_Proveedores_IdProveedor",
                        column: x => x.IdProveedor,
                        principalTable: "Proveedores",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            // 'CreateIndex': Crea índices en las columnas de llaves foráneas para que las búsquedas y relaciones sean mucho más rápidas en SQL.
            migrationBuilder.CreateIndex(
                name: "IX_Productos_IdCategoria",
                table: "Productos",
                column: "IdCategoria");

            migrationBuilder.CreateIndex(
                name: "IX_Productos_IdProveedor",
                table: "Productos",
                column: "IdProveedor");
        }

        /// <inheritdoc />
        // 'Down': Método para revertir los cambios. Elimina las tablas en orden inverso a su creación.
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Elimina primero la tabla que tiene las relaciones (Productos).
            migrationBuilder.DropTable(
                name: "Productos");

            migrationBuilder.DropTable(
                name: "Categorias");

            migrationBuilder.DropTable(
                name: "Proveedores");
        }
    }
}
