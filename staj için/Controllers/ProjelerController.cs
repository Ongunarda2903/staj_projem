using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using staj_için.BussinessLayer.Repositories;
using staj_için.Data;
using staj_için.DataAccesLayer.Repositories;

namespace staj_için.Controllers  // ← Proje namespace'in
{
    [ApiController]
    [Route("api/[controller]")]  // => /api/Projeler
    public class ProjelerController : ControllerBase
    {
        private readonly IProjectBL projectBL; // BL

        public ProjelerController(IProjectBL projectService)
        {
            this.projectBL = projectService;
        }

        [HttpGet("get_all")]
        public async Task<IActionResult> GetAll()
        {
            var list = await projectBL.GetAllProjects();
            if (list.Any())
            {
                return Ok(list);
            }
            else
            {
                return BadRequest();
            }
        }
    }
}
