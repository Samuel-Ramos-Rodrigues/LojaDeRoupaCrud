using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LojaDeRoupaCrud.Models;

public class Produtos
{
    [Key]
    public int Id { get; set; }

    [Required, StringLength(150)]
    public string Nome { get; set; } = string.Empty;

    [Range(1, int.MaxValue, ErrorMessage = "Selecione uma marca.")]
    public int MarcaId { get; set; }

    [ForeignKey(nameof(MarcaId))]
    public Marca? Marca { get; set; }

    [Range(0.01, 999999999, ErrorMessage = "O preço deve ser maior que zero.")]
    public decimal Preco { get; set; }

    [Range(0, int.MaxValue)]
    public int Estoque { get; set; }

    [NotMapped]
    public decimal Total => Preco * Estoque;

    public decimal CalcularTotal() => Preco * Estoque;
}
