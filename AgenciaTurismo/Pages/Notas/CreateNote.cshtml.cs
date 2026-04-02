using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace AgenciaTurismo.Pages.Notas;
[Authorize]
public class CreateNote : PageModel
{
    public class InputModel
    {
        public string Content { get; set; }
    }
    
    [BindProperty]
    public InputModel NoteContent { get; set; }
    
    public string ArquivoSalvo { get; set; }

    public IActionResult OnPost()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        var fileName = $"note -{DateTime.Now:yyyyMMddHHmmss}.txt";
        var path = Path.Combine("./wwwroot/files/", fileName);

        using (var writer = new StreamWriter(path, true))
        {
            writer.Write(NoteContent.Content);
            ArquivoSalvo = fileName;
            return RedirectToPage("ViewNotes");
        }
    }
}