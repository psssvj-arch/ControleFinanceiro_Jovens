using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace MoneyTeen.Web.Pages;

public class TransacoesModel : PageModel
{
    public static List<Transacao> transacoes = new();

    [BindProperty]
    public string Descricao { get; set; } = "";

    [BindProperty]
    public decimal Valor { get; set; }

    [BindProperty]
    public string Tipo { get; set; } = "Receita";

    public List<Transacao> Transacoes { get; set; } = new();

    public string Mensagem { get; set; } = "";

    public void OnGet()
    {
        Transacoes = transacoes;
    }

    public void OnPost()
    {
        if (string.IsNullOrWhiteSpace(Descricao) || Valor <= 0)
        {
            Mensagem = "Preencha todos os campos corretamente.";
            Transacoes = transacoes;
            return;
        }

        Transacao novaTransacao = new Transacao
        {
            Descricao = Descricao,
            Valor = Valor,
            Tipo = Tipo
        };

        transacoes.Add(novaTransacao);

        Mensagem = "Transação cadastrada com sucesso!";
        Transacoes = transacoes;
    }

    public void OnPostExcluir(int indice)
    {
        if (indice >= 0 && indice < transacoes.Count)
        {
            transacoes.RemoveAt(indice);
            Mensagem = "Transação excluída com sucesso!";
        }

        Transacoes = transacoes;
    }
}

public class Transacao
{
    public string Descricao { get; set; } = "";
    public decimal Valor { get; set; }
    public string Tipo { get; set; } = "";
}