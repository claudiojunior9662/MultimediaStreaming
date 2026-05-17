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
public class UsuariosController : ControllerBase
{
    private readonly AppDbContext _context;

    public UsuariosController(AppDbContext context)
    {
        _context = context;
    }

    /// <summary>Retorna todos os usuários com suas playlists.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<Usuario>), StatusCodes.Status200OK)]
    public ActionResult<IEnumerable<Usuario>> GetAll()
    {
        return Ok(_context.Usuarios.Include(u => u.Playlists).AsNoTracking().ToList());
    }

    /// <summary>Retorna um usuário pelo ID.</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(Usuario), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult<Usuario> GetById(int id)
    {
        var usuario = _context.Usuarios
            .Include(u => u.Playlists)
            .AsNoTracking()
            .FirstOrDefault(u => u.ID == id);

        return usuario is null ? NotFound() : Ok(usuario);
    }

    /// <summary>Cria um novo usuário.</summary>
    [HttpPost]
    [ProducesResponseType(typeof(Usuario), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public ActionResult<Usuario> Create([FromBody] UsuarioRequest request)
    {
        var usuario = new Usuario { Nome = request.Nome, Email = request.Email };
        _context.Usuarios.Add(usuario);
        _context.SaveChanges();

        return CreatedAtAction(nameof(GetById), new { id = usuario.ID }, usuario);
    }

    /// <summary>Atualiza um usuário existente.</summary>
    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult Update(int id, [FromBody] UsuarioRequest request)
    {
        var usuario = _context.Usuarios.Find(id);
        if (usuario is null) return NotFound();

        usuario.Nome  = request.Nome;
        usuario.Email = request.Email;
        _context.SaveChanges();

        return NoContent();
    }

    /// <summary>Remove um usuário pelo ID.</summary>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult Delete(int id)
    {
        var usuario = _context.Usuarios.Find(id);
        if (usuario is null) return NotFound();

        _context.Usuarios.Remove(usuario);
        _context.SaveChanges();

        return NoContent();
    }
}
