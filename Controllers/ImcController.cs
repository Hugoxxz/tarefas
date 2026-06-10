using Microsoft.AspNetCore.Mvc;
using System;
using Tarefas.Models;

namespace Tarefas.Controllers
{
    public class ImcController : Controller
    {
        [HttpGet]
        public IActionResult Index()
        {
            return View(new ImcViewModel());
        }

        [HttpPost]
        public IActionResult Index(ImcViewModel model)
        {
            if (model.Peso <= 0 || model.Altura <= 0)
            {
                ModelState.AddModelError(string.Empty, "Peso e altura devem ser maiores que zero.");
                return View(model);
            }

            var imc = model.Peso / (model.Altura * model.Altura);
            model.Imc = Math.Round(imc, 2);
            model.Classificacao = ObterClassificacao(model.Imc);

            return View(model);
        }

        private string ObterClassificacao(decimal imc)
        {
            if (imc < 18.5m)
                return "Abaixo do peso";
            if (imc < 25m)
                return "Peso normal";
            if (imc < 30m)
                return "Sobrepeso";
            return "Obesidade";
        }
    }
}
