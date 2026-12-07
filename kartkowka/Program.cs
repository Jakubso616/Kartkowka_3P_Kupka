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


        }
    }
}
