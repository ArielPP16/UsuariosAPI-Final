using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace UsuariosAPI.Migrations
{
    // 'public partial class InitialCreate : Migration': Clase que representa una "Migración".
    // Hereda de 'Migration', lo que le permite enviar instrucciones de estructura (DDL) a SQL Server.
    // 'partial' indica que el código de esta clase puede estar dividido en varios archivos.
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        // 'Up': Este método se ejecuta cuando aplicas la migración (Update-Database).
        // Su función es "subir" o crear los cambios en la estructura de la base de datos.
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // 'migrationBuilder.CreateTable': Comando para crear una nueva tabla física en SQL.
            migrationBuilder.CreateTable(
                name: "Usuarios", // Define el nombre de la tabla en la base de datos.
                columns: table => new
                {
                    // Define la columna 'Id' como un entero (int), obligatorio (nullable: false).
                    // '.Annotation("SqlServer:Identity", "1, 1")': Configura la columna como Autoincremental (empieza en 1 y suma 1).
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),

                    // Define 'Nombre' como cadena de texto (nvarchar) con un límite de 100 caracteres.
                    Nombre = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),

                    // Define 'Correo' como texto de longitud máxima permitida por SQL (nvarchar(max)).
                    Correo = table.Column<string>(type: "nvarchar(max)", nullable: false),

                    // Define 'Password' para almacenar el hash de la contraseña.
                    Password = table.Column<string>(type: "nvarchar(max)", nullable: false),

                    // Define 'FechaNacimiento' mapeada al tipo de dato 'datetime2' de SQL.
                    FechaNacimiento = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                // 'constraints': Define las restricciones de la tabla.
                constraints: table =>
                {
                    // 'PrimaryKey': Establece que la columna 'Id' es la Llave Primaria única de la tabla.
                    table.PrimaryKey("PK_Usuarios", x => x.Id);
                });
        }

        /// <inheritdoc />
        // 'Down': Este método se ejecuta cuando quieres deshacer la migración (Rollback).
        // Su función es revertir exactamente lo que hizo el método 'Up'.
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // 'DropTable': Elimina por completo la tabla 'Usuarios' y todos sus datos de la base de datos.
            migrationBuilder.DropTable(
                name: "Usuarios");
        }
    }
}