using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MultimediaStreaming.Data;
using MultimediaStreaming.DTOs;
using MultimediaStreaming.Entities;

namespace MultimediaStreaming.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ConteudosController : ControllerBase
{
    private readonly AppDbContext _context;

    public ConteudosController(AppDbContext context)
    {
        _context = context;
    }

    /// <summary>Retorna todos os conteúdos com seu criador.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<Conteudo>), StatusCodes.Status200OK)]
    public ActionResult<IEnumerable<Conteudo>> GetAll()
    {
        return Ok(_context.Conteudos.Include(c => c.Criador).AsNoTracking().ToList());
    }

    /// <summary>Retorna um conteúdo pelo ID.</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(Conteudo), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult<Conteudo> GetById(int id)
    {
        var conteudo = _context.Conteudos
            .Include(c => c.Criador)
            .AsNoTracking()
            .FirstOrDefault(c => c.ID == id);

        return conteudo is null ? NotFound() : Ok(conteudo);
    }

    /// <summary>Cria um novo conteúdo. Tipo: Vídeo, Música ou Podcast.</summary>
    [HttpPost]
    [ProducesResponseType(typeof(Conteudo), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public ActionResult<Conteudo> Create([FromBody] ConteudoRequest request)
    {
        var conteudo = new Conteudo
        {
            Titulo    = request.Titulo,
            Tipo      = request.Tipo,
            CriadorID = request.CriadorID
        };

        _context.Conteudos.Add(conteudo);
        _context.SaveChanges();

        return CreatedAtAction(nameof(GetById), new { id = conteudo.ID }, conteudo);
    }

    /// <summary>Atualiza um conteúdo existente.</summary>
    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult Update(int id, [FromBody] ConteudoRequest request)
    {
        var conteudo = _context.Conteudos.Find(id);
        if (conteudo is null) return NotFound();

        conteudo.Titulo    = request.Titulo;
        conteudo.Tipo      = request.Tipo;
        conteudo.CriadorID = request.CriadorID;
        _context.SaveChanges();

        return NoContent();
    }

    /// <summary>Remove um conteúdo pelo ID.</summary>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult Delete(int id)
    {
        var conteudo = _context.Conteudos.Find(id);
        if (conteudo is null) return NotFound();

        _context.Conteudos.Remove(conteudo);
        _context.SaveChanges();

        return NoContent();
    }
}
