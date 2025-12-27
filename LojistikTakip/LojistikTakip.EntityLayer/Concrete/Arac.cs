using System;
using System.Collections.Generic;
using System.ComponentModel;

namespace LojistikTakip.EntityLayer.Concrete
{
    public class Arac
{
    public int AracId {get; set;}
    public string Plaka {get; set;}
    public string MarkaModel {get;set;}
    public string AracTipi {get;set;}
    public string GerekenEhliyet {get;set;}
    public double KapasiteKG {get;set;}
    public virtual List<Sofor>? Sofors { get; set; }
    public string Enlem { get; set; }  
    public string Boylam { get; set; } 
    public string? Durum { get; set; } // Örn: "Normal", "Arıza", "Kaza"
    public string? SonMesaj { get; set; } 
    public int Guncelkm { get; set; }
    public int SonBakimkm { get; set; }
    public int BakimArasi { get; set; }=5000;
    public int BakimKalanKm=>(SonBakimkm+BakimArasi)-Guncelkm;
}
}