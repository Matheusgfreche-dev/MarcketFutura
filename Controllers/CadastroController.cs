using Microsoft.AspNetCore.Mvc;
using PIMVIII_MarcketFutura.Models;



namespace PIMVIII_MarketFutura.Controllers
{

    public class CadastroController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Logar(CadastroModel cadastroModel)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    return RedirectToAction("Index", "Login");

                }
                return View("Index");

            }
            catch(Exception erro)
            {
                TempData["MensagemErro"] = "Ops, não foi pssível realizar seu cadastro, tente novamente";
                return RedirectToAction("Index");

                throw;
            }
        }
    }
}

    