using ControlGastos.Data;
using ControlGastos.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ControlGastos.Pages;

public class IndexModel : PageModel
{
    private readonly GastoRepository _repository;

    public IndexModel(GastoRepository repository)
    {
        _repository = repository;
    }

    [BindProperty(SupportsGet = true)]
    public string? Categoria { get; set; }

    public IReadOnlyList<Gasto> Gastos { get; private set; } = [];

    public decimal Total { get; private set; }

    public IReadOnlyList<string> Categorias => Gasto.CategoriasPermitidas;

    public async Task OnGetAsync(CancellationToken ct)
    {
        var resumen = await _repository.ListarAsync(Categoria, ct);
        Gastos = resumen.Gastos;
        Total = resumen.Total;
    }

    public async Task<IActionResult> OnPostDeleteAsync(int id, string? categoria, CancellationToken ct)
    {
        await _repository.EliminarAsync(id, ct);
        return RedirectToPage("/Index", new { categoria });
    }
}
