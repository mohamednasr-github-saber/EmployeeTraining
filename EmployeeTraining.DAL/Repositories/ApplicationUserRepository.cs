using EmployeeTraining.DAL.Repositories;
using EmployeeTraining.Models.Entities;
using EmployeeTraining.DAL.Repositories.IRepositories;
using EmployeeTraining.Models;
using ApplicationUser = EmployeeTraining.Models.Entities.ApplicationUser;

namespace EmployeeTraining.DAL.Repositories
{
    public class ApplicationUserRepository : Repository<ApplicationUser>, IApplicationUserRepository
    {
        private readonly AppDbContext _context;

        public ApplicationUserRepository(AppDbContext context) : base(context)
        {
            _context = context;
        }
    }
}
