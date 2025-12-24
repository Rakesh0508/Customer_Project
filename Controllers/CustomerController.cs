using Microsoft.AspNetCore.Mvc;

namespace Pagewith_Ado.net.Controllers
{
    public class CustomerController : Controller
    {
        public IActionResult Register() => View();

        public IActionResult Details() => View();
    }
}
