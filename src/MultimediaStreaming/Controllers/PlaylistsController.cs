using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MultimediaStreaming.Data;
using MultimediaStreaming.DTOs;
using MultimediaStreaming.Entities;
using MultimediaStreaming.Repositories;

namespace MultimediaStreaming.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class PlaylistsController : ControllerBase
{
    private readonly IPlaylistRepository _repository;
    private readonly AppDbContext _context;

    public PlaylistsController(IPlaylistRepository repository, AppDbContext context)
    {
        _repository = repository;
        _context    = context;
    }

    /// <summary>Retorna todas as playlists com seus conteúdos e usuário.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<Playlist>), StatusCodes.Status200OK)]
    public ActionResult<IEnumerable<Playlist>> GetAll()
    {
        return Ok(_repository.GetAllPlaylists());
    }

    /// <summary>Retorna uma playlist pelo ID.</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(Playlist), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult<Playlist> GetById(int id)
    {
        var playlist = _repository.GetPlaylistByID(id);
        return playlist is null ? NotFound() : Ok(playlist);
    }

    /// <summary>Cria uma nova playlist.</summary>
    [HttpPost]
    [ProducesResponseType(typeof(Playlist), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public ActionResult<Playlist> Create([FromBody] PlaylistRequest request)
    {
        var playlist = new Playlist
        {
            Nome      = request.Nome,
            UsuarioID = request.UsuarioID
        };

        _repository.AddPlaylist(playlist);

        return CreatedAtAction(nameof(GetById), new { id = playlist.ID }, playlist);
    }

    /// <summary>Atualiza os dados de uma playlist existente.</summary>
    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult Update(int id, [FromBody] PlaylistRequest request)
    {
        var playlist = _repository.GetPlaylistByID(id);
        if (playlist is null) return NotFound();

        playlist.Nome      = request.Nome;
        playlist.UsuarioID = request.UsuarioID;

        _repository.UpdatePlaylist(playlist);
        return NoContent();
    }

    /// <summary>Remove uma playlist pelo ID.</summary>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult Delete(int id)
    {
        var playlist = _repository.GetPlaylistByID(id);
        if (playlist is null) return NotFound();

        _repository.DeletePlaylist(id);
        return NoContent();
    }

    /// <summary>Adiciona um conteúdo à playlist.</summary>
    [HttpPost("{id:int}/conteudos")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public IActionResult AddConteudo(int id, [FromBody] AddConteudoRequest request)
    {
        var playlist = _context.Playlists.Find(id);
        if (playlist is null) return NotFound(new { Message = "Playlist não encontrada." });

        var conteudo = _context.Conteudos.Find(request.ConteudoID);
        if (conteudo is null) return NotFound(new { Message = "Conteúdo não encontrado." });

        var jaExiste = _context.ItensPlaylist
            .Any(ip => ip.PlaylistID == id && ip.ConteudoID == request.ConteudoID);

        if (jaExiste) return Conflict(new { Message = "Conteúdo já está na playlist." });

        _context.ItensPlaylist.Add(new ItemPlaylist
        {
            PlaylistID  = id,
            ConteudoID  = request.ConteudoID
        });
        _context.SaveChanges();

        return NoContent();
    }

    /// <summary>Remove um conteúdo da playlist.</summary>
    [HttpDelete("{id:int}/conteudos/{conteudoId:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult RemoveConteudo(int id, int conteudoId)
    {
        var item = _context.ItensPlaylist
            .FirstOrDefault(ip => ip.PlaylistID == id && ip.ConteudoID == conteudoId);

        if (item is null) return NotFound();

        _context.ItensPlaylist.Remove(item);
        _context.SaveChanges();

        return NoContent();
    }
}
