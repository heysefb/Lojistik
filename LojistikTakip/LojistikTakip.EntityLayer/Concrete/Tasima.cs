using System;

namespace LojistikTakip.EntityLayer.Concrete
{
    public class Tasima
    {
        public int TasimaID { get; set; }
        public string YukTanim { get; set; }
        public int Agirlik { get; set; }
        public string BaslangicNoktasi { get; set; }
        public string BitisNoktasi { get; set; }
        public DateTime Tarih { get; set; }
        public string IslemDurumu { get; set; }
        public decimal Fiyat { get; set; }
        public int MusteriID { get; set; }
        public virtual Musteri Musteri { get; set; }
        public decimal Masraflar {get; set;}
        public DateTime? YuklemeZamani { get; set; }
        public DateTime? YolaCikisZamani { get; set; }
        public DateTime? TeslimZamani { get; set; }

        public int? SoforID { get; set; }
        public virtual Sofor Sofor { get; set; }
        
    }
}