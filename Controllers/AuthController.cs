using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using dotnet_todo.Data;
using dotnet_todo.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualBasic;

namespace dotnet_todo.Controllers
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
        [HttpPost]
        [Route("register")]
        public async Task<IActionResult> Register(User req)
        {
            if (await _context.users.AnyAsync(u => u.Email == req.Email))
            {
                return BadRequest("email already exists");
            }
            var HashedPassword = new PasswordHasher<User>().HashPassword(req, req.Password);
            var user = new User();

            user.Email = req.Email;
            user.Password = HashedPassword;
            _context.users.Add(user);
            await _context.SaveChangesAsync();

            return Ok(user);
        }
        [HttpPost]
        [Route("login")]
        public async Task<IActionResult> Login(User req)
        {
            var user = await _context.users.FirstOrDefaultAsync(u => req.Email == u.Email);
            if (user is null)
            {
                return BadRequest($"user with email: {req.Email} doesn't exist");
            }

            if (new PasswordHasher<User>().VerifyHashedPassword(user, user.Password, req.Password) == PasswordVerificationResult.Failed)
            {
                return BadRequest("incorrect password");
            }
            var token = "jwt";
            return Ok(token);
        }
    }
}