using AgenciaTurismo.Data;
using AgenciaTurismo.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace AgenciaTurismo.Pages.Clientes;

[Authorize]
public class Clientes : PageModel
{
    private readonly AgenciaTurismoDbContext _context;

    public Clientes(AgenciaTurismoDbContext context)
    {
        _context = context;
    }
    
    public List<Cliente> TodosClientes { get; set; }
    
    public void OnGet()
    {
        CarregarClientes();
    }

    private void CarregarClientes()
    {
        TodosClientes = _context.Clientes.ToList();
    }
}