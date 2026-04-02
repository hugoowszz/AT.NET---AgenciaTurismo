using AgenciaTurismo.Data;
using AgenciaTurismo.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace AgenciaTurismo.Pages.Clientes;

[Authorize]
public class CreateCliente : PageModel
{
    private readonly AgenciaTurismoDbContext _context;
    
    public CreateCliente(AgenciaTurismoDbContext context)
    {
        _context = context;
    }
    
    [BindProperty]
    public Cliente Cliente { get; set; }

    public IActionResult OnPost()
    {
        if (!ModelState.IsValid)
        {
            Console.WriteLine("Deu erro");
            return Page();
        }

        _context.Clientes.Add(Cliente);
        _context.SaveChanges();
        return RedirectToPage("Clientes");
    }
}