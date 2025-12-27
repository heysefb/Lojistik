using LojistikTakip.EntityLayer.Concrete;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LojistikTakip.BusinessLayer.Abstract
{
    public interface ISoforService
    {
        void TAdd(Sofor t);
        void TDelete(Sofor t);
        void TUpdate(Sofor t);
        List<Sofor> TGetSoforListWithArac();
        List<Sofor> TGetList();
        Sofor TGetByID(int id);
    }
}