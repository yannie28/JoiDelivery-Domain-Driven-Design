using System.Threading.Tasks;

namespace joidelivery.infrastructure.Seed
{
    public interface IDatabaseSeeder
    {
        Task SeedAsync();
    }
}
