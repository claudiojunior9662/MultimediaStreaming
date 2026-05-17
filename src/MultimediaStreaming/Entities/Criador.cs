using System.ComponentModel.DataAnnotations;

namespace MultimediaStreaming.Entities;

public class Criador
{
    public int ID { get; set; }

    [Required]
    [MaxLength(100)]
    public string Nome { get; set; } = string.Empty;

    public List<Conteudo> Conteudos { get; set; } = new();
}
