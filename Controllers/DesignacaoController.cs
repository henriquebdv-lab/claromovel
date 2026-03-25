using EstacaoMovelClaro.Data;
using EstacaoMovelClaro.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace EstacaoMovelClaro.Controllers
{
    public class DesignacaoController : Controller
    {
        private readonly AppDbContext _context;

        public DesignacaoController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var designacoes = await _context.Designacoes
                .Include(d => d.InterfacePorta)
                .Include(d => d.Cliente)
                .Include(d => d.EstacaoCliente)
                .ToListAsync();
            return View(designacoes);
        }

        public IActionResult Create()
        {
            ViewData["InterfacePortaId"] = new SelectList(_context.InterfacesPorta, "Id", "Porta");
            ViewData["ClienteId"] = new SelectList(_context.Clientes, "Id", "Nome");
            ViewData["EstacaoClienteId"] = new SelectList(_context.EstacoesCliente, "Id", "Codigo");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Data,Vel,Oswf,Cir,Designacao,InterfacePortaId,ClienteId,EstacaoClienteId")] Designacao designacao)
        {
            if (ModelState.IsValid)
            {
                _context.Add(designacao);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["InterfacePortaId"] = new SelectList(_context.InterfacesPorta, "Id", "Porta", designacao.InterfacePortaId);
            ViewData["ClienteId"] = new SelectList(_context.Clientes, "Id", "Nome", designacao.ClienteId);
            ViewData["EstacaoClienteId"] = new SelectList(_context.EstacoesCliente, "Id", "Codigo", designacao.EstacaoClienteId);
            return View(designacao);
        }
    }
}