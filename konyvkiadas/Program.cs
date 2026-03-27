using System.Linq;
using System.Text;
using System.Text.Unicode;

namespace konyvkiadas
{
    internal class Program
    {
        static List<Kiadas> kiadasok = new List<Kiadas>();
        static void Main(string[] args)
        {

            using (StreamReader kiadas = new StreamReader("kiadas.txt"))
            {
                while (!kiadas.EndOfStream)
                {
                    string curLine = kiadas.ReadLine();
                    Kiadas newKiadas = new Kiadas(curLine);
                    kiadasok.Add(newKiadas);
                }
            }

            // kiadasok.ForEach(k =>  Console.WriteLine(k));

            Console.WriteLine("2.feladat");
            Console.WriteLine("Szerző: ");
            string inputAuthor = Console.ReadLine(); 
            int authorBookNum = kiadasok.Where(k => k.Description.Split(':')[0] == inputAuthor).Count();
            string outputAuthor = authorBookNum == 0 ? "Nem adtak ki" : $"{authorBookNum} könyvkiadás";
            Console.WriteLine(outputAuthor);

            Console.WriteLine("3.feladat:");
            //Kiadas kiadas = kiadasok.Select(k => k).Where(k => k.InstanceNum == kiadasok.Max(y => y.InstanceNum));
            int maxInstanceNum = kiadasok.Max(y => y.InstanceNum);
            Console.WriteLine($"Legnagyobb példányszám: {maxInstanceNum} előfordult {kiadasok.Count(k => k.InstanceNum == maxInstanceNum)} alkalommal");

            Console.WriteLine("4.feladat:");
            Kiadas lookingForKiadas = kiadasok.Where(k => k.Language == "kf" && k.InstanceNum >= 40000).First();
            Console.WriteLine($"{lookingForKiadas.ReleaseDateYear}/{lookingForKiadas.ReleaseDateQuarter}. {lookingForKiadas.Description}");

            Console.WriteLine("5.feladat:");

            Console.WriteLine("Év".PadRight(8), "Magyar kiadás".PadRight(16), "Magyar példányszám".PadRight(24), "Külföldi kiadás".PadRight(16), "Külföldi példányszám".PadRight(20));

            var kiadasokByYears = kiadasok.GroupBy(k => k.ReleaseDateYear);
            var KiadasokByYearsHuRelease = kiadasok.GroupBy(k => k.ReleaseDateYear);

            Console.WriteLine($"{kiadasokByYears.Where(k => k.Inst Select(k => $"{k.Key} {k.Count()}")}");

            //6.feladat: 
            //  536000
            //Legalább kétszer, nagyobb példányszámban újra kiadott könyvek: 
            //Bosnyák Viktória: A sirály a király? 
            //Owens, Delia: Ahol a folyami rákok énekelnek

        }
    }
}
