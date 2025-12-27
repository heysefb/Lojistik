using LojistikTakip.DataAccessLayer.Abstract;
using LojistikTakip.EntityLayer.Concrete;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LojistikTakip.DataAccessLayer.Concrete
{
    public class EfAdminDal : GenericRepository<Admin>, IAdminDal
    {
    }
}