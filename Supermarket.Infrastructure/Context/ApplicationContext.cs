//using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Supermarket.Domain.Entities;
using Supermarket.Infrastructure.Context;
using Supermarket.Application.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
//using WebApplication2.Model;

namespace Supermarket.Infrastructure.Context
{
    public class ApplicationContext : DbContext, IApplicationContext
    {

        public DbSet<User> Users { get; set; }
      

      
        public ApplicationContext(DbContextOptions<ApplicationContext> options) : base(options)
        {
            Database.EnsureCreated();
        }
        public async Task<int> SaveChangesAsync()
        {
            return await base.SaveChangesAsync();
        }

    }
}
