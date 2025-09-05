using Microsoft.AspNetCore.Mvc;
using PIMVIII_MarcketFutura.Models;



namespace PIMVIII_MarketFutura.Controllers

{

    public class LoginController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Entrar(LoginModel loginModel)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    return RedirectToAction("Index", "Home");

                }
                return View("Index");

            }
            catch(Exception erro)
            {
                return RedirectToAction("Index", "Cadastro");

                throw;
            }
        }
    }
}
