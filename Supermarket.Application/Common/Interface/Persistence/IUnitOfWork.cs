using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Supermarket.Application.Common.Interface.Persistence
{
    public interface IUnitOfWork : IDisposable
    {
        void Commit();
        IRepository<T> Repository<T>() where T : class;
    }
}
