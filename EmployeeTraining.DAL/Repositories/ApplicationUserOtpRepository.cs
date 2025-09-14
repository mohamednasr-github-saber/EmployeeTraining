using EmployeeTraining.DAL.Repositories.IRepositories;
using EmployeeTraining.Models;

namespace EmployeeTraining.DAL.Repositories
{
    public class ApplicationUserOtpRepository : Repository<ApplicationUserOTP>, IApplicationUserOtpRepository
    {
        private readonly AppDbContext _context;

       
        public ApplicationUserOtpRepository(AppDbContext context) : base(context)
        {
            _context = context;
        }
    }
}
