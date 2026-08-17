using System.ComponentModel.DataAnnotations;

namespace LojaDeRoupaCrud.Models;

public class Marca
{
    [Key]
    public int Id { get; set; }

    [Required, StringLength(120)]
    public string Nome { get; set; } = string.Empty;

    public ICollection<Produtos> Produtos { get; set; } = new List<Produtos>();
}
