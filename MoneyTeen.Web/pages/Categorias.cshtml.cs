
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace MoneyTeen.Web.Pages;

public class CategoriasModel : PageModel
{
    public static List<Categoria> categorias = new();

    [BindProperty]
    public string Nome { get; set; } = "";

    public List<Categoria> Categorias { get; set; } = new();

    public string Mensagem { get; set; } = "";

    public void OnGet()
    {
        CarregarCategorias();
    }

    public void OnPost()
    {
        int usuarioId = UsuariosModel.UsuarioAtivoId;

        if (usuarioId == 0)
        {
            Mensagem = "Cadastre e selecione um usuário primeiro.";
            CarregarCategorias();
            return;
        }

        if (string.IsNullOrWhiteSpace(Nome) || Nome.Trim().Length > 50)
        {
            Mensagem = "Informe um nome com até 50 caracteres.";
            CarregarCategorias();
            return;
        }

        categorias.Add(new Categoria
        {
            Id = categorias.Count == 0 ? 1 : categorias.Max(c => c.Id) + 1,
            Nome = Nome,
            UsuarioId = usuarioId
        });

        Mensagem = "Categoria cadastrada com sucesso!";
        CarregarCategorias();
    }

    public void OnPostExcluir(int indice)
    {
        CarregarCategorias();

        if (indice >= 0 && indice < Categorias.Count)
        {
            categorias.Remove(Categorias[indice]);
            Mensagem = "Categoria excluída com sucesso!";
        }

        CarregarCategorias();
    }

    private void CarregarCategorias()
    {
        Categorias = categorias
            .Where(c => c.UsuarioId == UsuariosModel.UsuarioAtivoId)
            .ToList();
    }
}

public class Categoria
{
    public int Id { get; set; }
    public string Nome { get; set; } = "";
    public int UsuarioId { get; set; }
}
