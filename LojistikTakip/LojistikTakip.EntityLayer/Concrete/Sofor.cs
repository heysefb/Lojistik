using System;
using System.Security.Cryptography.X509Certificates;

namespace LojistikTakip.EntityLayer.Concrete
{
    public class Sofor
    {
        public int SoforID { get; set; }
        public string Ad { get; set; }
        public string Soyad { get; set; }
        public string EhliyetTipi { get; set; }
        public bool MusaitMi { get; set; }

        public int? AracId {get; set;}

        public virtual Arac? Arac { get; set; }

    }
}