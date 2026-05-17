using Microsoft.EntityFrameworkCore;
using MultimediaStreaming.Entities;

namespace MultimediaStreaming.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Usuario> Usuarios => Set<Usuario>();
    public DbSet<Playlist> Playlists => Set<Playlist>();
    public DbSet<Conteudo> Conteudos => Set<Conteudo>();
    public DbSet<Criador> Criadores => Set<Criador>();
    public DbSet<ItemPlaylist> ItensPlaylist => Set<ItemPlaylist>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Chave composta da tabela associativa ItemPlaylist
        modelBuilder.Entity<ItemPlaylist>()
            .HasKey(ip => new { ip.PlaylistID, ip.ConteudoID });

        modelBuilder.Entity<ItemPlaylist>()
            .HasOne(ip => ip.Playlist)
            .WithMany(p => p.Itens)
            .HasForeignKey(ip => ip.PlaylistID)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<ItemPlaylist>()
            .HasOne(ip => ip.Conteudo)
            .WithMany(c => c.Playlists)
            .HasForeignKey(ip => ip.ConteudoID)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Conteudo>()
            .HasOne(c => c.Criador)
            .WithMany(cr => cr.Conteudos)
            .HasForeignKey(c => c.CriadorID)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Playlist>()
            .HasOne(p => p.Usuario)
            .WithMany(u => u.Playlists)
            .HasForeignKey(p => p.UsuarioID)
            .OnDelete(DeleteBehavior.Cascade);

        base.OnModelCreating(modelBuilder);
    }
}
