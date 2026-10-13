using Microsoft.EntityFrameworkCore;
public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base (options){}

    public DbSet<Product> Products { get; set; }

    public DbSet<Customer> Customers { get; set; }

    public DbSet<Notification> Notifications { get; set; }

    public DbSet<UserNotification> UserNotifications { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionbuilder)
    {
        optionbuilder.UseSqlite("Data Source=Banco.sqlite");
        base.OnConfiguring(optionbuilder);
    }

    /*protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<Category>().ToTable("Categorias");
        builder.Entity<Category>().HasKey(p => p.Id);
        builder.Entity<Category>().Property(p => p.Name)
                                  .IsRequired()
                                  .HasMaxLength(20);
        builder.Entity<Category>().HasMany(p => p.Products)
                                  .WithOne(p => p.Category)
                                  .HasForeignKey(p => p.Category.Id);
        
        //Propiedades da tabela de Produtos
        builder.Entity<Product>().ToTable("Produtos");
        builder.Entity<Product>().HasKey(p => p.Id);
        builder.Entity<Product>().Property(p => p.Id)
                                 .IsRequired()
                                 .ValueGeneratedOnAdd();
        builder.Entity<Product>().Property(p => p.Name)
                                .IsRequired()
                                .HasMaxLength(30);

        // Tabela de Customer

        builder.Entity<Customer>().ToTable("Usuario");
        builder.Entity<Customer>().HasKey(p => p.Id);
        builder.Entity<Customer>().Property(p => p.PasswordHash)    
                                  .IsRequired()
                                  .HasMaxLength(12);
        builder.Entity<Customer>().Property(p => p.FullName)
                                  .IsRequired()
                                  .HasMaxLength(30);

                                  
        builder.Entity<Notification>().ToTable("Usuario");
        builder.Entity<Notification>().HasKey(p => p.Id);
        builder.Entity<Notification>().Property(p => p.Title)    
                                  .IsRequired()
                                  .HasMaxLength(12);
        builder.Entity<Notification>().Property(p => p.Message)
                                  .IsRequired()
                                  .HasMaxLength(100);
    }*/
}