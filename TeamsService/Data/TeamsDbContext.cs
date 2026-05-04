using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using TeamsService.Models;

namespace TeamsService.Data
{
    public class TeamsDbContext : DbContext
    {
        public TeamsDbContext(DbContextOptions<TeamsDbContext> options) : base(options) { }
        public DbSet<Team> Teams { get; set; }
    }
}