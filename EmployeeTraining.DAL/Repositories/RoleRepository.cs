
using Microsoft.EntityFrameworkCore;
using System.Collections;
using System.Linq.Expressions;
using System.Threading.Tasks;
using EmployeeTraining.DAL.Repositories.IRepositories;
using Microsoft.AspNetCore.Identity;
using EmployeeTraining.DAL.Repositories;
using EmployeeTraining.Models;

namespace EmployeeTraining.DAL.Repositories
{
    public class RoleRepository : Repository<IdentityRole>, IRoleRepository
    {
        private readonly AppDbContext _context;

        //
        public RoleRepository(AppDbContext context) : base(context)
        {
            _context = context;
        }
    }
}
