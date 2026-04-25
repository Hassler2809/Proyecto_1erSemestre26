using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Text;
using WebAPI.Data.Repository;
using WebAPI.Data.Security;
using WebAPI.Model.Configuration;
using WebAPI.Model.Security;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();

//Configuraci�n de los Servicios de Identidad
builder.Services.AddDbContext<ApplicationDbContext>(options =>
options.UseSqlServer(builder.Configuration.GetConnectionString("ConnectionString"))); 

builder.Services.AddIdentity<ApplicationUser, IdentityRole>()
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddDefaultTokenProviders();

builder.Services.AddScoped<IUserClaimsPrincipalFactory<ApplicationUser>, CustomClaimsPrincipalFactory>();

//Configuraci�n de tipos roles de la aplicaci�n
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("Admin", policy => policy.RequireRole("Admin"));
    options.AddPolicy("Vendedor", policy => policy.RequireRole("Vendedor"));
});



//Configuraci�n de la integraci�n y validaci�n de Autorizaci�n
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "WebAPIREST",
        Version = "v1"
    });
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme()
    {
        Name = "Authorization",
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = $@"JWT Authorization header using the Bearer scheme. +
                       \r\n\r\n Enter prefix (Bearer), space, and then your token.
                       Example: 'Bearer 1a234ert789fgcv%4578...'"
    });
    c.AddSecurityRequirement(new OpenApiSecurityRequirement {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            new string[] {}
        }
    });
});



//Inyectando el modelo JwtConfig y le estamos cargando el objeto JwtConfig del archivo appsettings.json
builder.Services.Configure<JwtConfig>(builder.Configuration.GetSection("JwtConfig"));

//inyecion de  repositorios
builder.Services.AddScoped<UsuarioRepository>();
builder.Services.AddScoped<RolRepository>();
builder.Services.AddScoped<CompraRepository>();
builder.Services.AddScoped<VentaRepository>();
builder.Services.AddControllers();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()   // permite cualquier host/puerto
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});



var secret = builder.Configuration.GetSection("JwtConfig:Secret").Value;

//AddAuthentication permite agregar y personalizar los permisos que se requieren para autenticar
builder.Services.AddAuthentication(options =>
{
    //Definir los esquemas de autenticacion estandar/por defecto de la API
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
}
)
    //Agregar las opciones del Jwt
    .AddJwtBearer(jwt =>
    {
        var key = Encoding.ASCII.GetBytes(secret);

        //Indica que el token debe guardarse una vez que la autenticacion fue verdadera
        jwt.SaveToken = true;

        //Configuracion de parametros de validacion del token
        jwt.TokenValidationParameters = new Microsoft.IdentityModel.Tokens.TokenValidationParameters()
        {
            //Asegurar que la key del token siempre sea validada
            ValidateIssuerSigningKey = true,

            //Validacion de que la key que se recibe es igual a la key creada o generada
            IssuerSigningKey = new SymmetricSecurityKey(key),

            //Asegurar que no hubo manipulacion del token desde que lo emitio su emisor
            ValidateIssuer = false,//true

            //Validar el destinatario para el cual el token fue creado
            ValidateAudience = false,//true

            //Valida el tiempo de vida del token
            ValidateLifetime = true,

            //Tiempo de expiracion del token
            RequireExpirationTime = true
        };
    }
 );



var app = builder.Build();


app.UseSwagger();
app.UseSwaggerUI();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

//Inyeccion del servicio de autenticacion a la app
app.UseCors("AllowAll");

app.UseAuthentication();

app.UseAuthorization();


app.MapControllers();

app.Run();
