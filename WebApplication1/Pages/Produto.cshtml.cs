using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace WebApplication1.Pages
{
    public class ProdutoModel : PageModel
    {
        public string descricao = "";
        public decimal preco;

        public void OnGet()
        {
            descricao = "coca cola";
            preco = 4.99m;
        }
    }
}
