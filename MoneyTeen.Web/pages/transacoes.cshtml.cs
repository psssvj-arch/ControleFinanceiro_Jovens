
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

    [BindProperty]
    public int CategoriaId { get; set; }

    public List<Transacao> Transacoes { get; set; } = new();

    public List<Categoria> Categorias { get; set; } = new();

    public string Mensagem { get; set; } = "";

    public void OnGet()
    {
        CarregarDados();
    }

    public void OnPost()
    {
        int usuarioId = UsuariosModel.UsuarioAtivoId;

        if (usuarioId == 0)
        {
            Mensagem = "Cadastre e selecione um usuário primeiro.";
            CarregarDados();
            return;
        }

        if (string.IsNullOrWhiteSpace(Descricao) ||
            Valor <= 0 ||
            (Tipo != "Receita" && Tipo != "Despesa") ||
            !CategoriasModel.categorias.Any(c =>
                c.Id == CategoriaId && c.UsuarioId == usuarioId))
        {
            Mensagem = "Confira os dados informados e selecione uma categoria.";
            CarregarDados();
            return;
        }

        Transacao novaTransacao = new Transacao
        {
            Descricao = Descricao,
            Valor = Valor,
            Tipo = Tipo,
            UsuarioId = usuarioId,
            CategoriaId = CategoriaId
        };

        transacoes.Add(novaTransacao);

        Mensagem = "Transação cadastrada com sucesso!";
        CarregarDados();
    }

    public void OnPostExcluir(int indice)
    {
        CarregarDados();

        if (indice >= 0 && indice < Transacoes.Count)
        {
            Transacao selecionada = Transacoes[indice];
            transacoes.Remove(selecionada);
            Mensagem = "Transação excluída com sucesso!";
        }

        CarregarDados();
    }

    private void CarregarDados()
    {
        int usuarioId = UsuariosModel.UsuarioAtivoId;

        Transacoes = transacoes
            .Where(t => t.UsuarioId == usuarioId)
            .ToList();

        Categorias = CategoriasModel.categorias
            .Where(c => c.UsuarioId == usuarioId)
            .ToList();
    }
}

public class Transacao
{
    public string Descricao { get; set; } = "";
    public decimal Valor { get; set; }
    public string Tipo { get; set; } = "";
    public int UsuarioId { get; set; }
    public int CategoriaId { get; set; }
}
