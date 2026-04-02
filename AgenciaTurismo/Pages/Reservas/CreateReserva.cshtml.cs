using AgenciaTurismo.Data;
using AgenciaTurismo.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace AgenciaTurismo.Pages.Reservas;

public delegate decimal CalculateDelegate(decimal preco);

public delegate void CapacityReached(Object enviar, EventArgs e);

[Authorize]
public class CreateReserva : PageModel
{
    public decimal aplicar10Porcento(decimal preco)
    {
        return  preco * 0.9m;
    }

    public event CapacityReached CapacityReached;
    
    private readonly AgenciaTurismoDbContext _context;
    private readonly List<string> _memoriaLog = new List<string>();
    
    public CreateReserva(AgenciaTurismoDbContext context)
    {
        _context = context;
        this.CapacityReached += CapacidadeAtingida;
    }

    [BindProperty]
    public Reserva Reserva { get; set; } = new Reserva();

    public List<SelectListItem> ListaClientes { get; set; }
    public List<SelectListItem> ListaPacotes { get; set; }
    public List<PacoteTuristico> Pacotes { get; set; }

    public void LogToConsole(string mensagem)
    {
        Console.WriteLine("Console log: " + mensagem);
    }

    public void LogToFile(string mensagem)
    {
        System.IO.File.AppendAllText("log.txt", mensagem);
    }

    public void LogToMemory(string mensagem)
    {
        _memoriaLog.Add("Console log: " + mensagem);
    }

    public void CapacidadeAtingida(Object enviar, EventArgs e)
    {
        Console.WriteLine("A Capacidade máxima do pacote foi atingida");
    }

    public void OnCapacityReach()
    {
        CapacityReached?.Invoke(this, EventArgs.Empty);
    }

    public void OnGet()
    {
        CarregarListas();
    }
    
    public IActionResult OnPost()
    {
        var pacoteSelecionado = _context.PacoteTuristicos.Find(Reserva.PacoteTuristicoId);

        if (pacoteSelecionado == null)
        {
            ModelState.AddModelError(string.Empty,"Pacote turistico não encontrado");
            CarregarListas();
            return Page();
        }
        
        var numeroReservas = _context.Reservas.Count(r => r.PacoteTuristicoId == pacoteSelecionado.Id);
        if (numeroReservas >= pacoteSelecionado.CapacidadeMaxima)
        {
            ModelState.AddModelError(string.Empty,"Este pacote atingiu a capaxidade máxima de reservas.");
            OnCapacityReach();
        }
        
        if (pacoteSelecionado.DataInicio <= DateTime.Now)
        {
            ModelState.AddModelError(string.Empty,"Não é possivel realizar esta reserva. Este Pacote já iniciou");
        }
        
        if (!ModelState.IsValid)
        {
            CarregarListas();
            return Page();
        }
        
        Reserva.DataReserva = DateTime.Now;
        _context.Reservas.Add(Reserva);
        _context.SaveChanges();
        
        Action<string> logAction = LogToConsole;
        logAction += LogToFile;
        logAction += LogToMemory;
        logAction("Nova reserva criada com sucesso.");
        
        return RedirectToPage("Reservas");
    }
    
    public static decimal Calcular(decimal preco, int participantes)
    {
        return preco * participantes;
    }


    public IActionResult OnGetCalcularTotal(int pacoteId, int quantidade)
    {
        var pacote = _context.PacoteTuristicos.Find(pacoteId);

        if (pacote == null || quantidade <= 0)
        {
            return new JsonResult(new { total = 0 });
        }
        
        Func<decimal, int, decimal> valorTotal = (preco, participantes) => Calcular(preco, participantes);
        
        decimal totalBruto = valorTotal(pacote.Preco, quantidade);

        CalculateDelegate desconto = aplicar10Porcento;
        
        decimal total = desconto(totalBruto);

        return new JsonResult(new { total });
    }
    public void CarregarListas()
    {
        ListaClientes = _context.Clientes.Select(c => new SelectListItem
        {
            Value =  c.Id.ToString(),
            Text = c.Nome
        }).ToList();

        var todosPacotes = _context.PacoteTuristicos.ToList();
        Pacotes = todosPacotes;
        
        CalculateDelegate descontoDelegate = aplicar10Porcento;
        foreach (var pacote in Pacotes)
        {
            pacote.PrecoComDesconto = descontoDelegate(pacote.Preco);
        }

        ListaPacotes = todosPacotes.Select(c => new SelectListItem
        {
            Value =  c.Id.ToString(),
            Text = c.Titulo
        }).ToList();
    }
}