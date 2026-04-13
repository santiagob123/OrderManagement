using Microsoft.EntityFrameworkCore;
using OrderManagement.Domain.Common;
using OrderManagement.Domain.Entities;
using MediatR;

namespace OrderManagement.Infrastructure.Persistence;

public class ApplicationDbContext : DbContext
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

    protected override void OnModelCreating(Microsoft.EntityFrameworkCore.ModelBuilder modelBuilder)
    {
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
        });

        // Seed Default Customers
        modelBuilder.Entity<Customer>().HasData(
            new { Id = 1, FirstName = "Restaurante", LastName = "Local", Email = "mesa.anonima@restaurant.com", CreatedAt = DateTime.UtcNow },
            new { Id = 2, FirstName = "Cliente", LastName = "Frecuente", Email = "cliente.vip@example.com", CreatedAt = DateTime.UtcNow }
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
    }
}