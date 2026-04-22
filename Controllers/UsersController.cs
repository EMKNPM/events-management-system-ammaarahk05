using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EventOrganisingPractice.Data;
using Microsoft.AspNetCore.Identity;

namespace EventOrganisingPractice.Controllers
{
    public class UsersController : Controller
    {
        private readonly ApplicationDbContext _context;

        public UsersController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Users
        public async Task<IActionResult> Index()
        {
            var users = await _context.Users.ToListAsync();
            return View(users);
        }

        // Search for Users
        public async Task<IActionResult> SearchResults(string searchString)
        {
            var users = await _context.Users
                .Where(u => u.Email.Contains(searchString))
                .ToListAsync();

            return View("Index", users);
        }
    }
}