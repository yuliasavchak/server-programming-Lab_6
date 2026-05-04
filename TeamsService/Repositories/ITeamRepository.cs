using TeamsService.Models;

namespace TeamsService.Repositories
{
    public interface ITeamRepository
    {
        Task<IEnumerable<Team>> GetAllAsync();      // Отримати всі команди
        Task<Team?> GetByIdAsync(int id);           // Знайти одну команду за ID
        Task AddAsync(Team team);                   // Додати нову команду
        Task UpdateAsync(Team team);                // Оновити існуючу команду
        Task DeleteAsync(int id);                   // Видалити команду
    }
}