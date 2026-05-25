using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace WebApplication1.Pages
{
    public class EsquizofrenicoModel : PageModel
    {

        public string mensagem = "";


        public void OnGet()
        {
            mensagem = ".NET eh coisa de corno";
        }
    }
}
