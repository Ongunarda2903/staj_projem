using staj_için.Models;

namespace staj_için.BussinessLayer.Repositories
{
    public interface IMentorBL
    {
        public Task<IEnumerable<Mentorler>> GetAllMentors();
    }
}
