using ExchangeApp.API.Data;
using ExchangeApp.API.Models.Entities;

namespace ExchangeApp.API.Services
{
    public class AdvertService
    {
        private readonly ApplicationDbContext _db;

        public AdvertService(ApplicationDbContext db)
        {
            _db = db;
        }
        public List<Advert> GetAll() // мб потом добавить рекомендации
        {
            List<Advert> adverts = new List<Advert>();
            adverts = _db.Adverts.ToList();
            return adverts;
        }
        public Advert GetAllWithData() 
        {
            Advert advert = _db.Adverts.FirstOrDefault();
            return advert;
        }
    }
}
