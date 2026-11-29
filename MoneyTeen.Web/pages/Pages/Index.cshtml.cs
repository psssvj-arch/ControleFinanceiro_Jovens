
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace MoneyTeen.Web.Pages;

public class IndexModel : PageModel
{
    public decimal Receitas { get; set; }
    public decimal Despesas { get; set; }
    public decimal Saldo { get; set; }

    public List<Transacao> UltimasTransacoes { get; set; } = new();
    public List<Meta> Metas { get; set; } = new();

    public void OnGet()
    {
        var transacoes = TransacoesModel.transacoes;

        Receitas = transacoes
            .Where(t => t.Tipo == "Receita")
            .Sum(t => t.Valor);

        Despesas = transacoes
            .Where(t => t.Tipo == "Despesa")
            .Sum(t => t.Valor);

        Saldo = Receitas - Despesas;

        UltimasTransacoes = transacoes
            .TakeLast(5)
            .Reverse()
            .ToList();

        Metas = MetasModel.metas;
    }
}
