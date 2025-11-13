using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SGFV.Data;
using SGFV.Models;

namespace SGFV.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class VeiculosController : ControllerBase
    {
        private readonly FrotaContext _context;
        public VeiculosController(FrotaContext context) => _context = context;

        [HttpGet]
        public async Task<IActionResult> Get() => Ok(await _context.Veiculos.ToListAsync());

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var v = await _context.Veiculos.FindAsync(id);
            return v == null ? NotFound() : Ok(v);
        }

        [HttpPost]
        public async Task<IActionResult> Create(Veiculo v)
        {
            if (await _context.Veiculos.AnyAsync(x => x.Placa == v.Placa))
                return BadRequest("Placa já cadastrada.");

            _context.Veiculos.Add(v);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetById), new { id = v.Id }, v);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, Veiculo v)
        {
            if (id != v.Id) return BadRequest();
            _context.Entry(v).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var v = await _context.Veiculos.FindAsync(id);
            if (v == null) return NotFound();
            _context.Veiculos.Remove(v);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}