using System.ComponentModel.DataAnnotations;

namespace Osni_CRUD.Models;

public class AluguerModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "O cliente é obrigatório")]
    public string Cliente { get; set; } = string.Empty;

    [Required(ErrorMessage = "O vendedor é obrigatório")]
    public string Vendedor { get; set; } = string.Empty;

    [Required(ErrorMessage = "O veículo é obrigatório")]
    [Display(Name = "Veículo")]
    public string Veiculo { get; set; } = string.Empty;

    [Display(Name = "Data do Aluguer")]
    [DataType(DataType.Date)]
    public DateTime DataAluguer { get; set; } = DateTime.Now;
}
