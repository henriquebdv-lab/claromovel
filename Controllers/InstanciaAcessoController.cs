using EstacaoMovelClaro.Data;
using EstacaoMovelClaro.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace EstacaoMovelClaro.Controllers
{
    public class InstanciaAcessoController : Controller
    {
        private readonly AppDbContext _context;

        public InstanciaAcessoController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var instancias = await _context.InstanciasAcesso.Include(i => i.EstacaoEntrega).ToListAsync();
            return View(instancias);
        }

        public IActionResult Create()
        {
            ViewData["EstacaoEntregaId"] = new SelectList(_context.EstacoesEntrega, "Id", "Nome");
            return View();
        }

        public async Task<IActionResult> Edit(long id)
        {
            var instancia = await _context.InstanciasAcesso.FindAsync(id);
            if (instancia is null)
                return NotFound();

            ViewData["EstacaoEntregaId"] = new SelectList(_context.EstacoesEntrega, "Id", "Nome", instancia.EstacaoEntregaId);
            return View(instancia);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,NumeroInstancia,Caminho,Banda,EstacaoEntregaId")] InstanciaAcesso instanciaAcesso)
        {
            if (ModelState.IsValid)
            {
                _context.Add(instanciaAcesso);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["EstacaoEntregaId"] = new SelectList(_context.EstacoesEntrega, "Id", "Nome", instanciaAcesso.EstacaoEntregaId);
            return View(instanciaAcesso);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(long id, [Bind("Id,NumeroInstancia,Caminho,Banda,EstacaoEntregaId")] InstanciaAcesso instanciaAcesso)
        {
            if (id != instanciaAcesso.Id)
                return NotFound();

            if (ModelState.IsValid)
            {
                _context.Update(instanciaAcesso);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            ViewData["EstacaoEntregaId"] = new SelectList(_context.EstacoesEntrega, "Id", "Nome", instanciaAcesso.EstacaoEntregaId);
            return View(instanciaAcesso);
        }
    }
}
