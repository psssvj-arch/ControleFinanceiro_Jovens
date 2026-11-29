
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace MoneyTeen.Web.Pages;

public class MetasModel : PageModel
{
    public static List<Meta> metas = new();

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
        CarregarMetas();
    }

    public void OnPost()
    {
        int usuarioId = UsuariosModel.UsuarioAtivoId;

        if (usuarioId == 0)
        {
            Mensagem = "Selecione um usuário antes de cadastrar.";
            CarregarMetas();
            return;
        }

        if (string.IsNullOrWhiteSpace(Descricao) ||
            ValorObjetivo <= 0 ||
            ValorAtual < 0 ||
            ValorAtual > ValorObjetivo)
        {
            Mensagem = "Confira os dados informados.";
            CarregarMetas();
            return;
        }

        Meta novaMeta = new Meta
        {
            Descricao = Descricao,
            ValorObjetivo = ValorObjetivo,
            ValorAtual = ValorAtual,
            UsuarioId = usuarioId
        };

        metas.Add(novaMeta);

        Mensagem = "Meta cadastrada com sucesso!";
        CarregarMetas();
    }

    public void OnPostAdicionar(int indice, decimal valor)
    {
        var metasUsuario = ObterMetasUsuario();

        if (indice >= 0 && indice < metasUsuario.Count && valor > 0)
        {
            metasUsuario[indice].ValorAtual += valor;
            Mensagem = "Valor adicionado com sucesso!";
        }
        else
        {
            Mensagem = "Confira o valor informado.";
        }

        CarregarMetas();
    }

    public void OnPostRetirar(int indice, decimal valor)
    {
        var metasUsuario = ObterMetasUsuario();

        if (indice >= 0 && indice < metasUsuario.Count &&
            valor > 0 && valor <= metasUsuario[indice].ValorAtual)
        {
            metasUsuario[indice].ValorAtual -= valor;
            Mensagem = "Valor retirado com sucesso!";
        }
        else
        {
            Mensagem = "Confira o valor informado.";
        }

        CarregarMetas();
    }

    public void OnPostExcluir(int indice)
    {
        var metasUsuario = ObterMetasUsuario();

        if (indice >= 0 && indice < metasUsuario.Count)
        {
            metas.Remove(metasUsuario[indice]);
            Mensagem = "Meta excluída com sucesso!";
        }

        CarregarMetas();
    }

    private List<Meta> ObterMetasUsuario()
    {
        int usuarioId = UsuariosModel.UsuarioAtivoId;

        return metas
            .Where(m => m.UsuarioId == usuarioId)
            .ToList();
    }

    private void CarregarMetas()
    {
        Metas = ObterMetasUsuario();
    }
}

public class Meta
{
    public string Descricao { get; set; } = "";
    public decimal ValorObjetivo { get; set; }
    public decimal ValorAtual { get; set; }
    public int UsuarioId { get; set; }
}
