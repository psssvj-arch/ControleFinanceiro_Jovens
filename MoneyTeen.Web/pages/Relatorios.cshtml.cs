using Microsoft.AspNetCore.Mvc.RazorPages;

namespace MoneyTeen.Web.Pages;

public class RelatoriosModel : PageModel
{
    public decimal Receitas { get; set; }
    public decimal Despesas { get; set; }
    public decimal Saldo { get; set; }

    public int Quantidade { get; set; }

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

        Quantidade = transacoes.Count;
    }
}