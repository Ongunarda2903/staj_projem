using staj_için.BussinessLayer.Repositories;
using staj_için.DataAccesLayer.Repositories;
using staj_için.DataAccessLayer.Services;
using staj_için.Models;

namespace staj_için.BussinessLayer.Services
{
    public class MentorBL : IMentorBL
    {
        private readonly IMentorDAL _mentorDAL;
        public MentorBL(IMentorDAL mentorDAL)
        {
            this._mentorDAL = mentorDAL;
        }
        public Task<IEnumerable<Mentorler>> GetAllMentors()
        {
            var MentorList = _mentorDAL.GetirMentorler();
            return MentorList;
        }

    }
}
