using Microsoft.AspNetCore.Mvc;
using LCMotors.Models;
using System.Diagnostics;

namespace LCMotors.Controllers
{
    public class HomeController : Controller
    {
        // Lista simulada de carros (falsos dados de banco de dados)
        private static List<Carro> GetCarrosSimulados()
        {
            return new List<Carro>
            {
                new Carro { Id = 1, Nome = "Esportivo Veloz X", Descricao = "Motor V8, 500cv, conversível automático.", Preco = 350000, ImagemUrl = "https://images.unsplash.com/photo-1503376780353-7e6692767b70?w=800", Categoria = "Esportivo" },
                new Carro { Id = 2, Nome = "SUV Familiar Premium", Descricao = "Espaço para 7 lugares, tração 4x4, teto solar.", Preco = 180000, ImagemUrl = "https://images.unsplash.com/photo-1533473359331-0135ef1b58bf?w=800", Categoria = "SUV" },
                new Carro { Id = 3, Nome = "Elétrico Futurista", Descricao = "Autonomia de 500km, piloto automático, 100% elétrico.", Preco = 220000, ImagemUrl = "https://images.unsplash.com/photo-1563720223185-11003d516935?w=800", Categoria = "Elétrico" }
            };
        }

        public IActionResult Index()
        {
            var carros = GetCarrosSimulados();
            return View(carros); // Enviando a lista de carros para a View (Tela)
        }

        public IActionResult Detalhes(int id)
        {
            var carro = GetCarrosSimulados().FirstOrDefault(c => c.Id == id);
            if (carro == null)
            {
                return NotFound();
            }
            return View(carro);
        }
    }
}