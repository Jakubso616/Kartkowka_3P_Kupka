using System;
using System.Collections.Generic;
using System.Text;
// projekt dodaj klase zamieniamy internal na public 
namespace kartkowka
{
    public class Prezent
    {
        private String nazwa;
        private String kategoria;
        public static int ilePrezentow = 0;

        public Prezent(string nazwa, string kategoria)
        {
            this.nazwa = nazwa;
            this.kategoria = kategoria;
            ilePrezentow++;
        }

        public override string ToString()
        {
            return nazwa+" "+ kategoria;
        }
    }
}
