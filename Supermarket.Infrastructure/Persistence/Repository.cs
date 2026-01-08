using Microsoft.EntityFrameworkCore;
using Supermarket.Application.Common.Interface.Persistence;
using Supermarket.Infrastructure.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Supermarket.Infrastructure.Persistence
{
    public class Repository<T> : IRepository<T> where T : class
    {
        private readonly SupermarketContext _context;

        public Repository(SupermarketContext context)
        {
            _context = context;
        }

        public void Add(T entity) => _context.Set<T>().Add(entity);

        public void Delete(T entity)
        {
            T existing = _context.Set<T>().Find(entity);
            if (existing != null) _context.Set<T>().Remove(existing);
        }

        public IEnumerable<T> Get() => _context.Set<T>().AsEnumerable();

        public IEnumerable<T> Get(Expression<Func<T, bool>> predicate)
            => _context.Set<T>().Where(predicate).AsEnumerable();

        public void Update(T entity)
        {
            _context.Set<T>().Attach(entity);
            _context.Entry(entity).State = EntityState.Modified;
        }
    }
}
