using AgenciaTurismo.Data;
using AgenciaTurismo.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace AgenciaTurismo.Pages.PacotesTuristicos;

[Authorize]
public class PacoteTuristicoDetails : PageModel
{
    private readonly AgenciaTurismoDbContext _context;

    public PacoteTuristicoDetails(AgenciaTurismoDbContext context)
    {
        _context = context;
    }
    
    public PacoteTuristico? PacoteTuristico { get; set; }
    
    public IActionResult OnGet(int id)
    {
        PacoteTuristico = _context.PacoteTuristicos.Include(p => p.Destinos).FirstOrDefault(p => p.Id == id);

        if (PacoteTuristico == null)
        {
            return RedirectToPage("/PacotesTuristicos/PacotesTuristicos");
        }
        return Page();
    }
}