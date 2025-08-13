using staj_için.Models;
using System.Collections.Generic;
namespace staj_için.DataAccesLayer.Repositories
{
    public interface IMentorDAL
    {
        public Task<IEnumerable<Mentorler>> GetirMentorler();
    }
}
