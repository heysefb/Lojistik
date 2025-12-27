using LojistikTakip.DataAccessLayer.Abstract;
using LojistikTakip.EntityLayer.Concrete;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LojistikTakip.DataAccessLayer.Abstract   
{
    public interface ISoforDal:IGenericDal<Sofor>
    {
        List<Sofor> GetListWithArac();
    }
}