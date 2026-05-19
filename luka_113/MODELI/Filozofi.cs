using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace luka_113.MODELI
{
    public class Filozof
    {
        public int vijek;   //brojevnog tipa
        public string imeFilozofa;  //tekstualno
        public DateTime datumDodavanja;  //datum
        private string slika;   //prikaz slike
        private string fajl; //putanja do rtf fajla

        public Filozof()
        {
        }

        public Filozof(int vijek, string imeFilozofa, DateTime datumDodavanja, string slika, string fajl)
        {
            this.vijek = vijek;
            this.imeFilozofa = imeFilozofa;
            this.datumDodavanja = datumDodavanja;
            this.slika = slika;
            this.fajl = fajl;
        }

        public int Vijek
        {
            get { return vijek; }
            set { vijek = value; }

        }

        public string ImeFilozofa
        {
            get { return imeFilozofa; }
            set { imeFilozofa = value; }
        }

        public DateTime DatumDodavanja
        {
            get { return datumDodavanja; }
            set { datumDodavanja = value; }
        }

        public string Slika
        {
            get { return slika; }
            set { slika = value; }
        }

        public string Fajl
        {
            get { return fajl; }
            set { fajl = value; }
        }
    }
}
