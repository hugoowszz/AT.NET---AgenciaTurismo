using AgenciaTurismo.Data;
using AgenciaTurismo.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace AgenciaTurismo.Pages.Reservas;

[Authorize]
public class Reservas : PageModel
{
    private readonly AgenciaTurismoDbContext _context;
    
    public Reservas(AgenciaTurismoDbContext context)
    {
        _context = context;
    }
    
    public List<Reserva> TodasReservas;
    public void OnGet()
    {
       CarregarReservas(); 
    }

    private void CarregarReservas()
    {
        TodasReservas = _context.Reservas.Include(r => r.Cliente).Include(r => r.PacoteTuristico).ToList();
    }
}