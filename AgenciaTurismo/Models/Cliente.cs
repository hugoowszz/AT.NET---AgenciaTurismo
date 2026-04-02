using System.ComponentModel.DataAnnotations;

namespace AgenciaTurismo.Models;

public class Cliente
{
    public int Id { get; set; }
    [Required(ErrorMessage = "O nome do cliente é obrigatório")]
    [MinLength(3, ErrorMessage = "O nome do cliente precisa ter pelo menos 3 letras")]
    public string Nome { get; set; }
    [Required(ErrorMessage = "O email do cliente é obrigatório")]
    public string Email { get; set; }
    public List<Reserva>? Reservas { get; set; }
}