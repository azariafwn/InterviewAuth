using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using InterviewAuth.Api.Data;
using InterviewAuth.Api.Models;

namespace InterviewAuth.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _context;

        public AuthController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(User user)
        {
            var existingUser = await _context.Users
                .FirstOrDefaultAsync(x => x.Username == user.Username);

            if (existingUser != null)
            {
                return Ok(new
                {
                    success = false,
                    message = "Username sudah terdaftar."
                });
            }

            if (string.IsNullOrWhiteSpace(user.Username) ||
                string.IsNullOrWhiteSpace(user.PasswordHash))
            {
                return Ok(new
                {
                    success = false,
                    message = "Username dan password wajib diisi."
                });
            }

            var newUser = new User
            {
                Username = user.Username,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(user.PasswordHash)
            };

            _context.Users.Add(newUser);

            await _context.SaveChangesAsync();

            return Ok(new
            {
                success = true,
                message = "Registrasi berhasil."
            });
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(User user)
        {
            var existingUser = await _context.Users
                .FirstOrDefaultAsync(x => x.Username == user.Username);

            if (existingUser == null)
            {
                return Ok(new
                {
                    success = false,
                    isLocked = false,
                    message = "Username atau password salah."
                });
            }

            if (existingUser.IsLocked)
            {
                return Ok(new
                {
                    success = false,
                    isLocked = true,
                    message = "Akun terkunci."
                });
            }

            bool passwordCorrect =
                BCrypt.Net.BCrypt.Verify(
                    user.PasswordHash,
                    existingUser.PasswordHash
                );

            if (passwordCorrect)
            {
                existingUser.LoginFailed = 0;

                await _context.SaveChangesAsync();

                return Ok(new
                {
                    success = true,
                    isLocked = false,
                    message = "Login berhasil."
                });
            }

            existingUser.LoginFailed++;

            if (existingUser.LoginFailed > 3)
            {
                existingUser.IsLocked = true;
            }

            await _context.SaveChangesAsync();

            return Ok(new
            {
                success = false,
                isLocked = existingUser.IsLocked,
                message = existingUser.IsLocked
                    ? "Akun terkunci karena terlalu banyak percobaan login."
                    : "Username atau password salah."
            });
        }
    }
}