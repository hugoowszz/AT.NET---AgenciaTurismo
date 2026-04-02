using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AgenciaTurismo.Models;

public class PacoteTuristico
{
    public int Id { get; set; }
    
    [Required(ErrorMessage = "O nome do pacote é obrigatorio")]
    [MinLength(3, ErrorMessage = "O nome do pacote deve ter no minimo 3 caracteres")]
    public string Titulo { get; set; }
    [Required(ErrorMessage = "A data de inicio do pacote é obrigatória")]
    public DateTime DataInicio { get; set; }
    [Required(ErrorMessage = "A capacidade máxima do pacote é obrigatorio")]
    public int CapacidadeMaxima { get; set; }
    [Required(ErrorMessage = "O preço do pacote é obrigatorio")]
    public decimal Preco { get; set; }
    public List<Destino>? Destinos { get; set; }
    
    [NotMapped]
    public decimal PrecoComDesconto { get; set; }
    
    public DateTime? DeletedAt { get; set; }
}