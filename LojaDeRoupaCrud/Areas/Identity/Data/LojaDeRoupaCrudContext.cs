using LojaDeRoupaCrud.Areas.Identity.Data;
using LojaDeRoupaCrud.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LojaDeRoupaCrud.Areas.Identity.Data;

public class LojaDeRoupaCrudContext : IdentityDbContext<Usuario>
{
    public LojaDeRoupaCrudContext(DbContextOptions<LojaDeRoupaCrudContext> options)
        : base(options)
    {
    }

    public DbSet<Cliente> Clientes {  get; set; }

   public DbSet<Funcionarios> Funcionarios { get; set; }


   public DbSet<Venda> Vendas { get; set; }

   public DbSet<Produtos> Produtos { get; set; }

   public DbSet<Marca> Marcas { get; set; }

   

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<Produtos>()
            .HasOne(p => p.Marca)
            .WithMany(m => m.Produtos)
            .HasForeignKey(p => p.MarcaId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

public class ConfigUser : IEntityTypeConfiguration<Usuario>
{
    public void Configure(EntityTypeBuilder<Usuario> builder)
    {
        builder.Property(x => x.Nome).HasMaxLength(150);
        builder.Property(x => x.Sobrenome).HasMaxLength(150);
    }
}
