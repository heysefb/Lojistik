using LojistikTakip.EntityLayer.Concrete;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LojistikTakip.BusinessLayer.Abstract
{
   public interface IMusteriService
    {
        void TAdd(Musteri t);
        void TDelete(Musteri t);
        Musteri TGetByID(int id);
        List<Musteri> TGetList();
        void TUpdate(Musteri t);
    }
}