using Microsoft.EntityFrameworkCore;
using CommonGatewayApi.Entities.Model;
namespace CommonGatewayApi.Infrastructure.Data
{
    public class AuthDbContext(DbContextOptions<AuthDbContext> options):DbContext(options)
    {

        DbSet<User> Users { get; set; }

   }
}
