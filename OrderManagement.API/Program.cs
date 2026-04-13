using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using MediatR;
using FluentValidation;
using Serilog;
using OrderManagement.API.Middleware;
using OrderManagement.Domain.Interfaces;
using OrderManagement.Application.Interfaces;
using OrderManagement.Application.Services;
using OrderManagement.Application.Behaviors;
using OrderManagement.Application.Commands.CreateOrder;
using OrderManagement.Application.Approvals;
using OrderManagement.Infrastructure.Persistence;
using OrderManagement.Infrastructure.Repositories;
using OrderManagement.Infrastructure.Services;
using OrderManagement.Infrastructure.Proxies;
using OrderManagement.Infrastructure.Queries;
using OrderManagement.API.GraphQL;
using MassTransit;
using OrderManagement.API.Messaging.Consumers;
using Asp.Versioning;
using OrderManagement.API.Hubs;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using Microsoft.Extensions.FileProviders;

// Configurar Serilog antes de construir la app
Log.Logger = new LoggerConfiguration()
    .WriteTo.Console(outputTemplate:
        "[{Timestamp:HH:mm:ss} {Level:u3}] {Message:lj}{NewLine}{Exception}")
    .CreateLogger();

var builder = WebApplication.CreateBuilder(args);

// Reemplazar el logger de .NET con Serilog
builder.Host.UseSerilog();

builder.Host.UseDefaultServiceProvider(options => 
{
    options.ValidateScopes = false;
    options.ValidateOnBuild = false;
});

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite("Data Source=orders.db"));

builder.Services.AddMemoryCache();

// Configurar MediatR
builder.Services.AddMediatR(cfg => {
    cfg.RegisterServicesFromAssembly(typeof(CreateOrderCommand).Assembly);
    
    // El orden importa: Logging primero, luego Validación, luego Performance
    cfg.AddBehavior(typeof(IPipelineBehavior<,>), typeof(LoggingBehavior<,>));
    cfg.AddBehavior(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));
    cfg.AddBehavior(typeof(IPipelineBehavior<,>), typeof(PerformanceBehavior<,>));
});

// Registrar Validadores
builder.Services.AddValidatorsFromAssembly(typeof(CreateOrderCommand).Assembly);

builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

// Configuración de Repositorios con Proxy de Caching
builder.Services.AddScoped<OrderRepository>(); // Implementación real para ser envuelta
builder.Services.AddScoped<HighValueOrderApprovalHandler>();
builder.Services.AddScoped<IOrderRepository>(sp => 
    new CachedOrderRepository(sp.GetRequiredService<OrderRepository>(), sp.GetRequiredService<IMemoryCache>()));
builder.Services.AddScoped<ICustomerRepository, CustomerRepository>();

// GraphQL
builder.Services
    .AddGraphQLServer()
    .AddQueryType<Query>()
    .AddMutationType<Mutation>()
    .AddFiltering()
    .AddSorting()
    .AddInterfaceType<MediatR.INotification>(d => d.Name("MediatR_INotification").Field("placeholder").Type<StringType>())
    .ModifyOptions(o => o.StrictValidation = false);

// MassTransit
builder.Services.AddMassTransit(x =>
{
    x.AddConsumer<OrderCreatedConsumer>();

    x.UsingInMemory((context, cfg) =>
    {
        cfg.ConfigureEndpoints(context);
    });
});

// Servicios de Aplicación (Clean Architecture)
builder.Services.AddTransient<IOrderBuilder, OrderBuilder>();
builder.Services.AddScoped<IOrderService, OrderService>();
builder.Services.AddScoped<EmailNotificationService>();
builder.Services.AddScoped<SmsNotificationService>();
builder.Services.AddScoped<INotificationFactory, NotificationFactory>();
builder.Services.AddScoped<CreditCardPaymentService>();
builder.Services.AddScoped<PayPalPaymentService>();
builder.Services.AddScoped<IPaymentFactory, PaymentFactory>();
builder.Services.AddScoped<IOrderQueryService, OrderQueryService>();

// Health Checks (comentado por choque con MassTransit inMemory)
// builder.Services.AddHealthChecks()
//    .AddDbContextCheck<ApplicationDbContext>("database");

// API Versioning
builder.Services.AddApiVersioning(options =>
{
    options.DefaultApiVersion = new ApiVersion(1, 0);
    options.AssumeDefaultVersionWhenUnspecified = true;
    options.ReportApiVersions = true;
}).AddMvc();

// Configuración de CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll",
        policy => policy
            .AllowAnyOrigin()
            .AllowAnyMethod()
            .AllowAnyHeader());
});

// Configuración JWT
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = "OrderManagementAPI",
        ValidAudience = "OrderManagementClients",
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes("EstaEsUnaClaveSecretaMuyLargaYSeguraParaJWTDeOrderManagement"))
    };
});
builder.Services.AddAuthorization();

builder.Services.AddControllers();
builder.Services.AddSignalR();

var app = builder.Build();

// Inicializar Base de Datos (Development)
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var context = services.GetRequiredService<ApplicationDbContext>();
    // context.Database.EnsureDeleted(); // Opcional para reset total
    context.Database.EnsureCreated();
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseCors("AllowAll"); // Habilitar CORS

app.UseDefaultFiles();
app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new PhysicalFileProvider(
        System.IO.Path.Combine(builder.Environment.ContentRootPath, "../OrderManagement.Frontend")),
    RequestPath = ""
});

app.UseAuthentication(); // Añadido
app.UseAuthorization();  // Añadido

app.UseMiddleware<RequestTimingMiddleware>();

app.MapGraphQL();

// Middleware de Serilog — loguea cada request automáticamente
app.UseSerilogRequestLogging();

app.MapControllers();
app.MapHub<OrderHub>("/orderHub");
// app.MapHealthChecks("/health");

app.Run();