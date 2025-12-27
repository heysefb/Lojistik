using System.ComponentModel.DataAnnotations;

namespace LojistikTakip.EntityLayer.Concrete
{
    public class Admin
    {
        [Key]
        public int AdminID { get; set; }

        [StringLength(20)]
        public string KullaniciAdi { get; set; }

        [StringLength(20)]
        public string Sifre { get; set; }
        public string AdSoyad { get; set; }
    }
}