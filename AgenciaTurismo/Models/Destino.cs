using System.ComponentModel.DataAnnotations;

namespace AgenciaTurismo.Models;

public class Destino
{
    public int Id { get; set; }
    [Required(ErrorMessage = "O nome do destino é obrigatório")]
    [MinLength(3, ErrorMessage = "O nome do destino precisa ter pelo menos 3 letras")]
    public string Nome { get; set; }
    [Required(ErrorMessage = "O nome do Pais do destino é obrigatório")]
    [MinLength(3, ErrorMessage = "O nome do Pais do destino precisa ter pelo menos 3 letras")]
    public string Pais { get; set; }
    
    public List<PacoteTuristico>? PacoteTuristicos { get; set; }
}