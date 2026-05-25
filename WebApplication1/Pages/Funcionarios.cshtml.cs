using Microsoft.AspNetCore.Mvc.RazorPages;

namespace WebApplication1.Pages
{
    public class Funcionario
    {
        public string Nome { get; set; }
        public string Cargo { get; set; }
        public double Salario { get; set; }
    }

    public class FuncionariosModel : PageModel
    {
        public List<Funcionario> Funcionarios { get; set; }

        public void OnGet()
        {
            Funcionarios = new List<Funcionario>
            {
                new Funcionario { Nome = "João Silva", Cargo = "Desenvolvedor", Salario = 5000 },
                new Funcionario { Nome = "Maria Oliveira", Cargo = "Gerente", Salario = 8500 },
                new Funcionario { Nome = "Carlos Santos", Cargo = "Analista", Salario = 4200 },
                new Funcionario { Nome = "Ana Costa", Cargo = "Designer", Salario = 3800 }
            };
        }
    }
}
