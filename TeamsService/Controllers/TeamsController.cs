using TeamsService.Models;      
using TeamsService.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace TeamsService.Controllers 
{
    [Route("api/[controller]")]
    [ApiController]
    public class TeamsController : ControllerBase
    {
        private readonly ITeamRepository _repository;

        public TeamsController(ITeamRepository repository)
        {
            _repository = repository;
        }

        // 1. Отримати всі команди (READ)
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Team>>> GetTeams()
        {
            var teams = await _repository.GetAllAsync();
            return Ok(teams);
        }

        // 2. Отримати одну команду за ID (READ)
        [HttpGet("{id}")]
        public async Task<ActionResult<Team>> GetTeam(int id)
        {
            var team = await _repository.GetByIdAsync(id);
            if (team == null) return NotFound();
            return Ok(team);
        }

        // 3. Створити нову команду (CREATE)
        [HttpPost]
        public async Task<ActionResult<Team>> PostTeam(Team team)
        {
            await _repository.AddAsync(team);
            return CreatedAtAction(nameof(GetTeam), new { id = team.Id }, team);
        }

        // 4. Оновити команду (UPDATE)
        [HttpPut("{id}")]
        public async Task<IActionResult> PutTeam(int id, Team team)
        {
            if (id != team.Id) return BadRequest();
            await _repository.UpdateAsync(team);
            return NoContent();
        }

        // 5. Видалити команду (DELETE)
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTeam(int id)
        {
            await _repository.DeleteAsync(id);
            return NoContent();
        }
    }
}