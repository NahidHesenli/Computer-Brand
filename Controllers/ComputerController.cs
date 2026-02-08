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
    public class ComputerController : ControllerBase
    {
        private readonly ApplicationDBContext _context;
        public ComputerController(ApplicationDBContext context)
        {
            _context = context;
        }
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var computers = await _context.Computers.Include(x => x.Brand).Select(x => x.toRead()).ToListAsync();
            return Ok(computers);
            
        }
        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var comp=await _context.Computers.Include(b=>b.Brand).FirstOrDefaultAsync(x=>x.Id==id);
            if(comp == null)
            {
                return NotFound("Computer Not Found");
            }
            else
            {
                var compread = new ComputerRead
                {
                    Name = comp.Name,
                    Type = comp.Type,
                    Gpu = comp.Gpu,
                    Cpu = comp.Cpu,
                    Ram = comp.Ram,
                    VRam = comp.VRam,
                    Storage = comp.Storage,
                    StorageType = comp.StorageType,
                    Processor = comp.Processor,
                    BrandName = comp.Brand.Name
                    
                };
                return Ok(compread);
            }
        }
        [HttpPost]
        public async Task<IActionResult> Create(ComputerCreate crecomp)
        {
            var addingcomp = new Computer();
            var checkbrandid = crecomp.BrandId;
            var brand=await _context.Brands.FirstOrDefaultAsync(x=> x.Id==checkbrandid);
            if (brand == null)
            {
                return BadRequest("Brand Not Found");
            }
            
            else
            {
                
                addingcomp.Name = crecomp.Name;
                addingcomp.Type = crecomp.Type;
                addingcomp.Gpu = crecomp.Gpu;
                addingcomp.Cpu = crecomp.Cpu;
                addingcomp.Ram = crecomp.Ram;
                addingcomp.VRam = crecomp.VRam;
                addingcomp.Storage = crecomp.Storage;
                addingcomp.StorageType = crecomp.StorageType;
                addingcomp.Processor = crecomp.Processor;
                addingcomp.BrandId = brand.Id;
            }
            await _context.Computers.AddAsync(addingcomp);
            await _context.SaveChangesAsync();
            var created = await _context.Computers.Include(c => c.Brand).FirstAsync(c => c.Id == addingcomp.Id);

            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created.toRead());
            
        }

        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Edit(Guid id, ComputerCreate computer)
        {
            var editedcomp = await _context.Computers.Include(x => x.Brand).FirstOrDefaultAsync(x => x.Id == id);
            var brandcheck = await _context.Brands.FirstOrDefaultAsync(x => x.Id == computer.BrandId);
            if ((editedcomp == null))
            {
                return NotFound("Computer Not Found");
            }
            else if (brandcheck == null)
            {
                return NotFound("Brand Not Found");
            }
            else
            { 
                editedcomp.Name = computer.Name;
                editedcomp.Type = computer.Type;
                editedcomp.Gpu = computer.Gpu;
                editedcomp.Cpu = computer.Cpu;
                editedcomp.Ram = computer.Ram;
                editedcomp.VRam = computer.VRam;
                editedcomp.Storage = computer.Storage;
                editedcomp.StorageType = computer.StorageType;
                editedcomp.Processor = computer.Processor;
                editedcomp.BrandId = brandcheck.Id;
                await _context.SaveChangesAsync();
                return Ok(editedcomp.toRead());

            }
        }
        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var deletecomputer=await _context.Computers.FirstOrDefaultAsync(x=>x.Id == id);
            if ((deletecomputer==null))
            {
                return BadRequest("Computer doesn't exist");
            }
            else
            {
                _context.Computers.Remove(deletecomputer);
                await _context.SaveChangesAsync();
                return Ok();
            }
        }

    }
}
