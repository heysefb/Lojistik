using LojistikTakip.DataAccessLayer.Abstract;
using LojistikTakip.EntityLayer.Concrete;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LojistikTakip.DataAccessLayer.Concrete
{
    public class EfSoforDal : GenericRepository<Sofor>, ISoforDal
    {
        public List<Sofor> GetListWithArac()
    {
        using (var c = new Context())
        {
            // Şoförleri getirirken yanına Aracı da (Include) ekle diyoruz
            return c.Sofors.Include(x => x.Arac).ToList();
        }
    }
    }
}