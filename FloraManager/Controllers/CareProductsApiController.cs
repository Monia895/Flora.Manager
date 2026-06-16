using FloraManager.Data;
using FloraManager.DTOs;
using FloraManager.Models;
using FloraManager.Mappers;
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
        private readonly CareProductMapper _mapper;

        public CareProductsApiController(ApplicationDbContext context, CareProductMapper mapper)
        {
            _context = context;
            _mapper = mapper;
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

            var product = _mapper.CreateDtoToCareProduct(dto);
            product.IsActive = true;

            _context.CareProducts.Add(product);
            await _context.SaveChangesAsync();

            return Ok(product);
        }
    }
}