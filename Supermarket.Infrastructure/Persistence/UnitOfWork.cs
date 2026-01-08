using Supermarket.Application.Common.Interface;
using Supermarket.Application.Common.Interface.Persistence;
using Supermarket.Infrastructure.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Supermarket.Infrastructure.Persistence
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly SupermarketContext _context;

        public UnitOfWork(SupermarketContext context)
        {
            _context = context;
        }

        public IRepository<T> Repository<T>() where T : class
        {
            // Pass the DbContext directly to the Repository implementation
            return new Repository<T>(_context);
        }

        public async Task<int> CommitAsync()
        {
            return await _context.SaveChangesAsync();
        }

        public void Dispose()
        {
            _context.Dispose();
        }

        public void Commit()
        {
            throw new NotImplementedException();
        }
    }
}

