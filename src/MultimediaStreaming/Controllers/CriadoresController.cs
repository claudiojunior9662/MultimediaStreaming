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
public class CriadoresController : ControllerBase
{
    private readonly AppDbContext _context;

    public CriadoresController(AppDbContext context)
    {
        _context = context;
    }

    /// <summary>Retorna todos os criadores com seus conteúdos.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<Criador>), StatusCodes.Status200OK)]
    public ActionResult<IEnumerable<Criador>> GetAll()
    {
        return Ok(_context.Criadores.Include(c => c.Conteudos).AsNoTracking().ToList());
    }

    /// <summary>Retorna um criador pelo ID.</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(Criador), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult<Criador> GetById(int id)
    {
        var criador = _context.Criadores
            .Include(c => c.Conteudos)
            .AsNoTracking()
            .FirstOrDefault(c => c.ID == id);

        return criador is null ? NotFound() : Ok(criador);
    }

    /// <summary>Cria um novo criador.</summary>
    [HttpPost]
    [ProducesResponseType(typeof(Criador), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public ActionResult<Criador> Create([FromBody] CriadorRequest request)
    {
        var criador = new Criador { Nome = request.Nome };
        _context.Criadores.Add(criador);
        _context.SaveChanges();

        return CreatedAtAction(nameof(GetById), new { id = criador.ID }, criador);
    }

    /// <summary>Atualiza um criador existente.</summary>
    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult Update(int id, [FromBody] CriadorRequest request)
    {
        var criador = _context.Criadores.Find(id);
        if (criador is null) return NotFound();

        criador.Nome = request.Nome;
        _context.SaveChanges();

        return NoContent();
    }

    /// <summary>Remove um criador pelo ID.</summary>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult Delete(int id)
    {
        var criador = _context.Criadores.Find(id);
        if (criador is null) return NotFound();

        _context.Criadores.Remove(criador);
        _context.SaveChanges();

        return NoContent();
    }
}
