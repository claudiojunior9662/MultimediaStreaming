namespace MultimediaStreaming.Entities;

/// <summary>Tabela associativa entre Playlist e Conteudo (n-para-n).</summary>
public class ItemPlaylist
{
    public int PlaylistID { get; set; }
    public Playlist Playlist { get; set; } = null!;

    public int ConteudoID { get; set; }
    public Conteudo Conteudo { get; set; } = null!;
}
