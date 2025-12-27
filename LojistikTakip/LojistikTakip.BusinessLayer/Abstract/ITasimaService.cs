using LojistikTakip.EntityLayer.Concrete;
using System.Collections.Generic;

namespace LojistikTakip.BusinessLayer.Abstract
{
    public interface ITasimaService 
    {// CRUD İşlemlerini tek tek elle yazıyoruz (Miras yok!)
        void TAdd(Tasima t);       // TInsert yerine TAdd kullanmışsın
        void TDelete(Tasima t);
        void TUpdate(Tasima t);
        List<Tasima> TGetList();
        Tasima TGetByID(int id);   // Id değil ID kullanmışsın

        // Bizim özel metodumuz
        List<Tasima> TGetListWithDetaylar();
    }
}