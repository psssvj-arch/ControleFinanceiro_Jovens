
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MoneyTeen.Models;

namespace MoneyTeen.Web.Pages;

public class UsuariosModel : PageModel
{
    public static List<Usuario> usuarios = new();

    public static int UsuarioAtivoId { get; set; }

    [BindProperty]
    public string Nome { get; set; } = "";

    [BindProperty]
    public string Email { get; set; } = "";

    [BindProperty]
    public int Indice { get; set; }

    public List<Usuario> Usuarios { get; set; } = new();

    public Usuario? UsuarioAtivo { get; set; }

    public string Mensagem { get; set; } = "";

    public void OnGet()
    {
        CarregarDados();
    }

    public void OnPost()
    {
        try
        {
            Usuario novoUsuario = new Usuario
            {
                Id = usuarios.Count == 0 ? 1 : usuarios.Max(u => u.Id) + 1,
                Nome = Nome,
                Email = Email
            };

            usuarios.Add(novoUsuario);

            if (UsuarioAtivoId == 0)
                UsuarioAtivoId = novoUsuario.Id;

            Mensagem = "Usuário cadastrado com sucesso!";
        }
        catch (ArgumentException erro)
        {
            Mensagem = erro.Message;
        }

        CarregarDados();
    }

    public void OnPostSelecionar(int id)
    {
        Usuario? usuario = usuarios.FirstOrDefault(u => u.Id == id);

        if (usuario != null)
        {
            UsuarioAtivoId = usuario.Id;
            Mensagem = "Usuário selecionado com sucesso!";
        }

        CarregarDados();
    }

    public void OnPostEditar()
    {
        try
        {
            if (Indice >= 0 && Indice < usuarios.Count)
            {
                usuarios[Indice].Editar(Nome, Email);
                Mensagem = "Usuário editado com sucesso!";
            }
        }
        catch (ArgumentException erro)
        {
            Mensagem = erro.Message;
        }

        CarregarDados();
    }

    public void OnPostExcluir(int indice)
    {
        if (indice >= 0 && indice < usuarios.Count)
        {
            int idExcluido = usuarios[indice].Id;

            usuarios.RemoveAt(indice);

            if (UsuarioAtivoId == idExcluido)
            {
                UsuarioAtivoId = usuarios.Count > 0
                    ? usuarios[0].Id
                    : 0;
            }

            Mensagem = "Usuário excluído com sucesso!";
        }

        CarregarDados();
    }

    public void CarregarDados()
    {
        Usuarios = usuarios;

        UsuarioAtivo = usuarios.FirstOrDefault(
            u => u.Id == UsuarioAtivoId
        );
    }
}
