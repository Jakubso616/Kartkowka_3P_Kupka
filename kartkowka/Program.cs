namespace kartkowka
{
    public class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");

            Prezent prezent = new Prezent("Civolution", "Gra planszowa");
            Prezent prezent2 = new Prezent("Klocki", "Zabawka");
            Prezent prezent3 = new Prezent("Słuchawki", "Elektronika");
            Console.WriteLine(prezent.ToString());

            Fabryka fabryka = new Fabryka();
            fabryka.dodajPrezent(prezent);
            fabryka.dodajPrezent(prezent2);
            fabryka.dodajPrezent(prezent3);
            fabryka.wypiszWszystkiePrezenty();

            Dziecko dziecko = new Dziecko ("Jan", "Rzeźnik");
            Console.WriteLine("przed mikołajkami");
            dziecko.dodajPrezentDoListy(prezent);
            dziecko.wypiszWszystko();
            Console.WriteLine("po mikołajkach");
            dziecko.otrzymajPrezent(prezent);
            fabryka.oddajPrezentDziecku(prezent);
            dziecko.otrzymajPrezent(prezent2);
            fabryka.oddajPrezentDziecku(prezent2);
            Console.WriteLine("W fabryce mamy" + fabryka.wszystkieprezenty.Count()+"prezentów");


            //STATIC
            //policz ile jest prezentów jest utworzonych 
            /*policz ile jest prezentow w fabryce */
            //zablokuj możliwosc tworzenia obiektow klasy Osoba 
            //ABSTRACT


        }
    }
}
