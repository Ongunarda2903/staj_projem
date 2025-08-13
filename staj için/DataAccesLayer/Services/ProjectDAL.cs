using Microsoft.EntityFrameworkCore;
using staj_için.Data;
using staj_için.DataAccesLayer.Repositories;
using staj_için.Models;

namespace staj_için.DataAccesLayer.Services
{
    public class ProjectDAL : IProjectDAL
    {
        private readonly AppDbContext _db; // ← DbContext sınıf adın farklıysa değiştir
        public ProjectDAL(AppDbContext db) => _db = db; 
        public async Task<IEnumerable<Projeler>> GetirProjeler()
        {
            return await _db.Projeler.Take(50).ToListAsync();
        }
    }
}
