using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using UsuariosAPI.Data;
using UsuariosAPI.Services;

// 'WebApplication.CreateBuilder': Inicializa el constructor de la aplicación web, encargada de configurar servicios y el servidor.
var builder = WebApplication.CreateBuilder(args);

// 'AddControllers': Registra los controladores en el contenedor de servicios para que la API pueda manejar rutas y peticiones HTTP.
builder.Services.AddControllers();
// 'AddEndpointsApiExplorer': Expone los puntos de entrada (endpoints) de la API para que herramientas externas puedan leerlos.
builder.Services.AddEndpointsApiExplorer();
// 'AddSwaggerGen': Configura Swagger para generar documentación visual e interactiva de la API.
builder.Services.AddSwaggerGen(options =>
{
    options.AddSecurityDefinition("Bearer", new Microsoft.OpenApi.Models.OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = Microsoft.OpenApi.Models.SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = Microsoft.OpenApi.Models.ParameterLocation.Header,
        Description = "Ingrese: Bearer {token}"
    });

    options.AddSecurityRequirement(new Microsoft.OpenApi.Models.OpenApiSecurityRequirement
    {
        {
            new Microsoft.OpenApi.Models.OpenApiSecurityScheme
            {
                Reference = new Microsoft.OpenApi.Models.OpenApiReference
                {
                    Type = Microsoft.OpenApi.Models.ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            new string[] {}
        }
    });
});
// 'AddSingleton': Registra 'LogService' como una instancia única que vivirá durante todo el tiempo que la aplicación esté encendida.
builder.Services.AddSingleton<LogService>();

// 'AddDbContext': Registra el contexto de la base de datos (AppDbContext).
// 'UseSqlServer': Indica que utilizaremos SQL Server y extrae la cadena de conexión desde el archivo appsettings.json.
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Configuración de JWT: Lee la sección "Jwt" de la configuración para obtener la clave secreta, el emisor y la audiencia.
var jwtSettings = builder.Configuration.GetSection("Jwt");
// Convierte la clave de texto en un arreglo de bytes para procesos criptográficos.
var key = Encoding.ASCII.GetBytes(jwtSettings["Key"]);

// 'AddAuthentication': Configura el sistema de autenticación de la API.
builder.Services.AddAuthentication(options =>
{
    // Define que el esquema por defecto para identificar al usuario será mediante Tokens JWT (Bearer).
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
// 'AddJwtBearer': Define las reglas estrictas para validar el Token que envíe el cliente.
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true, // Verifica que el emisor del token sea el correcto.
        ValidateAudience = true, // Verifica que el receptor del token sea el correcto.
        ValidateLifetime = true, // Verifica que el token no haya expirado.
        ValidateIssuerSigningKey = true, // Valida que la firma del token coincida con nuestra clave secreta.
        ValidIssuer = jwtSettings["Issuer"],
        ValidAudience = jwtSettings["Audience"],
        // 'SymmetricSecurityKey': Crea la llave de validación a partir de los bytes de nuestra clave secreta.
        IssuerSigningKey = new SymmetricSecurityKey(key)
    };
});

// 'AddAuthorization': Habilita el sistema de autorización para restringir acceso a usuarios según sus permisos o identidad.
builder.Services.AddAuthorization();

// 'Build': Construye la aplicación ('app') con todos los servicios configurados anteriormente.
var app = builder.Build();

// Configura el Pipeline de la solicitud HTTP (Middleware):
// Habilita la interfaz visual de Swagger en ambientes de desarrollo.
app.UseSwagger();
app.UseSwaggerUI();

// 'UseAuthentication': Middleware que intercepta la petición para leer y validar el Token JWT del usuario.
app.UseAuthentication();
// 'UseAuthorization': Middleware que verifica si el usuario autenticado tiene permiso para acceder al recurso solicitado.
app.UseAuthorization();

// 'MapControllers': Mapea automáticamente las rutas definidas en los controladores de la carpeta Controllers.
app.MapControllers();

// 'Run': Inicia la ejecución de la aplicación y comienza a escuchar peticiones.
app.Run();
