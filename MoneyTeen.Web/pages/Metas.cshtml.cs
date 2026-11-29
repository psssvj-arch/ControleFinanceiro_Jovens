using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace MoneyTeen.Web.Pages;

public class MetasModel : PageModel
{
    private static List<Meta> metas = new();

    [BindProperty]
    public string Descricao { get; set; } = "";

    [BindProperty]
    public decimal ValorObjetivo { get; set; }

    [BindProperty]
    public decimal ValorAtual { get; set; }

    public List<Meta> Metas { get; set; } = new();

    public string Mensagem { get; set; } = "";

    public void OnGet()
    {
        Metas = metas;
    }

    public void OnPost()
    {
        if (string.IsNullOrWhiteSpace(Descricao) ||
            ValorObjetivo <= 0 ||
            ValorAtual < 0 ||
            ValorAtual > ValorObjetivo)
        {
            Mensagem = "Confira os dados informados.";
            Metas = metas;
            return;
        }

        Meta novaMeta = new Meta
        {
            Descricao = Descricao,
            ValorObjetivo = ValorObjetivo,
            ValorAtual = ValorAtual
        };

        metas.Add(novaMeta);

        Mensagem = "Meta cadastrada com sucesso!";
        Metas = metas;
    }

    public void OnPostAdicionar(int indice, decimal valor)
    {
        if (indice >= 0 && indice < metas.Count && valor > 0)
        {
            metas[indice].ValorAtual += valor;
            Mensagem = "Valor adicionado com sucesso!";
        }

        Metas = metas;
    }

    public void OnPostRetirar(int indice, decimal valor)
    {
        if (indice >= 0 && indice < metas.Count &&
            valor > 0 && valor <= metas[indice].ValorAtual)
        {
            metas[indice].ValorAtual -= valor;
            Mensagem = "Valor retirado com sucesso!";
        }
        else
        {
            Mensagem = "Confira o valor informado.";
        }

        Metas = metas;
    }

    public void OnPostExcluir(int indice)
    {
        if (indice >= 0 && indice < metas.Count)
        {
            metas.RemoveAt(indice);
            Mensagem = "Meta excluída com sucesso!";
        }

        Metas = metas;
    }
}

public class Meta
{
    public string Descricao { get; set; } = "";
    public decimal ValorObjetivo { get; set; }
    public decimal ValorAtual { get; set; }
}