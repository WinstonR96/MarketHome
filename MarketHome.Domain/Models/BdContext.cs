using MarketHome.TransversalInfraestructure;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace MarketHome.Domain.Models;

public partial class BdContext : DbContext
{
    private string connectionString { get; set; }

   public BdContext(DbContextOptions<BdContext> options, IOptions<AppConfigAPI> config)
        : base(options)
    {
        connectionString = config.Value.DB.dbConnection;
    }

    public virtual DbSet<Auth> Auths { get; set; }

    public virtual DbSet<Category> Categories { get; set; }

    public virtual DbSet<LogMarket> LogMarkets { get; set; }

    public virtual DbSet<Product> Products { get; set; }

    public virtual DbSet<User> Users { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlServer(connectionString);
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Auth>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Auth__3214EC070937824A");

            entity.ToTable("Auth");

            entity.Property(e => e.Pass).IsUnicode(false);
            entity.Property(e => e.State).HasDefaultValue(true);
            entity.Property(e => e.Username)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Category>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Category__3214EC0742DBD97C");

            entity.ToTable("Category");

            entity.Property(e => e.Description).IsUnicode(false);
            entity.Property(e => e.Name)
                .HasMaxLength(25)
                .IsUnicode(false);
            entity.Property(e => e.State).HasDefaultValue(true);
        });

        modelBuilder.Entity<UnidadMedida>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__UnidadMedida__3214EC0742DBD97C");

            entity.ToTable("UnidadMedida");
            
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.State).HasDefaultValue(true);
        });

        modelBuilder.Entity<LogMarket>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__LogMarke__3214EC07C90C923F");

            entity.ToTable("LogMarket");

            entity.Property(e => e.IdProduct).HasColumnName("Id_Product");
            entity.Property(e => e.Month)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.Year)
                .HasMaxLength(4)
                .IsUnicode(false);
            entity.Property(e => e.Quincena)
                .HasMaxLength(1)
                .IsUnicode(false);
            entity.Property(e => e.Description).IsUnicode(false);
            entity.Property(e => e.State).HasDefaultValue(true);

            entity.HasOne(d => d.IdProductNavigation).WithMany(p => p.LogMarkets)
                .HasForeignKey(d => d.IdProduct)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_logMarketProduct");
        });

        modelBuilder.Entity<Product>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Product__3214EC07508093B1");

            entity.ToTable("Product");

            entity.Property(e => e.Description).IsUnicode(false);
            entity.Property(e => e.IdCategory).HasColumnName("Id_Category");
            entity.Property(e => e.Id_UnidadMedida).HasColumnName("Id_UnidadMedida");
            entity.Property(e => e.Name)
                .HasMaxLength(25)
                .IsUnicode(false);
            entity.Property(e => e.State).HasDefaultValue(true);
            entity.Property(e => e.UrlImage).IsUnicode(false);

            entity.HasOne(d => d.IdCategoryNavigation).WithMany(p => p.Products)
                .HasForeignKey(d => d.IdCategory)
                .HasConstraintName("FK_productCategory");

            entity.HasOne(d => d.IdUnidadMedidaNavigation).WithMany(p => p.Products)
                .HasForeignKey(d => d.Id_UnidadMedida)
                .HasConstraintName("FK_productoUnidadMedida");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Users__3214EC071BBF7259");

            entity.Property(e => e.IdAuth).HasColumnName("Id_Auth");
            entity.Property(e => e.Identification)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.LastName)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.State).HasDefaultValue(true);

            entity.HasOne(d => d.IdAuthNavigation).WithMany(p => p.Users)
                .HasForeignKey(d => d.IdAuth)
                .HasConstraintName("FK_userAuth");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
