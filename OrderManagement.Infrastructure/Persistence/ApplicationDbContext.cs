using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using OrderManagement.Domain.Common;
using OrderManagement.Domain.Entities;
using MediatR;

namespace OrderManagement.Infrastructure.Persistence;

public class ApplicationDbContext : IdentityDbContext<OrderUser, IdentityRole<int>, int>
{
    private readonly IMediator _mediator;

    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options, IMediator mediator)
        : base(options)
    {
        _mediator = mediator;
    }

    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        // 1. Guardar cambios primero para obtener los IDs generados por DB
        var result = await base.SaveChangesAsync(cancellationToken);

        // 2. Despachar eventos
        await DispatchDomainEvents();

        return result;
    }

    private async Task DispatchDomainEvents()
    {
        var domainEntities = ChangeTracker
            .Entries<BaseEntity>()
            .Where(x => x.Entity.DomainEvents != null && x.Entity.DomainEvents.Any());

        var domainEvents = domainEntities
            .SelectMany(x => x.Entity.DomainEvents)
            .ToList();

        domainEntities.ToList()
            .ForEach(entity => entity.Entity.ClearDomainEvents());

        foreach (var domainEvent in domainEvents)
        {
            await _mediator.Publish(domainEvent);
        }
    }

    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Table> Tables => Set<Table>();
    public DbSet<Product> Products => Set<Product>();

    protected override void OnModelCreating(Microsoft.EntityFrameworkCore.ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        
        modelBuilder.Entity<Order>(entity =>
        {
            entity.HasKey(o => o.Id);
            entity.Property(o => o.Status)
                  .HasMaxLength(50)
                  .IsRequired();
            entity.HasOne(o => o.Customer)
                  .WithMany()
                  .HasForeignKey(o => o.CustomerId);
            
            // Configurar campo de respaldo para items (Dominio Rico)
            var navigation = entity.Metadata.FindNavigation(nameof(Order.Items));
            navigation?.SetPropertyAccessMode(PropertyAccessMode.Field);
        });

        modelBuilder.Entity<OrderItem>(entity =>
        {
            entity.HasKey(i => i.Id);
            entity.Property(i => i.UnitPrice)
                  .HasPrecision(18, 2);
            entity.HasOne(i => i.Order)
                  .WithMany(o => o.Items)
                  .HasForeignKey(i => i.OrderId);
        });

        modelBuilder.Entity<Customer>(entity =>
        {
            entity.HasKey(c => c.Id);
            entity.Property(c => c.Email)
                  .HasMaxLength(200)
                  .IsRequired();
            entity.HasIndex(c => c.Phone)
                  .IsUnique();
        });

        // Seed Default Customers
        modelBuilder.Entity<Customer>().HasData(
            new { Id = 1, FirstName = "Restaurante", LastName = "Local", Email = "mesa.anonima@restaurant.com", Phone = "0000000000", PointsBalance = 0, CreatedAt = DateTime.UtcNow },
            new { Id = 2, FirstName = "Santiago", LastName = "Bernal", Email = "santiago.bernal@example.com", Phone = "3101234567", PointsBalance = 1240, CreatedAt = DateTime.UtcNow },
            new { Id = 3, FirstName = "Cliente", LastName = "Premium", Email = "cliente.vip@example.com", Phone = "3209876543", PointsBalance = 85, CreatedAt = DateTime.UtcNow }
        );

        modelBuilder.Entity<Table>(entity =>
        {
            entity.HasKey(t => t.Id);
            entity.Property(t => t.Name).HasMaxLength(100);
        });

        // Seed 12 Mesas (Restaurant POS demo)
        modelBuilder.Entity<Table>().HasData(
            new { Id = 1, Number = 1, Name = "Terraza 1", Status = TableStatus.Available },
            new { Id = 2, Number = 2, Name = "Terraza 2", Status = TableStatus.Available },
            new { Id = 3, Number = 3, Name = "Salón A-1", Status = TableStatus.Available },
            new { Id = 4, Number = 4, Name = "Salón A-2", Status = TableStatus.Available },
            new { Id = 5, Number = 5, Name = "Salón Principal", Status = TableStatus.Available },
            new { Id = 6, Number = 6, Name = "Bar Barra", Status = TableStatus.Available },
            new { Id = 7, Number = 7, Name = "VIP Gold", Status = TableStatus.Available },
            new { Id = 8, Number = 8, Name = "Ventanal 1", Status = TableStatus.Available },
            new { Id = 9, Number = 9, Name = "Ventanal 2", Status = TableStatus.Available },
            new { Id = 10, Number = 10, Name = "Patio Trasero", Status = TableStatus.Available },
            new { Id = 11, Number = 11, Name = "Mesa Familiar", Status = TableStatus.Available },
            new { Id = 12, Number = 12, Name = "Chef Table", Status = TableStatus.Available }
        );

        // Seed 20 Productos (Catálogo inicial)
        modelBuilder.Entity<Product>().HasData(
            // Entradas
            new { Id = 1, Name = "Nachos Supremos", UnitPrice = 18000m, Stock = 50, Category = "Entradas", CreatedAt = DateTime.UtcNow },
            new { Id = 2, Name = "Alitas BBQ (10 unidades)", UnitPrice = 28000m, Stock = 40, Category = "Entradas", CreatedAt = DateTime.UtcNow },
            new { Id = 3, Name = "Papas Fritas Grandes", UnitPrice = 12000m, Stock = 100, Category = "Entradas", CreatedAt = DateTime.UtcNow },
            new { Id = 4, Name = "Palitos de Mozzarella", UnitPrice = 16000m, Stock = 30, Category = "Entradas", CreatedAt = DateTime.UtcNow },
            new { Id = 5, Name = "Bruschetta Napolitana", UnitPrice = 14500m, Stock = 25, Category = "Entradas", CreatedAt = DateTime.UtcNow },

            // Platos Fuertes
            new { Id = 6, Name = "Hamburguesa Angus", UnitPrice = 35000m, Stock = 60, Category = "Fuertes", CreatedAt = DateTime.UtcNow },
            new { Id = 7, Name = "Pizza Pepperoni (Mediana)", UnitPrice = 45000m, Stock = 35, Category = "Fuertes", CreatedAt = DateTime.UtcNow },
            new { Id = 8, Name = "Pasta Carbonara", UnitPrice = 32000m, Stock = 30, Category = "Fuertes", CreatedAt = DateTime.UtcNow },
            new { Id = 9, Name = "Ribeye Steak (300g)", UnitPrice = 68000m, Stock = 20, Category = "Fuertes", CreatedAt = DateTime.UtcNow },
            new { Id = 10, Name = "Ensalada César con Pollo", UnitPrice = 28000m, Stock = 45, Category = "Fuertes", CreatedAt = DateTime.UtcNow },
            new { Id = 11, Name = "Tacos de Al Pastor (3 unidades)", UnitPrice = 24000m, Stock = 80, Category = "Fuertes", CreatedAt = DateTime.UtcNow },
            new { Id = 12, Name = "Sándwich de Pollo Crispy", UnitPrice = 26500m, Stock = 55, Category = "Fuertes", CreatedAt = DateTime.UtcNow },

            // Bebidas
            new { Id = 13, Name = "Coca-Cola Original 600ml", UnitPrice = 4500m, Stock = 120, Category = "Bebidas", CreatedAt = DateTime.UtcNow },
            new { Id = 14, Name = "Jugo de Naranja Natural", UnitPrice = 7500m, Stock = 40, Category = "Bebidas", CreatedAt = DateTime.UtcNow },
            new { Id = 15, Name = "Cerveza Artesanal (Lager)", UnitPrice = 14000m, Stock = 90, Category = "Bebidas", CreatedAt = DateTime.UtcNow },
            new { Id = 16, Name = "Limonada de Coco", UnitPrice = 9000m, Stock = 35, Category = "Bebidas", CreatedAt = DateTime.UtcNow },
            new { Id = 17, Name = "Café Americano", UnitPrice = 4000m, Stock = 200, Category = "Bebidas", CreatedAt = DateTime.UtcNow },

            // Postres
            new { Id = 18, Name = "Brownie con Helado", UnitPrice = 15000m, Stock = 25, Category = "Postres", CreatedAt = DateTime.UtcNow },
            new { Id = 19, Name = "Cheesecake de Frutos Rojos", UnitPrice = 18500m, Stock = 20, Category = "Postres", CreatedAt = DateTime.UtcNow },
            new { Id = 20, Name = "Flan de la Casa", UnitPrice = 12000m, Stock = 30, Category = "Postres", CreatedAt = DateTime.UtcNow }
        );
    }
}