using Microsoft.AspNetCore.Mvc;
using PrjFinanceiro.Models;
using System.Linq;

namespace PrjFinanceiro.Controllers
{
    public class CargoController : Controller
    {
        private readonly AppDbContext _context;

        public CargoController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var lista = _context.Cargo.ToList();
            ViewBag.nomesenai = "SENAI";
            
            return View(lista); // Passa a lista para a View
        }

        [HttpGet]
        public IActionResult Criar()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Criar(string descricao, string abreviacao)
        {
            // Criamos o objeto manualmente com os dados que vieram do formulário
            var novaCargo = new Cargo
            {
                Descricao = descricao,
                Abreviacao = abreviacao,
 
            };

            if (!string.IsNullOrEmpty(descricao))
            {
                _context.Cargo.Add(novaCargo);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }

            return View();
        }

        // GET: Agencia/Editar/5
        [HttpGet]
        public IActionResult Editar(int id)
        {
            // Busca a agência pelo código (ID)
            var agencia = _context.Cargo.FirstOrDefault(a => a.Codigo == id);

            if (agencia == null)
            {
                return NotFound();
            }

            return View(agencia); // Passa o objeto para a View preencher os campos
        }

        // POST: Agencia/Editar
        [HttpPost]
        public IActionResult Editar(int codigo,  string descricao, string abreviacao)
        {
            // Busca o registro existente no banco
            var agenciaCargo= _context.Cargo.FirstOrDefault(a => a.Codigo == codigo);

            if (agenciaCargo != null)
            {
                // Atualiza os atributos manualmente
                agenciaCargo.Descricao = descricao;
                agenciaCargo.Abreviacao = abreviacao;


                _context.SaveChanges();
                return RedirectToAction("Index");
            }

            return View();
        }
        // GET: Agencia/Excluir/5
        [HttpGet]
        public IActionResult Excluir(int id)
        {
            // Busca a agência para mostrar ao usuário o que ele está prestes a apagar
            var cargo = _context.Cargo.FirstOrDefault(a => a.Codigo == id);

            if (cargo == null)
            {
                return NotFound();
            }

            return View(cargo);
        }

        // POST: Agencia/ExcluirConfirmado
        [HttpPost]
        public IActionResult ExcluirConfirmado(int codigo)
        {
            var cargo = _context.Cargo.FirstOrDefault(a => a.Codigo == codigo);

            if (cargo != null)
            {
                _context.Cargo.Remove(cargo);
                _context.SaveChanges();
            }

            return RedirectToAction("Index");
        }



    }
}
