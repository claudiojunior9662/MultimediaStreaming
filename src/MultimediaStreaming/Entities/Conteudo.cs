using System.ComponentModel.DataAnnotations;

namespace MultimediaStreaming.Entities;

public class Conteudo
{
    public int ID { get; set; }

    [Required]
    [MaxLength(200)]
    public string Titulo { get; set; } = string.Empty;

    /// <summary>Vídeo, Música, Podcast</summary>
    [Required]
    [MaxLength(50)]
    public string Tipo { get; set; } = string.Empty;

    public int CriadorID { get; set; }
    public Criador Criador { get; set; } = null!;

    public List<ItemPlaylist> Playlists { get; set; } = new();
}
