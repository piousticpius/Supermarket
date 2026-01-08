using Microsoft.EntityFrameworkCore;
using Supermarket.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Supermarket.Application.Common.Interface
{
    public interface ISupermarketContext
    {
        // Core entities
        DbSet<User> Users { get; set; }
        DbSet<Role> Roles { get; set; }
        DbSet<UserRole> UserRoles { get; set; }


        // Save changes
        Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    }
}
