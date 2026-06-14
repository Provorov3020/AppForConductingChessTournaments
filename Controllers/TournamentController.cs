using ChessApi.Data;
using ChessApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ChessApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TournamentController: ControllerBase
    {
        private readonly AppDbContext _appDbContext;


        public TournamentController(AppDbContext appDbContext)
        {
            _appDbContext = appDbContext;

        }
        // GET: api/Tournaments
        [HttpGet]
        public async Task<ActionResult<List<Tournaments>>> GetTournaments()
        {
            return await _appDbContext.Tournaments.ToListAsync();
        }

        // GET: api/Tournament/1
        [HttpGet("{id}")]
        public async Task<ActionResult<Tournaments>> GetTournament(int id)
        {
            var tournament = await _appDbContext.Tournaments.FindAsync(id);

            if (tournament == null)
            {
                return NotFound();
            }

            return tournament;
        }

        // POST: api/Tournament
        [HttpPost]
        public async Task<ActionResult<Tournaments>> PostTournament(Tournaments tournament)
        {
            _appDbContext.Tournaments.Add(tournament);
            await _appDbContext.SaveChangesAsync();

            return CreatedAtAction("GetTournament", new { id = tournament.Id }, tournament);
        }

        // PUT: api/Tournament/2
        [HttpPut("{id}")]
        public async Task<IActionResult> PutTournament(int id, Tournaments tournament)
        {
            if (id != tournament.Id)
            {
                return BadRequest();
            }

            _appDbContext.Entry(tournament).State = EntityState.Modified;

            try
            {
                await _appDbContext.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!TournamentExists(id))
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
        // DELETE: api/Tournament/3
        [HttpDelete("{id}")]
        public async Task<ActionResult<Tournaments>> DeleteTournament(int id)
        {
            var tournament = await _appDbContext.Tournaments.FindAsync(id);
            if (tournament == null)
            {
                return NotFound();
            }

            _appDbContext.Tournaments.Remove(tournament);
            await _appDbContext.SaveChangesAsync();

            return NoContent();
        }

        private bool TournamentExists(int id)
        {
            return _appDbContext.Tournaments.Any(e => e.Id == id);
        }
    }
}
   
