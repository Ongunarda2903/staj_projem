using staj_için.BussinessLayer.Repositories;
using staj_için.DataAccesLayer.Repositories;
using staj_için.Models;

namespace staj_için.BussinessLayer.Services
{
    public class ProjectBL : IProjectBL
    {
        private readonly IProjectDAL _projectDAL;
        public ProjectBL(IProjectDAL projectDAL)
        {
            this._projectDAL = projectDAL;
        }
        public Task<IEnumerable<Projeler>> GetAllProjects()
        {
            var projectList = _projectDAL.GetirProjeler();
            return projectList;
        }
    }
}
