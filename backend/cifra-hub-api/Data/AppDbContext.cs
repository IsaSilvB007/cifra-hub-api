using CifraHub.Api.Enums;
using CifraHub.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace CifraHub.Api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    // Adicione os DbSet<...> aqui conforme formos criar os Models
    public DbSet<Categoria> Categorias { get; set; }
    public DbSet<Conta> Contas { get; set; }
    public DbSet<Transacao> Transacoes { get; set; }
    public DbSet<Usuario> Usuarios { get; set; }
    public DbSet<Familia> Familias { get; set; }
    public DbSet<Despesa> Despesas { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Conta>()
            .Property(c => c.SaldoInicial)
            .HasPrecision(18, 2);

        modelBuilder.Entity<Transacao>()
            .Property(t => t.Valor)
            .HasPrecision(18, 2);

        modelBuilder.Entity<Usuario>()
            .HasIndex(u => u.Email)
            .IsUnique();

        modelBuilder.Entity<Conta>()
            .HasOne(c => c.Usuario)
            .WithMany(u => u.Contas)
            .HasForeignKey(c => c.UserId);

        modelBuilder.Entity<Transacao>()
            .HasOne(t => t.Usuario)
            .WithMany(u => u.Transacoes)
            .HasForeignKey(t => t.UserId);

        modelBuilder.Entity<Categoria>()
            .HasOne(c => c.Usuario)
            .WithMany(u => u.Categorias)
            .HasForeignKey(c => c.UserId);

        modelBuilder.Entity<Transacao>()
            .HasOne(t => t.Conta)
            .WithMany(c => c.Transacoes)
            .HasForeignKey(t => t.ContaId);

        modelBuilder.Entity<Transacao>()
            .HasOne(t => t.Categoria)
            .WithMany(cat => cat.Transacoes)
            .HasForeignKey(t => t.CategoriaId);

        modelBuilder.Entity<Familia>()
            .HasIndex(f => f.CodigoConvite)
            .IsUnique();

        modelBuilder.Entity<Usuario>()
            .HasOne(u => u.Familia)
            .WithMany(f => f.Membros)
            .HasForeignKey(u => u.FamiliaId)
            .OnDelete(DeleteBehavior.SetNull);

        modelBuilder.Entity<Despesa>()
            .Property(d => d.Valor)
            .HasPrecision(18, 2);

        modelBuilder.Entity<Despesa>()
            .Property(d => d.Tipo)
            .HasDefaultValue(TipoCategoria.Despesa);

        modelBuilder.Entity<Despesa>()
            .HasOne(d => d.Usuario)
            .WithMany()
            .HasForeignKey(d => d.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Despesa>()
            .HasOne(d => d.Familia)
            .WithMany()
            .HasForeignKey(d => d.FamiliaId)
            .OnDelete(DeleteBehavior.SetNull);

        modelBuilder.Entity<Despesa>()
            .HasOne(d => d.Categoria)
            .WithMany()
            .HasForeignKey(d => d.CategoriaId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Despesa>()
            .HasOne(d => d.Conta)
            .WithMany()
            .HasForeignKey(d => d.ContaId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}