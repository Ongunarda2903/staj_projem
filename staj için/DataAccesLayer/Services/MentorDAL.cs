using Microsoft.EntityFrameworkCore;
using staj_için.Data;
using staj_için.DataAccesLayer.Repositories;
using staj_için.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace staj_için.DataAccessLayer.Services
{
    public class MentorDAL : IMentorDAL
    {
        private readonly AppDbContext _ctx;
        public MentorDAL(AppDbContext ctx) => _ctx = ctx;

        public async Task<IEnumerable<Mentorler>> GetirMentorler()
        {
            return await _ctx.Mentorler.ToListAsync(); // DbSet adın “Mentorler” ise
        }
    }
}
