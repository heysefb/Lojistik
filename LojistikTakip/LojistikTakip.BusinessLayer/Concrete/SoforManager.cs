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
    public class SoforManager : ISoforService
    {
        ISoforDal _soforDal;
        public SoforManager(ISoforDal soforDal)
        {
            _soforDal = soforDal;
        }
        public void TAdd(Sofor t)
        {
            _soforDal.Insert(t);
        }

        public void TDelete(Sofor t)
        {
            _soforDal.Delete(t);
        }

        public Sofor TGetByID(int id)
        {
            return _soforDal.GetByID(id);
        }

        public List<Sofor> TGetList()
        {
            return _soforDal.GetList();
        }

        public void TUpdate(Sofor t)
        {
            _soforDal.Update(t);
        }
        public List<Sofor> TGetSoforListWithArac()
{
    return _soforDal.GetListWithArac();
}
    }
}