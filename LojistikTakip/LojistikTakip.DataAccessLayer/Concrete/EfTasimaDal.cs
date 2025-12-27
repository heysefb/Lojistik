using LojistikTakip.DataAccessLayer.Abstract;
using LojistikTakip.DataAccessLayer.Concrete;
using LojistikTakip.EntityLayer.Concrete;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;

namespace LojistikTakip.DataAccessLayer.EntityFramework
{
    public class EfTasimaDal : GenericRepository<Tasima>, ITasimaDal
    {
        public List<Tasima> GetListWithDetaylar()
        {
            using (var c = new Context())
            {
                // DİKKAT: Tablo ismini senin düzelttiğin gibi 'Tasimas' olarak yazdım.
                return c.Tasimas
                    .Include(x => x.Musteri)  
                    .Include(x => x.Sofor)    
                    .ThenInclude(y => y.Arac) 
                    .ToList();
            }
        }
    }
}