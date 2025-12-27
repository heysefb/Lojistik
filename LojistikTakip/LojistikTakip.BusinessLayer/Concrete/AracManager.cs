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
    public class AracManager : IAracService
    {
        IAracDal _aracDal;

        public AracManager(IAracDal aracDal)
        {
            _aracDal = aracDal;
        }

        public void TAdd(Arac t)
        
        {
            _aracDal.Insert(t);
        }
        public void TDelete(Arac t){
            _aracDal.Delete(t);
        }
        public void TUpdate(Arac t){
            _aracDal.Update(t);
        }
        public Arac TGetByID(int id){
            return _aracDal.GetByID(id);
        }
        public List<Arac> TGetList(){
            return _aracDal.GetList();
        }
        
    }
}