using ControlGastos.Data;
using ControlGastos.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ControlGastos.Pages;

public class EditModel : PageModel
{
    private readonly GastoRepository _repository;

    public EditModel(GastoRepository repository)
    {
        _repository = repository;
    }

    [BindProperty]
    public Gasto Gasto { get; set; } = new();

    public IReadOnlyList<string> Categorias => Gasto.CategoriasPermitidas;

    public async Task<IActionResult> OnGetAsync(int id, CancellationToken ct)
    {
        var gasto = await _repository.ObtenerPorIdAsync(id, ct);
        if (gasto is null)
        {
            return NotFound();
        }

        Gasto = gasto;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(CancellationToken ct)
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        var actualizado = await _repository.ActualizarAsync(Gasto, ct);
        if (!actualizado)
        {
            return NotFound();
        }

        return RedirectToPage("/Index");
    }
}
