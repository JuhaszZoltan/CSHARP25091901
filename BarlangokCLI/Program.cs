using System.Text;

const string BarlangokFile = "..\\..\\..\\resources\\barlangok.txt";
List<Barlang> barlangok = [];
using StreamReader sr = new(BarlangokFile, Encoding.UTF8);
_ = sr.ReadLine();
while (!sr.EndOfStream) barlangok.Add(new(sr.ReadLine()!));

Console.WriteLine($"4. feladat: Barlangok száma: {barlangok.Count}");

var f5 = barlangok
    .Where(b => b.Telepules.StartsWith("Miskolc"))
    .Average(b => b.Melyseg);
Console.WriteLine($"5. feladat: miskolci barlanbgok átlagos mélysége: {f5:0.000} m");

Console.Write("6. feladat: kérem a védettségi szintet: ");
string f6k = Console.ReadLine()!;
var f6 = barlangok.Where(b => b.Vedettseg == f6k)
    .MaxBy(b => b.Hossz);
if (f6 is not null) Console.WriteLine(f6);
else Console.WriteLine("\tNincs ilyen védettségi szentű barlang az adatok között!");

var f7gs = barlangok.GroupBy(b => b.Vedettseg);
Console.WriteLine("7. feladat: Statisztika");
foreach (var grp in f7gs)
    Console.WriteLine($"\t{(grp.Key + ":").PadRight(30, '-')}> {grp.Count(),3} db");