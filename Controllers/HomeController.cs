using EstacaoMovelClaro.Data;
using Microsoft.AspNetCore.Mvc;

namespace EstacaoMovelClaro.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _context;

        public HomeController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            return View();
        }
    }
}
