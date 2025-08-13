using staj_için.Models;
using System.Collections.Generic;
namespace staj_için.DataAccesLayer.Repositories
{
    public interface IProjectDAL
    {
        public Task<IEnumerable<Projeler>> GetirProjeler();
    }
}
