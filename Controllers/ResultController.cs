using ChessApi.Models;
using ChessApi.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ChessApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ResultController: ControllerBase
    {
        private readonly AppDbContext _appDbContext;

        public ResultController(AppDbContext appDbContext)
        {
            _appDbContext = appDbContext;
        }
        // GET: api/Results
        [HttpGet]
        public async Task<ActionResult<List<Models.Results>>> GetResults()
        {
            return await _appDbContext.Results.ToListAsync();
        }

        // GET: api/Result/2
        [HttpGet("{id}")]
        public async Task<ActionResult<Models.Results>> GetResults(int id)
        {
            var result = await _appDbContext.Results.FindAsync(id);

            if (result == null)
            {
                return NotFound();
            }

            return result;
        }
        // POST: api/Result
        [HttpPost]
        public async Task<ActionResult<Models.Results>> PostResult(Models.Results result)
        {
            _appDbContext.Results.Add(result);
            await _appDbContext.SaveChangesAsync();

            return CreatedAtAction("GetResult", new { id = result.Id }, result);
        }
        // PUT: api/Result/4
        [HttpPut("{id}")]
        public async Task<IActionResult> PutResult(int id, Models.Results result)
        {
            if (id != result.Id)
            {
                return BadRequest();
            }

            _appDbContext.Entry(result).State = EntityState.Modified;

            try
            {
                await _appDbContext.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ResultExists(id))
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
        // DELETE: api/result/5
        [HttpDelete("{id}")]
        public async Task<ActionResult<Models.Results>> DeleteResult(int id)
        {
            var result = await _appDbContext.Results.FindAsync(id);
            if (result == null)
            {
                return NotFound();
            }

            _appDbContext.Results.Remove(result);
            await _appDbContext.SaveChangesAsync();

            return NoContent();
        }

        private bool ResultExists(int id)
        {
            return _appDbContext.Results.Any(e => e.Id == id);
        }

    }
}
