using System;
using System.Collections.Generic;
using System.Text;

namespace kartkowka
{
    public class Dziecko:Osoba
    {
        public List<Prezent> listdoSwMikolaja;
        public List<Prezent> listOtrzymanychPrezentow;

        public Dziecko(string imie, string nazwisko) : base(imie, nazwisko)
        {
            listdoSwMikolaja = new List<Prezent>();
            listOtrzymanychPrezentow = new List<Prezent>();
        }
        public void dodajPrezentDoListy(Prezent prezent)
        {
            listdoSwMikolaja.Add(prezent);
        }
        public void otrzymajPrezent(Prezent prezent)
        {
            if(listdoSwMikolaja.Contains(prezent))
            {
                
               listdoSwMikolaja.Remove(prezent);
            }
            listOtrzymanychPrezentow.Add(prezent);

        }
    }
}
