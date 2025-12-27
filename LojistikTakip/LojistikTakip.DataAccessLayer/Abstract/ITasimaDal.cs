using LojistikTakip.DataAccessLayer.Concrete;
using LojistikTakip.EntityLayer.Concrete;
namespace LojistikTakip.DataAccessLayer.Abstract
{
    public interface ITasimaDal : IGenericDal<Tasima>
    {
        List<Tasima> GetListWithDetaylar();
    }
}