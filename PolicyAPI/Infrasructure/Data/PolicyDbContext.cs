using Microsoft.EntityFrameworkCore;
using PolicyApi.Entity.Models;
namespace PolicyApi.Infrasructure.Data
{
    public class PolicyDbContext(DbContextOptions<PolicyDbContext> options) : DbContext(options)
    {

        public DbSet<QuestionnaireMaster> QuestionnaireMasters { get; set; }
        public DbSet<PolicyMaster> PolicyMasters { get; set; }
        public DbSet<Questionnaire> Questionaires { get; set; }
        public DbSet<PolicySuggession> PolicySuggestions { get; set; }

        override protected void OnModelCreating(ModelBuilder modelBuilder)
        {
                 base.OnModelCreating(modelBuilder);

                modelBuilder.Entity<Questionnaire>()
                .Property(q => q.QuestionSchemaJson)
                .HasColumnType("nvarchar(max)");

                modelBuilder.Entity<Questionnaire>()
                .HasOne(p => p.PolicySuggession)
                .WithOne(b => b.Questionaire)
                .HasForeignKey<PolicySuggession>(b => b.QuesId);
        }
    }
}
