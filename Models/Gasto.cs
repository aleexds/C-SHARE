using System.ComponentModel.DataAnnotations;

namespace ControlGastos.Models;

public class Gasto : IValidatableObject
{
    public static readonly IReadOnlyList<string> CategoriasPermitidas =
    [
        "Alimentación",
        "Transporte",
        "Vivienda",
        "Servicios",
        "Salud",
        "Entretenimiento",
        "Educación",
        "Otros"
    ];

    public int Id { get; set; }

    [Required(ErrorMessage = "La descripción es obligatoria.")]
    [StringLength(200, MinimumLength = 2, ErrorMessage = "La descripción debe tener entre 2 y 200 caracteres.")]
    [Display(Name = "Descripción")]
    public string Descripcion { get; set; } = string.Empty;

    [Required(ErrorMessage = "La categoría es obligatoria.")]
    [StringLength(50, ErrorMessage = "La categoría no puede exceder los 50 caracteres.")]
    [Display(Name = "Categoría")]
    public string Categoria { get; set; } = string.Empty;

    [Required(ErrorMessage = "El monto es obligatorio.")]
    [Range(0.01, 99999999.99, ErrorMessage = "El monto debe ser mayor que 0.")]
    [DataType(DataType.Currency)]
    public decimal Monto { get; set; }

    [Required(ErrorMessage = "La fecha es obligatoria.")]
    [DataType(DataType.Date)]
    public DateTime Fecha { get; set; } = DateTime.Today;

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (!string.IsNullOrWhiteSpace(Categoria) &&
            !CategoriasPermitidas.Contains(Categoria, StringComparer.Ordinal))
        {
            yield return new ValidationResult(
                "La categoría seleccionada no es válida.",
                [nameof(Categoria)]);
        }
    }
}
