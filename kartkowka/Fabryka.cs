using System;
using System.Collections.Generic;
using System.Text;

namespace kartkowka
{
    public class Fabryka
    {
        public List<Prezent> wszystkieprezenty;

        public Fabryka()
        {
            wszystkieprezenty = new List<Prezent>();
        }

        public void dodajPrezent(Prezent prezent)
        {
            wszystkieprezenty.Add(prezent);
        }
        public void oddajPrezentDziecku(Prezent prezent)
        {
            wszystkieprezenty.Remove(prezent);
        }

        public void wypiszWszystkiePrezenty()
        {
            foreach (Prezent prezent in wszystkieprezenty)
            {
                Console.WriteLine(prezent.ToString());
            }
        }
    }
}
