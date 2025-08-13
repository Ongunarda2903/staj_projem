using staj_için.Models;

namespace staj_için.BussinessLayer.Repositories
{
    public interface IProjectBL
    {
        public Task<IEnumerable<Projeler>> GetAllProjects();
    }
}
