using EstacaoMovelClaro.Data;
using EstacaoMovelClaro.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace EstacaoMovelClaro.Controllers
{
    public class EstacaoEntregaController : Controller
    {
        private readonly AppDbContext _context;

        public EstacaoEntregaController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var estacoes = await _context.EstacoesEntrega.Include(e => e.Cidade).ToListAsync();
            return View(estacoes);
        }

        public IActionResult Create()
        {
            ViewData["CidadeId"] = new SelectList(_context.Cidades, "Id", "Nome");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Nome,CidadeId")] EstacaoEntrega estacaoEntrega)
        {
            if (ModelState.IsValid)
            {
                _context.Add(estacaoEntrega);
                await _context.SaveChangesAsync();

                await EnsureInstanciaPadrao(estacaoEntrega.Id);

                return RedirectToAction(nameof(Index));
            }
            ViewData["CidadeId"] = new SelectList(_context.Cidades, "Id", "Nome", estacaoEntrega.CidadeId);
            return View(estacaoEntrega);
        }

        private async Task EnsureInstanciaPadrao(long estacaoEntregaId)
        {
            var existe = await _context.InstanciasAcesso
                .AnyAsync(i => i.EstacaoEntregaId == estacaoEntregaId && i.NumeroInstancia == 1);
            if (!existe)
            {
                _context.InstanciasAcesso.Add(new InstanciaAcesso
                {
                    EstacaoEntregaId = estacaoEntregaId,
                    NumeroInstancia = 1,
                    Caminho = string.Empty,
                    Banda = 0
                });
                await _context.SaveChangesAsync();
            }
        }
    }
}
