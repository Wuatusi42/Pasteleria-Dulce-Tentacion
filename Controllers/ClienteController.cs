using Microsoft.AspNetCore.Mvc;
using PostreriaProyecto.Models;

namespace PostreriaProyecto.Controllers
{
    public class ClienteController :  Controller
    {
        // Catálogo de postres de ejemplo (luego vendrá de BD)
        private static readonly List<Postre> _postres = new()
        {
            new Postre { Id=1, Nombre="Pastel de Chocolate", Descripcion="Tres capas, ganache y betún de fudge", Precio=280, Emoji="🎂", Categoria="Pasteles" },
            new Postre { Id=2, Nombre="Fresas con Crema",    Descripcion="Base vainilla, crema y fresas naturales",  Precio=320, Emoji="🍓", Categoria="Pasteles" },
            new Postre { Id=3, Nombre="Pastel Floral",       Descripcion="Flores comestibles, sabor vainilla",       Precio=450, Emoji="🌸", Categoria="Pasteles" },
            new Postre { Id=4, Nombre="Cupcake Red Velvet",  Descripcion="Con cream cheese frosting",               Precio=45,  Emoji="🧁", Categoria="Cupcakes" },
            new Postre { Id=5, Nombre="Flan Napolitano",     Descripcion="Receta tradicional y cremosa",            Precio=60,  Emoji="🍮", Categoria="Flan & Gelatinas" },
            new Postre { Id=6, Nombre="Cheesecake Oreo",     Descripcion="Base galleta, topping de Oreo",           Precio=85,  Emoji="🍰", Categoria="Cheesecakes" },
        };

        // GET: /Cliente/Index
        public IActionResult Index()
        {
            if (HttpContext.Session.GetString("UserRole") != "cliente" &&
                HttpContext.Session.GetString("UserRole") != "vendedor")
                return RedirectToAction("Login", "Account");

            ViewBag.NombreUsuario = HttpContext.Session.GetString("UserNombre");
            ViewBag.SuccessMsg = TempData["RegisterSuccess"];
            return View(_postres);
        }
    }
}
