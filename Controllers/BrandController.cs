using ComputerBrand.Data;
using ComputerBrand.Dtos;
using ComputerBrand.Mapper;
using ComputerBrand.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ComputerBrand.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BrandController : ControllerBase
    {
        private readonly ApplicationDBContext _context;
        public BrandController(ApplicationDBContext context)
        {
            _context = context;
        }
        [HttpGet]
        public async Task<IActionResult> GetBrands()
        {
            var brands = await _context.Brands.Select(x => x.toBrandRead()).ToListAsync();
            return Ok(brands);
            

        }
        [HttpGet("GetById{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var brand=await _context.Brands.FirstOrDefaultAsync(x=>x.Id==id);
            if (brand == null)
            {
                return NotFound("Brand Not Found");
            }
            else
            {
                return Ok(brand);
            }
        }

        [HttpPost]
        public async Task<IActionResult> Create(BrandCreate brand)
        {
            var addingbrand = new Brand();
            var brandcheck = await _context.Brands.FirstOrDefaultAsync(x => EF.Functions.ILike(brand.Name, x.Name));
            if (brandcheck == null)
            {
                addingbrand.Name = brand.Name;
                addingbrand.Country = brand.Country;
                await _context.AddAsync(addingbrand);
                await _context.SaveChangesAsync();
                return CreatedAtAction(nameof(GetById), new { id = addingbrand.Id }, addingbrand.toBrandRead());
            }
            else
            {
                return BadRequest("Brand Already Exist");
            }
        }

        [HttpPut("Edit{id}")]
        public async Task<IActionResult> Edit(BrandCreate brand,Guid id)
        {
            var editedbrand=await _context.Brands.FirstOrDefaultAsync(x=>x.Id== id);
            if(editedbrand == null)
            {
                return NotFound("Brand Not Found");
            }
            else
            {
                editedbrand.Name= brand.Name;
                editedbrand.Country= brand.Country;
                await _context.SaveChangesAsync();
                return Ok();
            }
        }
        [HttpDelete("Delete{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var brand=await _context.Brands.FirstOrDefaultAsync(x=>x.Id == id);
            if(brand == null)
            {
                return NotFound("Brand Not Found");
            }
            else
            {
                _context.Brands.Remove(brand);
                await _context.SaveChangesAsync();
                return Ok();
            }
        }
    }
}
