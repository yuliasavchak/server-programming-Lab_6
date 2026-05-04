using Microsoft.AspNetCore.Mvc;
using ContractsService.Models;
using ContractsService.Repositories;
using ContractsService.DTOs;
using System.Text.Json;

namespace ContractsService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ContractsController : ControllerBase
    {
        private readonly IContractRepository _repository;
        private readonly IHttpClientFactory _httpClientFactory;

        public ContractsController(IContractRepository repository, IHttpClientFactory httpClientFactory)
        {
            _repository = repository;
            _httpClientFactory = httpClientFactory;
        }

        // GET: api/Contracts
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ContractResponse>>> GetContracts()
        {
            var contracts = await _repository.GetAllAsync();
            var responseList = new List<ContractResponse>();

            var teamsClient = _httpClientFactory.CreateClient("TeamsClient");
            var playersClient = _httpClientFactory.CreateClient("PlayersClient");

            foreach (var contract in contracts)
            {
                var dto = new ContractResponse
                {
                    Id = contract.Id,
                    TeamId = contract.TeamId,
                    PlayerId = contract.PlayerId,
                    Season = contract.Season,
                    Salary = contract.Salary,
                    TeamName = "Завантаження...",
                    PlayerFullName = "Завантаження..."
                };

                try
                {
                    var teamRes = await teamsClient.GetAsync($"api/Teams/{contract.TeamId}");
                    if (teamRes.IsSuccessStatusCode)
                    {
                        var teamData = await teamRes.Content.ReadAsStringAsync();
                        using var doc = JsonDocument.Parse(teamData);
                        dto.TeamName = doc.RootElement.GetProperty("name").GetString() ?? "Unknown Team";
                    }
                }
                catch { dto.TeamName = "TeamsService Offline"; }

                try
                {
                    var playerRes = await playersClient.GetAsync($"api/Players/{contract.PlayerId}");
                    if (playerRes.IsSuccessStatusCode)
                    {
                        var playerData = await playerRes.Content.ReadAsStringAsync();
                        using var doc = JsonDocument.Parse(playerData);
                        var first = doc.RootElement.GetProperty("firstName").GetString();
                        var last = doc.RootElement.GetProperty("lastName").GetString();
                        dto.PlayerFullName = $"{last} {first}";
                    }
                }
                catch { dto.PlayerFullName = "PlayersService Offline"; }

                responseList.Add(dto);
            }

            return Ok(responseList);
        }

        // GET: api/Contracts/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Contract>> GetContract(int id)
        {
            var contract = await _repository.GetByIdAsync(id);
            if (contract == null) return NotFound();
            return Ok(contract);
        }

        // POST: api/Contracts
        [HttpPost]
        public async Task<ActionResult<Contract>> PostContract(Contract contract)
        {
            await _repository.AddAsync(contract);
            return CreatedAtAction(nameof(GetContract), new { id = contract.Id }, contract);
        }

        // PUT: api/Contracts/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutContract(int id, Contract contract)
        {
            if (id != contract.Id)
            {
                return BadRequest("ID у запиті не збігається з ID об'єкта");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                await _repository.UpdateAsync(contract);
            }
            catch (Exception)
            {
                var existing = await _repository.GetByIdAsync(id);
                if (existing == null)
                {
                    return NotFound();
                }
                throw;
            }

            return NoContent();
        }

        // DELETE: api/Contracts/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteContract(int id)
        {
            await _repository.DeleteAsync(id);
            return NoContent();
        }
    }
}