using AgenciaTurismo.Data;
using AgenciaTurismo.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace AgenciaTurismo.Pages.PacotesTuristicos;

public class PacoteTuristicoExcluir : PageModel
{
    private readonly AgenciaTurismoDbContext _context;

    public PacoteTuristicoExcluir(AgenciaTurismoDbContext context)
    {
        _context = context;
    }
    [BindProperty]
    public PacoteTuristico PacoteTuristico { get; set; }

    public IActionResult OnGet(int id)
    {
        var pacotes = CarregarPacotes();
        PacoteTuristico = pacotes.FirstOrDefault(p => p.Id == id);
        if (PacoteTuristico == null)
        {
            ModelState.AddModelError(string.Empty, "Usuario não encontrado");
        }

        return Page();
    }

    public IActionResult OnPost()
    {
        var pacotes = CarregarPacotes();
        var pacoteExistente = pacotes.FirstOrDefault(p => p.Id == PacoteTuristico.Id);

        if (pacoteExistente != null)
        {
            pacoteExistente.DeletedAt = DateTime.Now;
        }
        _context.SaveChanges();
        return RedirectToPage("/PacotesTuristicos");
    }
    
    public List<PacoteTuristico> CarregarPacotes()
    {
        return _context.PacoteTuristicos.ToList();
    }
}