using api.Data;
using api.Entities;

namespace api.Repositories
{
    public class UserRepository(AppDbContext context) : Repository<User>(context)
    {
    }
}
