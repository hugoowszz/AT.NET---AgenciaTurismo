using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace AgenciaTurismo.Pages.Notas;
[Authorize]
public class ViewNotes : PageModel
{
    private readonly IWebHostEnvironment _env;

    public ViewNotes(IWebHostEnvironment env)
    {
        _env = env;
    }
    
    public List<string> ListaArquivos  { get; set; }
    public string ConteudoArquivo { get; set; }
    public string NomeArquivo  { get; set; }
    
    public void OnGet(string fileName)
    {
        var caminho = Path.Combine(_env.ContentRootPath, "wwwroot", "files");
        
        ListaArquivos = Directory.GetFiles(caminho, "*.txt").Select(Path.GetFileName).ToList();

        if (!string.IsNullOrEmpty(fileName))
        {
            var caminhoArquivo = Path.Combine(caminho, fileName);
            if (System.IO.File.Exists(caminhoArquivo))
            {
                NomeArquivo = fileName;
                ConteudoArquivo = System.IO.File.ReadAllText(caminhoArquivo);
            }
        }
    }
}