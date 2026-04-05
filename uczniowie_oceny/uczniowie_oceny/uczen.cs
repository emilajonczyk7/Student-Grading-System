using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace uczniowie_oceny
{
    internal class Uczen
    {
        public string Imie {  get; set; }
        public int Polski { get; set; }
        public int Matematyka { get; set; }
        public int Historia { get; set; }


        public Uczen (string imie, int polski, int matematyka, int historia)
        {
            Imie = imie;
            Polski = polski;
            Matematyka = matematyka;
            Historia = historia;
        }
    }
}
