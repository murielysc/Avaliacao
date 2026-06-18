using Microsoft.AspNetCore.Mvc;
using ApiLivro.Data;
using ApiLivro.Models;
using Microsoft.EntityFrameworkCore;


namespace ApiLivro.Controllers;

[Route("api/[controller]")]
[ApiController]
public class LivrosController : ControllerBase
{

    private readonly AppDbContext _context;

    public LivrosController(AppDbContext context)
    {
        _context = context;
    }
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Livro>>> GetLivros()
    {
        return await _context.Livros.ToListAsync();
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Livro>>
      GetLivroById(Guid id)
    {
        var livro = await _context.Livros.FindAsync(id);
        if (livro == null)
        {
            return NotFound();
        }
        return livro;
    }

    [HttpPost]

    public async Task<ActionResult<Livro>>
      PostLivro(Livro livro)
    {
        livro.Id = Guid.NewGuid();
        _context.Livros.Add(livro);
        await _context.SaveChangesAsync();

        return CreatedAtAction("GetLivros", new
        { Id = livro.Id }, livro);
    }

    [HttpPut("{id}")]

    public async Task<ActionResult> PutLivro(Guid id, Livro
      livro)
    {
        if (id != livro.Id)
        {
            return BadRequest();
        }

        _context.Entry(livro).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            var livroTemp = _context.Livros.Any(e => e.Id == id);
            if (!livroTemp)


            {
                return NotFound();
            }
            else
            {
                throw;
            }


        }
        return NoContent();
    }

    [HttpDelete("{id}")]

    public async Task<ActionResult> DeleteLivro(Guid id)
    {
        var livro = await _context.Livros.FindAsync(id);
        if (livro == null)
        {
            return NotFound();
        }

        _context.Remove(livro);
        await _context.SaveChangesAsync();

        return NoContent();


    }
}