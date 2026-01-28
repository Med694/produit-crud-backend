using CodeFirstApp1.Data;    // ton DbContext
using CodeFirstApp1.Models;  // tes classes Categorie et Produit
using Microsoft.AspNetCore.Mvc;
using CodeFirstApp1.Data;
using System.Linq;

namespace CodeFirstApp1.Controllers
{
    [ApiController]
    [Route("api/categories")]
    public class CategoryController : ControllerBase
    {
        private readonly AppDbContext _context;

        public CategoryController(AppDbContext context)
        {
            _context = context;
        }

        // GET all categories
        [HttpGet]
        public IActionResult GetAll()
        {
            var categories = _context.Categories.ToList();
            return Ok(categories);
        }

        // POST: create a category
        [HttpPost]
        public IActionResult Create([FromBody] Categorie categorie)
        {
            if (categorie == null || string.IsNullOrEmpty(categorie.Nom))
                return BadRequest("Nom invalide.");

            _context.Categories.Add(categorie);
            _context.SaveChanges();

            return Ok(categorie);
        }
    }
}
