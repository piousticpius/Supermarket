using System;
using System.Collections.Generic;
using System.Linq;

namespace Supermarket.Domain.Entities
{
    public class User
    {
        public Guid Id { get; private set; }

        public string FirstName { get; private set; } = default!;
        public string LastName { get; private set; } = default!;

        public string Email { get; private set; } = default!;
        public string PasswordHash { get; private set; } = default!;

        public string? ProfileImageUrl { get; private set; }

        public bool IsActive { get; private set; }

        public DateTime CreatedAt { get; private set; }
        public DateTime? UpdatedAt { get; private set; }

        private readonly List<UserRole> _userRoles = new();
        public IReadOnlyCollection<UserRole> UserRoles => _userRoles.AsReadOnly();

        // Parameterless constructor for EF Core
        protected User() { }

        // Main constructor
        public User(string firstName, string lastName, string email, string passwordHash)
        {
            Id = Guid.NewGuid();
            FirstName = firstName;
            LastName = lastName;
            Email = email;
            PasswordHash = passwordHash;

            IsActive = true;
            CreatedAt = DateTime.UtcNow;
        }

        // Assign a role to user
        public void AssignRole(Role role)
        {
            if (_userRoles.Any(ur => ur.RoleId == role.Id))
                return;

            _userRoles.Add(new UserRole(Id, role.Id));
            Touch();
        }

        // Remove role if needed
        public void RemoveRole(Role role)
        {
            var userRole = _userRoles.FirstOrDefault(ur => ur.RoleId == role.Id);
            if (userRole != null)
            {
                _userRoles.Remove(userRole);
                Touch();
            }
        }

        // Update user name
        public void UpdateProfile(string firstName, string lastName)
        {
            FirstName = firstName;
            LastName = lastName;
            Touch();
        }

        // Change password
        public void ChangePassword(string passwordHash)
        {
            PasswordHash = passwordHash;
            Touch();
        }

        // Update profile image
        public void UpdateProfileImage(string imageUrl)
        {
            ProfileImageUrl = imageUrl;
            Touch();
        }

        // Activate or deactivate user
        public void Activate()
        {
            IsActive = true;
            Touch();
        }

        public void Deactivate()
        {
            IsActive = false;
            Touch();
        }

        // Update timestamps
        private void Touch()
        {
            UpdatedAt = DateTime.UtcNow;
        }
    }
}
