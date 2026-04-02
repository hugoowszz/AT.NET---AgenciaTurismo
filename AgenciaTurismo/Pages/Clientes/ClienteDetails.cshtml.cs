using AgenciaTurismo.Data;
using AgenciaTurismo.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace AgenciaTurismo.Pages.Clientes;

[Authorize]
public class ClienteDetails : PageModel
{
    private readonly AgenciaTurismoDbContext _context;

    public ClienteDetails(AgenciaTurismoDbContext context)
    {
        _context = context;
    }
    
    public Cliente Cliente { get; set; }
    
    public IActionResult OnGet(int id)
    {
        Cliente = _context.Clientes.Include(c => c.Reservas).ThenInclude(r => r.PacoteTuristico)
            .FirstOrDefault(c => c.Id == id);

        if (Cliente == null)
        {
            return RedirectToPage("/Clientes/Clientes");
        }
        return Page();
    }
}