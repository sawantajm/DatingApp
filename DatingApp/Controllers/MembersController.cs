using DatingApp.Data;
using DatingApp.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace DatingApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MembersController : ControllerBase
    {
        private readonly AppDbContext _context;
        public MembersController(AppDbContext appDbContext)
        {
            _context = appDbContext;
        }
        [HttpGet]
        public async Task<ActionResult<IReadOnlyList<AppUser>>> GetMemberdata()
        {
            var member = await _context.AppUsers.ToListAsync();
            return member;
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<AppUser>> GetMemberdata(string id)
        {
            var member = await _context.AppUsers.FindAsync(id);
            if(member == null)
            {
                return NotFound();
            }
            else
            {
                return member;
            }

          
        }

    }
}
