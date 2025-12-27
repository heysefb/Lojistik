using LojistikTakip.BusinessLayer.Abstract;
using LojistikTakip.DataAccessLayer.Abstract;
using LojistikTakip.EntityLayer.Concrete;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LojistikTakip.BusinessLayer.Concrete
{
    public class MusteriManager : IMusteriService
    {
        IMusteriDal _musteriDal;
        public MusteriManager(IMusteriDal musteriDal)
        {
            _musteriDal = musteriDal;
        }

        public void TAdd(Musteri t)
        {
            _musteriDal.Insert(t);
        }

        public void TDelete(Musteri t)
        {
            _musteriDal.Delete(t);
        }

        public Musteri TGetByID(int id)
        {
            return _musteriDal.GetByID(id);
        }

        public List<Musteri> TGetList()
        {
            return _musteriDal.GetList();
        }

        public void TUpdate(Musteri t)
        {
            _musteriDal.Update(t);
        }
    }
}