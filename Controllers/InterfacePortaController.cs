using EstacaoMovelClaro.Data;
using EstacaoMovelClaro.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace EstacaoMovelClaro.Controllers
{
    public class InterfacePortaController : Controller
    {
        private readonly AppDbContext _context;

        public InterfacePortaController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var interfaces = await _context.InterfacesPorta.Include(i => i.InstanciaAcesso).ToListAsync();
            return View(interfaces);
        }

        public IActionResult Create()
        {
            ViewData["InstanciaAcessoId"] = new SelectList(_context.InstanciasAcesso, "Id", "NumeroInstancia");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Porta,Posicao,PosZte,Ip,InstanciaAcessoId")] InterfacePorta interfacePorta)
        {
            var instancia = await _context.InstanciasAcesso
                .FirstOrDefaultAsync(i => i.Id == interfacePorta.InstanciaAcessoId);

            if (instancia is null)
            {
                ModelState.AddModelError("InstanciaAcessoId", "Instancia de acesso nao encontrada.");
            }

            if (ModelState.IsValid && instancia is not null)
            {
                interfacePorta.Posicao = (await ObterProximaPosicaoAsync(instancia.EstacaoEntregaId)).ToString();
                interfacePorta.PosZte = string.IsNullOrWhiteSpace(interfacePorta.PosZte) ? null : interfacePorta.PosZte.Trim();
                interfacePorta.Porta = interfacePorta.Porta.Trim();
                interfacePorta.Ip = interfacePorta.Ip.Trim();

                _context.Add(interfacePorta);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["InstanciaAcessoId"] = new SelectList(_context.InstanciasAcesso, "Id", "NumeroInstancia", interfacePorta.InstanciaAcessoId);
            return View(interfacePorta);
        }

        private async Task<int> ObterProximaPosicaoAsync(long estacaoEntregaId)
        {
            var posicoes = await _context.InterfacesPorta
                .Include(i => i.InstanciaAcesso)
                .Where(i => i.InstanciaAcesso != null && i.InstanciaAcesso.EstacaoEntregaId == estacaoEntregaId)
                .Select(i => i.Posicao)
                .ToListAsync();

            var usadas = new HashSet<int>();
            foreach (var pos in posicoes)
            {
                if (int.TryParse(pos, out var valor) && valor > 0)
                    usadas.Add(valor);
            }

            var proxima = 1;
            while (usadas.Contains(proxima))
                proxima++;

            return proxima;
        }
    }
}
