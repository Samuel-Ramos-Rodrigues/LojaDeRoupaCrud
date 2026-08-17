using System.ComponentModel.DataAnnotations;

namespace LojaDeRoupaCrud.Models;

public class Funcionarios
{
    [Key]
    public int Id { get; set; }

    [Required, StringLength(120)]
    public string Nome { get; set; } = string.Empty;

    [Required, StringLength(80)]
    public string Cargo { get; set; } = string.Empty;
}
