using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Osni_CRUD.Models;

namespace Osni_CRUD.Controllers
{
    public class LoginController : Controller
    {
        private readonly UserManager<IdentityUser> _userManager;
        private readonly SignInManager<IdentityUser> _signInManager;

        public LoginController(UserManager<IdentityUser> userManager, SignInManager<IdentityUser> signInManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
        }

        // =======================
        // LOGIN
        // =======================

        [HttpGet]
        public IActionResult Index()
        {
            return View(new LoginModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(LoginModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var resultado = await _signInManager.PasswordSignInAsync(
                model.Email,
                model.Senha,
                isPersistent: false,
                lockoutOnFailure: false);

            if (resultado.Succeeded)
            {
                TempData["Mensagem"] = "Login efetuado com sucesso!";
                TempData["TipoMensagem"] = "success";

                return RedirectToAction("Index", "Alugueres");
            }

            ModelState.AddModelError("", "Email ou senha inválidos.");
            return View(model);
        }

        // =======================
        // REGISTO
        // =======================

        [HttpGet]
        public IActionResult Registrar()
        {
            return View(new RegistrarModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Registrar(RegistrarModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var user = new IdentityUser
            {
                UserName = model.Email,
                Email = model.Email
            };

            var resultado = await _userManager.CreateAsync(user, model.Senha);

            if (resultado.Succeeded)
            {
                TempData["Mensagem"] = "Utilizador registado com sucesso!";
                TempData["TipoMensagem"] = "success";

                return RedirectToAction("Index", "Login");
            }

            foreach (var erro in resultado.Errors)
            {
                ModelState.AddModelError("", erro.Description);
            }

            return View(model);
        }

        // =======================
        // LOGOUT
        // =======================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();

            TempData["Mensagem"] = "Sessão terminada com sucesso!";
            TempData["TipoMensagem"] = "success";

            return RedirectToAction("Index", "Login");
        }
    }
}
