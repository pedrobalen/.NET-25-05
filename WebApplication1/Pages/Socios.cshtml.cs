using Microsoft.AspNetCore.Mvc.RazorPages;

namespace WebApplication1.Pages
{
    public class SocioTorcedor
    {
        public string Nome { get; set; }
        public string Categoria { get; set; }

        private int _idade;
        public int Idade
        {
            get { return _idade; }
            set { _idade = value < 0 ? 0 : value; }
        }

        private double _mensalidade;
        public double Mensalidade
        {
            get { return _mensalidade; }
            set { _mensalidade = value < 45.00 ? 45.00 : value; }
        }
    }

    public class SociosModel : PageModel
    {
        public List<SocioTorcedor> Socios { get; set; }

        public void OnGet()
        {
            Socios = new List<SocioTorcedor>
            {
                new SocioTorcedor { Nome = "Pedro Alves", Categoria = "Ouro", Idade = 35, Mensalidade = 120.00 },
                new SocioTorcedor { Nome = "Lucas Ferreira", Categoria = "Prata", Idade = -5, Mensalidade = 70.00 },
                new SocioTorcedor { Nome = "Fernanda Lima", Categoria = "Bronze", Idade = 22, Mensalidade = 20.00 },
                new SocioTorcedor { Nome = "Ricardo Souza", Categoria = "Ouro", Idade = 40, Mensalidade = 150.00 }
            };
        }
    }
}
