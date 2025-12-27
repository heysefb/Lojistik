using LojistikTakip.BusinessLayer.Abstract;
using LojistikTakip.DataAccessLayer.Abstract;
using LojistikTakip.EntityLayer.Concrete;
using System.Collections.Generic;

namespace LojistikTakip.BusinessLayer.Concrete
{
    public class TasimaManager : ITasimaService
    {
        private readonly ITasimaDal _tasimaDal;

        public TasimaManager(ITasimaDal tasimaDal)
        {
            _tasimaDal = tasimaDal;
        }

        // İsim TInsert değil TAdd oldu
        public void TAdd(Tasima t)
        {
            _tasimaDal.Insert(t); // DAL tarafında hala Insert olabilir, sorun yok.
        }

        public void TDelete(Tasima t)
        {
            _tasimaDal.Delete(t);
        }

        // İsim TGetById değil TGetByID oldu (Büyük ID)
        public Tasima TGetByID(int id)
        {
            return _tasimaDal.GetByID(id); // DAL tarafındaki isme dikkat et
        }

        public List<Tasima> TGetList()
        {
            return _tasimaDal.GetList();
        }

        public List<Tasima> TGetListWithDetaylar()
        {
            return _tasimaDal.GetListWithDetaylar();
        }

        public void TUpdate(Tasima t)
        {
            _tasimaDal.Update(t);
        }
    }
}