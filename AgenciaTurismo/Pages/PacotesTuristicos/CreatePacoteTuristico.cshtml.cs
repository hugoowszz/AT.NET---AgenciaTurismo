using AgenciaTurismo.Data;
using AgenciaTurismo.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace AgenciaTurismo.Pages.PacotesTuristicos;

[Authorize]
public class CreatePacoteTuristico : PageModel
{
    private readonly AgenciaTurismoDbContext _context;

    public CreatePacoteTuristico(AgenciaTurismoDbContext context)
    {
        _context = context;
    }
    
    [BindProperty]
    public PacoteTuristico PacoteTuristico { get; set; }
    
    [BindProperty]
    public List<int> DestinosSelecionados { get; set; }
    
    public List<SelectListItem> ListaDestinos { get; set; }

    public IActionResult OnPost()
    {
        if (!ModelState.IsValid)
        {
            Console.WriteLine("Deu erro");
            CarregarListas();
            return Page();
        }

        var novoPacote = new PacoteTuristico
        {
            Titulo = PacoteTuristico.Titulo,
            DataInicio = PacoteTuristico.DataInicio,
            CapacidadeMaxima = PacoteTuristico.CapacidadeMaxima,
            Preco = PacoteTuristico.Preco,
            Destinos = new List<Destino>()
        };
        
        _context.PacoteTuristicos.Add(novoPacote);

        if (DestinosSelecionados != null && DestinosSelecionados.Any())
        {
            var destinos = _context.Destinos.Where(d => DestinosSelecionados.Contains(d.Id));
            foreach (var destino in destinos)
            {
                novoPacote.Destinos.Add(destino);
            }
        }
        _context.SaveChanges();
        return RedirectToPage("PacotesTuristicos");
    }

    public void OnGet()
    {
        CarregarListas();
    }
    
    public void CarregarListas()
    {
        
        ListaDestinos = _context.Destinos.Select(c => new SelectListItem
        {
            Value = c.Id.ToString(),
            Text = $"{c.Nome} - {c.Pais}"
        }).ToList();
    }
}