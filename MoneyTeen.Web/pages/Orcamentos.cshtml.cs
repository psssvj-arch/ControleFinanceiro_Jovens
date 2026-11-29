
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace MoneyTeen.Web.Pages;

public class OrcamentosModel : PageModel
{
    public static List<Orcamento> orcamentos = new();

    [BindProperty]
    public decimal ValorLimite { get; set; }

    [BindProperty]
    public int Mes { get; set; }

    [BindProperty]
    public int Ano { get; set; } = DateTime.Now.Year;

    [BindProperty]
    public int CategoriaId { get; set; }

    public List<Orcamento> Orcamentos { get; set; } = new();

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

        if (ValorLimite <= 0 || Mes < 1 || Mes > 12 ||
            Ano < 2000 || Ano > 2100 ||
            !CategoriasModel.categorias.Any(c =>
                c.Id == CategoriaId && c.UsuarioId == usuarioId))
        {
            Mensagem = "Confira os dados informados.";
            CarregarDados();
            return;
        }

        orcamentos.Add(new Orcamento
        {
            Id = orcamentos.Count == 0 ? 1 : orcamentos.Max(o => o.Id) + 1,
            ValorLimite = ValorLimite,
            Mes = Mes,
            Ano = Ano,
            CategoriaId = CategoriaId,
            UsuarioId = usuarioId
        });

        Mensagem = "Orçamento cadastrado com sucesso!";
        CarregarDados();
    }

    public void OnPostExcluir(int indice)
    {
        CarregarDados();

        if (indice >= 0 && indice < Orcamentos.Count)
        {
            orcamentos.Remove(Orcamentos[indice]);
            Mensagem = "Orçamento excluído com sucesso!";
        }

        CarregarDados();
    }

    private void CarregarDados()
    {
        int usuarioId = UsuariosModel.UsuarioAtivoId;

        Orcamentos = orcamentos
            .Where(o => o.UsuarioId == usuarioId)
            .ToList();

        Categorias = CategoriasModel.categorias
            .Where(c => c.UsuarioId == usuarioId)
            .ToList();
    }
}

public class Orcamento
{
    public int Id { get; set; }
    public decimal ValorLimite { get; set; }
    public int Mes { get; set; }
    public int Ano { get; set; }
    public int CategoriaId { get; set; }
    public int UsuarioId { get; set; }
}
