using Microsoft.AspNetCore.Mvc;
using PostreriaProyecto.Models;

namespace PostreriaProyecto.Controllers
{
    public class AccountController : Controller
    {
        // GET: /Account/Login
        [HttpGet]
        public IActionResult Login()
        {
            // Si ya hay sesión activa, redirige directo
            if (HttpContext.Session.GetString("UserRole") == "vendedor")
                return RedirectToAction("Index", "Vendedor");
            if (HttpContext.Session.GetString("UserRole") == "cliente")
                return RedirectToAction("Index", "Cliente");

            return View();
        }

        // POST: /Account/Login
        [HttpPost]
        public IActionResult Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            // ── SIMULACIÓN DE USUARIOS (aquí conectarás tu BD después) ──
            // Vendedor
            if (model.Email == "vendedor@dulce.com" && model.Password == "admin123")
            {
                HttpContext.Session.SetString("UserEmail", model.Email);
                HttpContext.Session.SetString("UserNombre", "Admin");
                HttpContext.Session.SetString("UserRole", "vendedor");
                return RedirectToAction("Index", "Vendedor");
            }

            // Cliente
            if (model.Email == "cliente@dulce.com" && model.Password == "cliente123")
            {
                HttpContext.Session.SetString("UserEmail", model.Email);
                HttpContext.Session.SetString("UserNombre", "María");
                HttpContext.Session.SetString("UserRole", "cliente");
                return RedirectToAction("Index", "Cliente");
            }

            ModelState.AddModelError("", "Correo o contraseña incorrectos");
            return View(model);
        }

        // POST: /Account/Register
        [HttpPost]
        public IActionResult Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
            {
                // Devuelve al login con el modal de registro abierto
                TempData["AbrirRegistro"] = "true";
                TempData["RegisterError"] = "Por favor corrige los errores del formulario.";
                return RedirectToAction("Login");
            }

            // Aquí guardarías el usuario en la BD
            // Por ahora: simulamos registro exitoso como cliente
            HttpContext.Session.SetString("UserEmail", model.Email);
            HttpContext.Session.SetString("UserNombre", model.Nombre);
            HttpContext.Session.SetString("UserRole", "cliente");

            TempData["RegisterSuccess"] = $"¡Bienvenido, {model.Nombre}! Tu cuenta fue creada.";
            return RedirectToAction("Index", "Cliente");
        }

        // GET: /Account/Logout
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
    }
}
