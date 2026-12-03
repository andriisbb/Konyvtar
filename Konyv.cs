using System;
using System.Collections.Generic;
using System.Text;

namespace Konyvtar
{
    public class Konyv
    {
        public string Kod { get; set; }
        public string Cim { get; set; }
        public string Szerzo { get; set; }
        public string Mufaj { get; set; }
        public int Oldalszam { get; set; }
        public int KolcsonzesekSzama{ get; set; }

        public Konyv(string sor)
        {
            string[] adatok = sor.Split(';');
            Kod = adatok[0];
            Cim = adatok[1];
            Szerzo = adatok[2];
            Mufaj = adatok[3];
            Oldalszam =int.Parse( adatok[4]);
            KolcsonzesekSzama = int.Parse(adatok[5]);

        }
        public int BecsultOlvasasiIdoPercben(int oldalPerOra)
        {
            return (int)((double)Oldalszam / oldalPerOra * 60);
        }
        public bool MufajEgyezik(string keresettMufaj)
        {
            return Mufaj.ToLower() == keresettMufaj.ToLower();
        }
        public override string ToString()
        {
            return $"[{Kod}] {Szerzo}: {Cim} ({Mufaj}) - {Oldalszam} oldal | Kölcsönözve: {KolcsonzesekSzama} alkalommal";
        }
        
    }
}
