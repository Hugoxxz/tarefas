using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;

namespace Tarefas.Controllers
{
    public class ProdutoController : Controller
    {
        public IActionResult Index()
        {
            var nomes = new List<string>
            {
                "Caneta",
                "Caderno",
                "Mochila",
                "Lápis",
                "Garrafas"
            };

            var precos = new List<decimal>
            {
                3.50m,
                12.90m,
                89.99m,
                1.80m,
                45.00m
            };

            ViewBag.Nomes = nomes;
            ViewBag.Precos = precos;

            return View();
        }
    }
}
