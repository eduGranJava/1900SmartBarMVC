using System.Linq;
using System.Web.Mvc;
using BarLounge1900Web.Models;

namespace BarLounge1900Web.Controllers
{
    public class LoginController : Controller
    {
        private BarLoungeContext db = new BarLoungeContext();

        // GET: Muestra la pantalla de Login
        public ActionResult Index()
        {
            // Crear usuario admin si no hay ninguno en la BD
            if (!db.Usuarios.Any())
            {
                db.Usuarios.Add(new Usuario { Username = "admin", Password = "123" });
                db.SaveChanges();
            }
            return View();
        }

        // POST: Recibe los datos del formulario
        [HttpPost]
        public ActionResult Index(string username, string password)
        {
            var usuario = db.Usuarios.FirstOrDefault(u => u.Username == username && u.Password == password);

            if (usuario != null)
            {
                Session["User"] = usuario.Username; // Guardamos la sesión
                return RedirectToAction("Index", "Home"); // Redirige a la página principal
            }

            ViewBag.Error = "Usuario o contraseña incorrectos.";
            return View();
        }
    }
}