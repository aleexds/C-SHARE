using ControlGastos.Data;
using ControlGastos.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ControlGastos.Pages;

public class CreateModel : PageModel
{
    private readonly GastoRepository _repository;

    public CreateModel(GastoRepository repository)
    {
        _repository = repository;
    }

    [BindProperty]
    public Gasto Gasto { get; set; } = new();

    public IReadOnlyList<string> Categorias => Gasto.CategoriasPermitidas;

    public void OnGet()
    {
    }

    public async Task<IActionResult> OnPostAsync(CancellationToken ct)
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        await _repository.CrearAsync(Gasto, ct);
        return RedirectToPage("/Index");
    }
}
