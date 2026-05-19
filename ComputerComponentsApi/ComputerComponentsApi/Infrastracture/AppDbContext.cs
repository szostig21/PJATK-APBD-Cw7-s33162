using ComputerComponentsApi.Models;
using Microsoft.EntityFrameworkCore;

namespace ComputerComponentsApi.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Pc> Pcs => Set<Pc>();

    public DbSet<Component> Components => Set<Component>();

    public DbSet<PcComponent> PcComponents => Set<PcComponent>();

    public DbSet<ComponentType> ComponentTypes => Set<ComponentType>();

    public DbSet<ComponentManufacturer> ComponentManufacturers => Set<ComponentManufacturer>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        ConfigurePc(modelBuilder);
        ConfigureComponentManufacturer(modelBuilder);
        ConfigureComponentType(modelBuilder);
        ConfigureComponent(modelBuilder);
        ConfigurePcComponent(modelBuilder);

        SeedData(modelBuilder);
    }

    private static void ConfigurePc(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Pc>(entity =>
        {
            entity.ToTable("PCs");

            entity.HasKey(pc => pc.Id);

            entity.Property(pc => pc.Id)
                .ValueGeneratedOnAdd();

            entity.Property(pc => pc.Name)
                .HasColumnName("Name")
                .HasColumnType("nvarchar(50)")
                .HasMaxLength(50)
                .IsRequired();

            entity.Property(pc => pc.Weight)
                .HasColumnName("Weight")
                .HasColumnType("float")
                .IsRequired();

            entity.Property(pc => pc.Warranty)
                .HasColumnName("Warranty")
                .HasColumnType("int")
                .IsRequired();

            entity.Property(pc => pc.CreatedAt)
                .HasColumnName("CreatedAt")
                .HasColumnType("datetime")
                .IsRequired();

            entity.Property(pc => pc.Stock)
                .HasColumnName("Stock")
                .HasColumnType("int")
                .IsRequired();
        });
    }

    private static void ConfigureComponentManufacturer(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ComponentManufacturer>(entity =>
        {
            entity.ToTable("ComponentManufacturers");

            entity.HasKey(manufacturer => manufacturer.Id);

            entity.Property(manufacturer => manufacturer.Id)
                .ValueGeneratedOnAdd();

            entity.Property(manufacturer => manufacturer.Abbreviation)
                .HasColumnName("Abbreviation")
                .HasColumnType("nvarchar(30)")
                .HasMaxLength(30)
                .IsRequired();

            entity.Property(manufacturer => manufacturer.FullName)
                .HasColumnName("FullName")
                .HasColumnType("nvarchar(300)")
                .HasMaxLength(300)
                .IsRequired();

            entity.Property(manufacturer => manufacturer.FoundationDate)
                .HasColumnName("FoundationDate")
                .HasColumnType("date")
                .IsRequired();
        });
    }

    private static void ConfigureComponentType(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ComponentType>(entity =>
        {
            entity.ToTable("ComponentTypes");

            entity.HasKey(type => type.Id);

            entity.Property(type => type.Id)
                .ValueGeneratedOnAdd();

            entity.Property(type => type.Abbreviation)
                .HasColumnName("Abbreviation")
                .HasColumnType("nvarchar(30)")
                .HasMaxLength(30)
                .IsRequired();

            entity.Property(type => type.Name)
                .HasColumnName("Name")
                .HasColumnType("nvarchar(150)")
                .HasMaxLength(150)
                .IsRequired();
        });
    }

    private static void ConfigureComponent(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Component>(entity =>
        {
            entity.ToTable("Components");

            entity.HasKey(component => component.Code);

            entity.Property(component => component.Code)
                .HasColumnName("Code")
                .HasColumnType("char(10)")
                .HasMaxLength(10)
                .IsFixedLength()
                .IsRequired();

            entity.Property(component => component.Name)
                .HasColumnName("Name")
                .HasColumnType("nvarchar(30)")
                .HasMaxLength(30)
                .IsRequired();

            entity.Property(component => component.Description)
                .HasColumnName("Description")
                .HasColumnType("nvarchar(300)")
                .HasMaxLength(300)
                .IsRequired();

            entity.Property(component => component.ComponentManufacturerId)
                .HasColumnName("ComponentManufacturerId")
                .HasColumnType("int")
                .IsRequired();

            entity.Property(component => component.ComponentTypeId)
                .HasColumnName("ComponentTypeId")
                .HasColumnType("int")
                .IsRequired();

            entity.HasOne(component => component.Manufacturer)
                .WithMany(manufacturer => manufacturer.Components)
                .HasForeignKey(component => component.ComponentManufacturerId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(component => component.Type)
                .WithMany(type => type.Components)
                .HasForeignKey(component => component.ComponentTypeId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }

    private static void ConfigurePcComponent(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<PcComponent>(entity =>
        {
            entity.ToTable("PCComponents");

            entity.HasKey(pcComponent => new
            {
                pcComponent.PcId,
                pcComponent.ComponentCode
            });

            entity.Property(pcComponent => pcComponent.PcId)
                .HasColumnName("PCId")
                .HasColumnType("int")
                .IsRequired();

            entity.Property(pcComponent => pcComponent.ComponentCode)
                .HasColumnName("ComponentCode")
                .HasColumnType("char(10)")
                .HasMaxLength(10)
                .IsFixedLength()
                .IsRequired();

            entity.Property(pcComponent => pcComponent.Amount)
                .HasColumnName("Amount")
                .HasColumnType("int")
                .IsRequired();

            entity.HasOne(pcComponent => pcComponent.Pc)
                .WithMany(pc => pc.PcComponents)
                .HasForeignKey(pcComponent => pcComponent.PcId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(pcComponent => pcComponent.Component)
                .WithMany(component => component.PcComponents)
                .HasForeignKey(pcComponent => pcComponent.ComponentCode)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }

    private static void SeedData(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ComponentManufacturer>().HasData(
            new ComponentManufacturer
            {
                Id = 1,
                Abbreviation = "AMD",
                FullName = "Advanced Micro Devices",
                FoundationDate = new DateTime(1969, 5, 1)
            },
            new ComponentManufacturer
            {
                Id = 2,
                Abbreviation = "NV",
                FullName = "NVIDIA Corporation",
                FoundationDate = new DateTime(1993, 4, 5)
            },
            new ComponentManufacturer
            {
                Id = 3,
                Abbreviation = "COR",
                FullName = "Corsair Gaming Inc.",
                FoundationDate = new DateTime(1994, 1, 1)
            }
        );

        modelBuilder.Entity<ComponentType>().HasData(
            new ComponentType
            {
                Id = 1,
                Abbreviation = "CPU",
                Name = "Processor"
            },
            new ComponentType
            {
                Id = 2,
                Abbreviation = "GPU",
                Name = "Graphics Card"
            },
            new ComponentType
            {
                Id = 3,
                Abbreviation = "RAM",
                Name = "Memory"
            }
        );

        modelBuilder.Entity<Component>().HasData(
            new Component
            {
                Code = "CPU0000001",
                Name = "Ryzen 7 7800X3D",
                Description = "8-core gaming processor",
                ComponentManufacturerId = 1,
                ComponentTypeId = 1
            },
            new Component
            {
                Code = "GPU0000001",
                Name = "RTX 4080 Super",
                Description = "High-end gaming graphics card",
                ComponentManufacturerId = 2,
                ComponentTypeId = 2
            },
            new Component
            {
                Code = "RAM0000001",
                Name = "Corsair Vengeance DDR5 16GB",
                Description = "DDR5 RAM module 16GB",
                ComponentManufacturerId = 3,
                ComponentTypeId = 3
            }
        );

        modelBuilder.Entity<Pc>().HasData(
            new Pc
            {
                Id = 1,
                Name = "Gaming Beast X",
                Weight = 12.5,
                Warranty = 36,
                CreatedAt = new DateTime(2026, 5, 8, 9, 0, 0),
                Stock = 5
            },
            new Pc
            {
                Id = 2,
                Name = "Office Mini Pro",
                Weight = 4.2,
                Warranty = 24,
                CreatedAt = new DateTime(2026, 4, 15, 13, 30, 0),
                Stock = 12
            },
            new Pc
            {
                Id = 3,
                Name = "Creator Station",
                Weight = 9.8,
                Warranty = 36,
                CreatedAt = new DateTime(2026, 3, 20, 10, 15, 0),
                Stock = 3
            }
        );

        modelBuilder.Entity<PcComponent>().HasData(
            new PcComponent
            {
                PcId = 1,
                ComponentCode = "CPU0000001",
                Amount = 1
            },
            new PcComponent
            {
                PcId = 1,
                ComponentCode = "GPU0000001",
                Amount = 1
            },
            new PcComponent
            {
                PcId = 1,
                ComponentCode = "RAM0000001",
                Amount = 2
            },
            new PcComponent
            {
                PcId = 2,
                ComponentCode = "CPU0000001",
                Amount = 1
            },
            new PcComponent
            {
                PcId = 2,
                ComponentCode = "RAM0000001",
                Amount = 1
            },
            new PcComponent
            {
                PcId = 3,
                ComponentCode = "CPU0000001",
                Amount = 1
            },
            new PcComponent
            {
                PcId = 3,
                ComponentCode = "GPU0000001",
                Amount = 1
            },
            new PcComponent
            {
                PcId = 3,
                ComponentCode = "RAM0000001",
                Amount = 4
            }
        );
    }
}