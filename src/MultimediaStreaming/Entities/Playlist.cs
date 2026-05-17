using System.ComponentModel.DataAnnotations;

namespace MultimediaStreaming.Entities;

public class Playlist
{
    public int ID { get; set; }

    [Required]
    [MaxLength(100)]
    public string Nome { get; set; } = string.Empty;

    public int UsuarioID { get; set; }
    public Usuario Usuario { get; set; } = null!;

    public List<ItemPlaylist> Itens { get; set; } = new();
}
