using Supermarket.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Supermarket.Application.Common.Interface.Security
{
    public interface IJwtTokenService
    {
        string GenerateToken(User user);
    }
}
