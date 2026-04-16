using Microsoft.EntityFrameworkCore;
using BaseDados.Api.Models;
using System.Collections.Generic;

namespace BaseDados.Api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
    : base(options) { }

    public DbSet<User> Users => Set<User>();
    public DbSet<CartaoFisico> CartoesFisicos { get; set; }
    public DbSet<CartaoVirtual> CartoesVirtuais { get; set; }
   

    public DbSet<Movimento> Movimentos { get; set; }
    public DbSet<PreferenciasBLE> PreferenciasBLE { get; set; }

    public DbSet<EventoBLE> EventosBLE { get; set; }

    public DbSet<DispositivoBLE> DispositivosBLE => Set<DispositivoBLE>();
    public DbSet<Historico> Historicos => Set<Historico>();

    public DbSet<Documento> Documentos => Set<Documento>();
public DbSet<TokenHabilitacao> TokensHabilitacao => Set<TokenHabilitacao>();
 protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // User → Cartão Físico (1 : 1)
        modelBuilder.Entity<User>()
            .HasOne(u => u.CartaoFisico)
            .WithOne(c => c.User)
            .HasForeignKey<CartaoFisico>(c => c.UserId);

        // Cartão Físico → Cartões Virtuais (1 : N)
        modelBuilder.Entity<CartaoFisico>()
            .HasMany(c => c.CartoesVirtuais)
            .WithOne(v => v.CartaoFisico)
            .HasForeignKey(v => v.CartaoFisicoId);

        // Cartão Virtual → Movimentos (1 : N)
        modelBuilder.Entity<CartaoVirtual>()
            .HasMany(v => v.Movimentos)
            .WithOne(m => m.CartaoVirtual)
            .HasForeignKey(m => m.CartaoVirtualId);

        modelBuilder.Entity<Documento>()
        .HasOne(d => d.User)
        .WithMany(u => u.Documentos)
        .HasForeignKey(d => d.UserId);

        modelBuilder.Entity<TokenHabilitacao>()
        .HasOne(t => t.User)
        .WithMany(u => u.TokensHabilitacao)
        .HasForeignKey(t => t.UserId);
    }
}