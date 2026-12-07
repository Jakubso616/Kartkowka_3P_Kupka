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

        public Prezent(string nazwa, string kategoria)
        {
            this.nazwa = nazwa;
            this.kategoria = kategoria;
        }

        public override string ToString()
        {
            return nazwa+" "+ kategoria;
        }
    }
}
