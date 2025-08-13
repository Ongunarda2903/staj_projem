using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using staj_için.BussinessLayer.Repositories;
using staj_için.BussinessLayer.Services;
using staj_için.Data;
using staj_için.DataAccesLayer.Repositories;

namespace staj_için.Controllers  // ← Proje namespace'in
{
    [ApiController]
    [Route("api/[controller]")]  // => /api/Projeler
    public class MentorController : ControllerBase
    {
        private readonly IMentorBL MentorBL; // BL

        public MentorController(IMentorBL MentorService)
        {
            this.MentorBL = MentorService;
        }

        [HttpGet("get_all")]
        public async Task<IActionResult> GetAll()
        {
            var list = await MentorBL.GetAllMentors();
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
