using System.ComponentModel.DataAnnotations;

namespace MiniERP.Models;

public class Producte
{
    public int Id { get; set; }

    [Required(ErrorMessage = "El nom és obligatori")]
    [StringLength(100)]
    [Display(Name = "Nom del producte")]
    public string Nom { get; set; } = string.Empty;

    [StringLength(250)]
    [Display(Name = "Descripció")]
    public string? Descripcio { get; set; }

    [Required(ErrorMessage = "El preu és obligatori")]
    [Range(0.01, 100000, ErrorMessage = "El preu ha de ser superior a 0")]
    [Display(Name = "Preu (€)")]
    public decimal Preu { get; set; }

    [Required]
    [Range(0, 100000, ErrorMessage = "L'estoc no pot ser negatiu")]
    [Display(Name = "Estoc")]
    public int Stock { get; set; }

    [Display(Name = "Data d'alta")]
    public DateTime DataAlta { get; set; } = DateTime.Now;
}
