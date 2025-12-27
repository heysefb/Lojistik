using LojistikTakip.EntityLayer.Concrete;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LojistikTakip.BusinessLayer.Abstract
{
    public interface IAracService
    {
        void TAdd(Arac t);
        void TDelete(Arac t);
        void TUpdate(Arac t);
        List<Arac> TGetList();
        Arac TGetByID(int id);
    }
}