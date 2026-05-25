using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;

namespace SurveyPortal.Models
{
    public class SurveyDbContext : DbContext
    {
        public SurveyDbContext(DbContextOptions<SurveyDbContext> options) : base(options) { }

        public DbSet<Survey> Surveys => Set<Survey>();
    }
}