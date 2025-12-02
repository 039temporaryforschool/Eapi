using EApi.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace MyApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PeoplesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public PeoplesController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/Products
        [HttpGet]
        public async Task<ActionResult<IEnumerable<People>>> GetPeoples()
        {
            return await _context.Peoples.ToListAsync();
        }

        // GET: api/Products/5
        [HttpGet("{id:int}")]
        public async Task<ActionResult<People>> GetProduct(int id)
        {
            var People = await _context.Peoples.FindAsync(id);

            if (People == null)
                return NotFound();

            return People;
        }

        // POST: api/Products
        [HttpPost]
        public async Task<ActionResult<People>> PostProduct(People People)
        {
            _context.Peoples.Add(People);
            await _context.SaveChangesAsync();

            // returns 201 Created with location header
            return CreatedAtAction(nameof(GetPeoples), new { id = People.Id }, People);
        }

        // PUT: api/Products/5
        [HttpPut("{id:int}")]
        public async Task<IActionResult> PutPeople(int id, People People)
        {
            if (id != People.Id)
                return BadRequest("Id in URL and body must match.");

            _context.Entry(People).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!PeopleExists(id))
                    return NotFound();

                throw;
            }

            return NoContent(); // 204
        }

        // DELETE: api/Products/5
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeletePeople(int id)
        {
            var People = await _context.Peoples.FindAsync(id);
            if (People == null)
                return NotFound();

            _context.Peoples.Remove(People);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool PeopleExists(int id)
        {
            return _context.Peoples.Any(e => e.Id == id);
        }
    }
}
