using CodeFirstApp1.Data;
using CodeFirstApp1.Models;
using Microsoft.AspNetCore.Mvc;
using CodeFirstApp1.Data;
using System.Linq;

namespace CodeFirstApp1.Controllers
{
    [ApiController]
    [Route("api/produits")]
    public class ProduitController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ProduitController(AppDbContext context)
        {
            _context = context;
        }

        // GET all produits
        [HttpGet]
        public IActionResult GetAll()
        {
            var produits = _context.Produits.ToList();
            return Ok(produits);
        }

        // POST: create a produit
        [HttpPost]
        public IActionResult Create([FromBody] Produit produit)
        {
            if (produit == null)
                return BadRequest("Produit invalide.");

            // Vérifier si la catégorie existe
            var categorie = _context.Categories.FirstOrDefault(c => c.Id == produit.CategorieId);
            if (categorie == null)
                return BadRequest($"CategorieId={produit.CategorieId} n'existe pas.");

            _context.Produits.Add(produit);
            _context.SaveChanges();

            return Ok(produit);
        }
    }
}
