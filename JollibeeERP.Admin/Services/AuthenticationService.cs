using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using JollibeeERP.Models;
using JollibeeERP.Helpers;

namespace JollibeeERP.Services
{
    public class AuthenticationService
    {
        private readonly DatabaseContext _context;
        private static User? _currentUser;
        private static DateTime _lastActivity;

        public AuthenticationService(DatabaseContext context)
        {
            _context = context;
        }

        public static User? CurrentUser => _currentUser;
        public static bool IsAuthenticated => _currentUser != null;

        public async Task<(bool Success, string Message, User? User)> LoginAsync(string username, string password)
        {
            try
            {
                // First try database-backed authentication
                var dbUser = await _context.Users
                    .Include(u => u.Employee)
                    .FirstOrDefaultAsync(u => u.Username == username && u.Status == "active");

                if (dbUser != null && PasswordHasher.VerifyPassword(password, dbUser.PasswordHash))
                {
                    _currentUser = dbUser;
                    _lastActivity = DateTime.Now;

                    dbUser.LastLogin = DateTime.Now;
                    await _context.SaveChangesAsync();

                    return (true, "Login successful.", dbUser);
                }

                // Fallback: legacy hardcoded accounts for development/testing
                User? legacyUser = null;

                if (username == "admin" && password == "admin123")
                {
                    legacyUser = new User
                    {
                        UserId = 1,
                        Username = "admin",
                        Role = "admin",
                        FullName = "System Administrator",
                        Email = "admin@jollibee.com",
                        Status = "active",
                        EmployeeId = 1,
                        CreatedAt = DateTime.Now
                    };
                }
                else if (username == "manager1" && password == "admin123")
                {
                    legacyUser = new User
                    {
                        UserId = 2,
                        Username = "manager1",
                        Role = "manager",
                        FullName = "John Manager",
                        Email = "manager@jollibee.com",
                        Status = "active",
                        EmployeeId = 2,
                        CreatedAt = DateTime.Now
                    };
                }
                else if (username == "staff1" && password == "admin123")
                {
                    legacyUser = new User
                    {
                        UserId = 3,
                        Username = "staff1",
                        Role = "staff",
                        FullName = "Jane Staff",
                        Email = "staff@jollibee.com",
                        Status = "active",
                        EmployeeId = 3,
                        CreatedAt = DateTime.Now
                    };
                }

                if (legacyUser == null)
                {
                    return (false, "Invalid username or password.", null);
                }

                _currentUser = legacyUser;
                _lastActivity = DateTime.Now;

                return (true, "Login successful.", legacyUser);
            }
            catch (Exception ex)
            {
                return (false, $"Login error: {ex.Message}", null);
            }
        }

        public void Logout()
        {
            _currentUser = null;
        }

        public static void LogoutStatic()
        {
            _currentUser = null;
        }

        public bool CheckSession()
        {
            if (_currentUser == null) return false;

            var sessionTimeout = TimeSpan.FromMinutes(30);
            if (DateTime.Now - _lastActivity > sessionTimeout)
            {
                Logout();
                return false;
            }

            _lastActivity = DateTime.Now;
            return true;
        }

        public bool HasRole(params string[] roles)
        {
            if (_currentUser == null) return false;
            return roles.Contains(_currentUser.Role);
        }

        public async Task<(bool Success, string Message)> ChangePasswordAsync(string oldPassword, string newPassword)
        {
            if (_currentUser == null)
                return (false, "No user logged in.");

            try
            {
                var user = await _context.Users.FindAsync(_currentUser.UserId);
                if (user == null)
                    return (false, "User not found.");

                if (!PasswordHasher.VerifyPassword(oldPassword, user.PasswordHash))
                    return (false, "Current password is incorrect.");

                user.PasswordHash = PasswordHasher.HashPassword(newPassword);
                await _context.SaveChangesAsync();

                return (true, "Password changed successfully.");
            }
            catch (Exception ex)
            {
                return (false, $"Error: {ex.Message}");
            }
        }

        public async Task<(bool Success, string Message)> CreateUserAsync(User user, string password)
        {
            try
            {
                // Check if username exists
                var exists = await _context.Users.AnyAsync(u => u.Username == user.Username);
                if (exists)
                    return (false, "Username already exists.");

                user.PasswordHash = PasswordHasher.HashPassword(password);
                user.CreatedAt = DateTime.Now;

                _context.Users.Add(user);
                await _context.SaveChangesAsync();

                return (true, "User created successfully.");
            }
            catch (Exception ex)
            {
                return (false, $"Error: {ex.Message}");
            }
        }
    }
}
