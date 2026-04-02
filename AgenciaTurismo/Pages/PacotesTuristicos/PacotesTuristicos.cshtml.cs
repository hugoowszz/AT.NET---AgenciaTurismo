using AgenciaTurismo.Data;
using AgenciaTurismo.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace AgenciaTurismo.Pages.PacotesTuristicos;

[Authorize]
public class PacotesTuristicos : PageModel
{
    private readonly AgenciaTurismoDbContext _context;

    public PacotesTuristicos(AgenciaTurismoDbContext context)
    {
        _context = context;
    }

    public List<PacoteTuristico> TodosPacotes { get; set; }
    public void OnGet()
    {
        CarregarPacotes();
        TodosPacotes = _context.PacoteTuristicos.Include(p => p.Destinos).ToList();
    }

    public void CarregarPacotes()
    {
        TodosPacotes = _context.PacoteTuristicos.ToList();
    }
}