using FloraManager.Data;
using FloraManager.DTOs;
using FloraManager.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FloraManager.Controllers
{
    [Route("api/careproducts")]
    [ApiController]
    [Authorize]
    public class CareProductsApiController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public CareProductsApiController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var products = await _context.CareProducts
                .Where(p => p.IsActive)
                .OrderBy(p => p.Name)
                .ToListAsync();
            return Ok(products);
        }

        [HttpPost]
        [Authorize(Roles = "Admin,Opiekun")]
        public async Task<IActionResult> Create([FromBody] CreateCareProductDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var product = new CareProduct
            {
                Name = dto.Name,
                Description = dto.Description,
                Type = (ProductType)dto.Type,
                Dosage = dto.Dosage,
                Unit = dto.Unit,
                PricePerUnit = dto.PricePerUnit,
                IsActive = true
            };

            _context.CareProducts.Add(product);
            await _context.SaveChangesAsync();

            return Ok(product);
        }
    }
}