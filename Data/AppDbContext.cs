using EstacaoMovelClaro.Models;
using Microsoft.EntityFrameworkCore;

namespace EstacaoMovelClaro.Data;

/// <summary>
/// Contexto do EF Core: configura entidades e relacionamentos.
/// </summary>
public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Cidade> Cidades => Set<Cidade>();
    public DbSet<EstacaoEntrega> EstacoesEntrega => Set<EstacaoEntrega>();
    public DbSet<InstanciaAcesso> InstanciasAcesso => Set<InstanciaAcesso>();
    public DbSet<InterfacePorta> InterfacesPorta => Set<InterfacePorta>();
    public DbSet<Cliente> Clientes => Set<Cliente>();
    public DbSet<EstacaoCliente> EstacoesCliente => Set<EstacaoCliente>();
    public DbSet<Designacao> Designacoes => Set<Designacao>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Cidade
        modelBuilder.Entity<Cidade>(entity =>
        {
            entity.Property(e => e.Codigo).HasMaxLength(4).IsRequired();
            entity.Property(e => e.Nome).IsRequired();
        });

        // EstacaoEntrega -> Cidade (N:1)
        modelBuilder.Entity<EstacaoEntrega>(entity =>
        {
            entity.Property(e => e.Nome).IsRequired();
            entity.HasOne(e => e.Cidade)
                .WithMany(c => c.EstacoesEntrega)
                .HasForeignKey(e => e.CidadeId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // InstanciaAcesso -> EstacaoEntrega (N:1)
        modelBuilder.Entity<InstanciaAcesso>(entity =>
        {
            entity.Property(e => e.Caminho).IsRequired();
            entity.Property(e => e.Banda).HasPrecision(18, 2);
            entity.HasOne(i => i.EstacaoEntrega)
                .WithMany(e => e.InstanciasAcesso)
                .HasForeignKey(i => i.EstacaoEntregaId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // InterfacePorta -> InstanciaAcesso (N:1)
        modelBuilder.Entity<InterfacePorta>(entity =>
        {
            entity.Property(e => e.Porta).IsRequired();
            entity.Property(e => e.Posicao).IsRequired();
            entity.Property(e => e.PosZte);
            entity.Property(e => e.Ip).IsRequired();
            entity.HasOne(i => i.InstanciaAcesso)
                .WithMany(a => a.InterfacesPorta)
                .HasForeignKey(i => i.InstanciaAcessoId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // Cliente
        modelBuilder.Entity<Cliente>(entity =>
        {
            entity.Property(e => e.Nome).IsRequired();
        });

        // EstacaoCliente -> Cliente (N:1)
        modelBuilder.Entity<EstacaoCliente>(entity =>
        {
            entity.Property(e => e.Codigo).IsRequired();
            entity.HasOne(e => e.Cliente)
                .WithMany(c => c.EstacoesCliente)
                .HasForeignKey(e => e.ClienteId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // Designacao -> InterfacePorta/Cliente/EstacaoCliente (N:1)
        modelBuilder.Entity<Designacao>(entity =>
        {
            entity.Property(e => e.Data).HasColumnType("date");
            entity.Property(e => e.Vel).HasPrecision(18, 2);
            entity.Property(e => e.Oswf);
            entity.Property(e => e.Cir);
            entity.Property(e => e.DesignacaoTexto)
                .HasColumnName("Designacao");

            entity.HasOne(d => d.InterfacePorta)
                .WithMany(i => i.Designacoes)
                .HasForeignKey(d => d.InterfacePortaId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(d => d.Cliente)
                .WithMany(c => c.Designacoes)
                .HasForeignKey(d => d.ClienteId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(d => d.EstacaoCliente)
                .WithMany(e => e.Designacoes)
                .HasForeignKey(d => d.EstacaoClienteId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}



