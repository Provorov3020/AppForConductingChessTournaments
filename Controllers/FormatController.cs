using ChessApi.Models;
using ChessApi.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ChessApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FormatController: ControllerBase
    {
        private readonly AppDbContext _appDbContext;

        public FormatController(AppDbContext appDbContext)
        {
            _appDbContext = appDbContext;
        }
        // GET: api/Formats
        [HttpGet]
        public async Task<ActionResult<List<Formats>>> GetFormats()
        {
            return await _appDbContext.Formats.ToListAsync();
        }

        // GET: api/Format/1
        [HttpGet("{id}")]
        public async Task<ActionResult<Formats>> GetFormat(int id)
        {
            var format = await _appDbContext.Formats.FindAsync(id);

            if (format == null)
            {
                return NotFound();
            }

            return format;
        }
        // POST: api/Format
        [HttpPost]
        public async Task<ActionResult<Formats>> PostFormat(Formats format)
        {
            _appDbContext.Formats.Add(format);
            await _appDbContext.SaveChangesAsync();

            return CreatedAtAction("GetFormat", new { id = format.Id }, format);
        }
        // PUT: api/Format/2
        [HttpPut("{id}")]
        public async Task<IActionResult> PutFormat(int id, Formats format)
        {
            if (id != format.Id)
            {
                return BadRequest();
            }

            _appDbContext.Entry(format).State = EntityState.Modified;

            try
            {
                await _appDbContext.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!FormatExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return NoContent();
        }
        // DELETE: api/format/2
        [HttpDelete("{id}")]
        public async Task<ActionResult<Formats>> DeleteFormat(int id)
        {
            var format = await _appDbContext.Formats.FindAsync(id);
            if (format == null)
            {
                return NotFound();
            }

            _appDbContext.Formats.Remove(format);
            await _appDbContext.SaveChangesAsync();

            return NoContent();
        }

        private bool FormatExists(int id)
        {
            return _appDbContext.Formats.Any(e => e.Id == id);
        }

    }
}

   
