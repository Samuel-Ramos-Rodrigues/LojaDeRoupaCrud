using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LojaDeRoupaCrud.Models;

public class Venda
{
    [Key]
    public int Id { get; set; }

    [Required, StringLength(120)]
    public string Cliente { get; set; } = string.Empty;

    [Required]
    public int ProdutoId { get; set; }

    [ForeignKey(nameof(ProdutoId))]
    public Produtos? Produto { get; set; }

    [Required, StringLength(120)]
    public string Funcionario { get; set; } = string.Empty;

    [Range(1, int.MaxValue)]
    public int Quantidade { get; set; }

    [NotMapped]
    public decimal TotalVenda => (Produto?.Preco ?? 0m) * Quantidade;

    public decimal CalcularTotal() => (Produto?.Preco ?? 0m) * Quantidade;
}
