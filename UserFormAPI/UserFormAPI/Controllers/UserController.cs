using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UserFormAPI.Data;
using UserFormAPI.Models;

namespace UserFormAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserController : ControllerBase
    {
        private readonly AppDbContext _context;

        public UserController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public IActionResult CreateUser([FromBody] User user)
        {
           var con = _context.Database.GetDbConnection();
            _context.Users.Add(user);
            _context.SaveChanges();

            return Ok(new { message = "saved", db = "test", server = "172.29.57.139" });
        }


        [HttpGet]
        public IActionResult GetUsers()
        {
            var users = _context.Users.ToList();
            return Ok(users);
        }

    }
}