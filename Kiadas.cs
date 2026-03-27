using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp7
{
    internal class Kiadas
    {
        private int ev, negyedev, peldanyszam;
        private string eredet, leiras;

        public int Ev { get => ev; set => ev = value; }
        public int Negyedev { get => negyedev; set => negyedev = value; }
        public string Eredet { get => eredet; set => eredet = value; }
        public string Leiras { get => leiras; set => leiras = value; }
        public int Peldanyszam { get => peldanyszam; set => peldanyszam = value; }

        public Kiadas(string sor)
        {
            string[] t = sor.Split(';');
            this.ev = int.Parse(t[0]);
            this.negyedev = int.Parse(t[1]);
            this.eredet = t[2];
            this.leiras = t[3];
            this.peldanyszam = int.Parse(t[4]);
        }
    }
}
