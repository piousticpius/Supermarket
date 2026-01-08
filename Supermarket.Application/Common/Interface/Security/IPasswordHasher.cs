using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Supermarket.Application.Common.Interface.Security
{
    public interface IPasswordHasher
    {
        bool Verify(string password, byte[] salt, byte[] hash);
    }
}
