using System;
using System.ComponentModel.DataAnnotations;

namespace LojistikTakip.EntityLayer.Concrete
{
    public class Bildirim
    {
        [Key]
        public int BildirimID { get; set; }

        public string Baslik { get; set; } // Örn: Acil Durum
        public string Aciklama { get; set; } // Örn: 34 ABC 12 plakalı araçta lastik patladı.
        public string Tur { get; set; } // Örn: Kaza, Arıza, Gecikme
        public DateTime Tarih { get; set; }
        public bool OkunduMu { get; set; } // Admin bunu gördü mü?
    }
}