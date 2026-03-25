using EstacaoMovelClaro.Data;
using EstacaoMovelClaro.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace EstacaoMovelClaro.Controllers
{
    public class EstacaoClienteController : Controller
    {
        private readonly AppDbContext _context;

        public EstacaoClienteController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var estacoes = await _context.EstacoesCliente.Include(e => e.Cliente).ToListAsync();
            return View(estacoes);
        }

        public IActionResult Create()
        {
            ViewData["ClienteId"] = new SelectList(_context.Clientes, "Id", "Nome");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Codigo,ClienteId")] EstacaoCliente estacaoCliente)
        {
            if (ModelState.IsValid)
            {
                _context.Add(estacaoCliente);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["ClienteId"] = new SelectList(_context.Clientes, "Id", "Nome", estacaoCliente.ClienteId);
            return View(estacaoCliente);
        }
    }
}