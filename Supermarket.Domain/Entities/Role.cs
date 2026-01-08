using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Supermarket.Domain.Entities
{
    public class Role
    {
        public Guid Id { get; private set; }
        public string Name { get; private set; } = default!;

        // Navigation property for many-to-many relationship with User
        private readonly List<UserRole> _userRoles = new();
        public IReadOnlyCollection<UserRole> UserRoles => _userRoles.AsReadOnly();

        // Protected constructor for EF Core
        protected Role() { }

//PM> dotnet ef database update  --startup-supermarket.API
        // Public constructor for creating new roles  
        public Role(string name)
        {
            Id = Guid.NewGuid();
            Name = !string.IsNullOrWhiteSpace(name) 
                ? name 
                : throw new ArgumentException("Role name cannot be empty", nameof(name));
        }

        // Optional: method to add a user role (encapsulates collection)
        public void AddUserRole(UserRole userRole)
        {
            if (userRole == null) throw new ArgumentNullException(nameof(userRole));
            _userRoles.Add(userRole);
        }

        // Optional: method to remove a user role
        public void RemoveUserRole(UserRole userRole)
        {
            if (userRole == null) throw new ArgumentNullException(nameof(userRole));
            _userRoles.Remove(userRole);
        }
    }

}
