using ChessApi.Data;
using ChessApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ChessApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PartyController: ControllerBase
    {
        private readonly AppDbContext _appDbContext;


        public PartyController(AppDbContext appDbContext)
        {
            _appDbContext = appDbContext;

        }
        // GET: api/Parties
        [HttpGet]
        public async Task<ActionResult<List<Parties>>> GetParties()
        {
            return await _appDbContext.Parties.ToListAsync();
        }

        // GET: api/Party/2
        [HttpGet("{id}")]
        public async Task<ActionResult<Parties>> GetParty(int id)
        {
            var party = await _appDbContext.Parties.FindAsync(id);

            if (party == null)
            {
                return NotFound();
            }

            return party;
        }

        // POST: api/Party
        [HttpPost]
        public async Task<ActionResult<Parties>> PostParty(Parties party)
        {
            _appDbContext.Parties.Add(party);
            await _appDbContext.SaveChangesAsync();

            return CreatedAtAction("GetParty", new { id = party.Id }, party);
        }

        // PUT: api/Party/3
        [HttpPut("{id}")]
        public async Task<IActionResult> PutParty(int id, Parties party)
        {
            if (id != party.Id)
            {
                return BadRequest();
            }

            _appDbContext.Entry(party).State = EntityState.Modified;

            try
            {
                await _appDbContext.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!PartyExists(id))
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
        // DELETE: api/Party/4
        [HttpDelete("{id}")]
        public async Task<ActionResult<Parties>> DeleteParty(int id)
        {
            var party = await _appDbContext.Parties.FindAsync(id);
            if (party == null)
            {
                return NotFound();
            }

            _appDbContext.Parties.Remove(party);
            await _appDbContext.SaveChangesAsync();

            return NoContent();
        }

        private bool PartyExists(int id)
        {
            return _appDbContext.Parties.Any(e => e.Id == id);
        }
    }
}

   
