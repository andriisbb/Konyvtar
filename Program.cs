using Konyvtar;

List<Konyv> konyvek = new List<Konyv>();

if (File.Exists("konyvek.txt"))
{
    Console.WriteLine("Könyvtári kínálat");
    foreach (string sor in File.ReadAllLines("konyvek.txt"))
    {
        if (string.IsNullOrWhiteSpace(sor))
        {
            continue;
        }
        else
        {
            Konyv aktkonyv = new Konyv(sor);
            konyvek.Add(aktkonyv);
            Console.WriteLine(aktkonyv);
        }
    }
}
else
{
    Console.WriteLine("A 'konyvek.txt' fájl nem található");
}
Console.WriteLine("\nKönyvtári statisztikák");

int ossz = konyvek.Sum(x => x.KolcsonzesekSzama);
Console.WriteLine($"Összes kölcsönzés száma: {ossz} alkalom");

double atlag = konyvek.Average(x => x.Oldalszam);
Console.WriteLine($"Átlagos oldalszám: {atlag:F1} oldal");

int min = konyvek.Min(x => x.Oldalszam);
Console.WriteLine($"Legrövidebb könyv oldalszáma: {min} oldal");

int max = konyvek.Max(x => x.KolcsonzesekSzama);
Console.WriteLine($"Legtöbbször kölcsönzött könyv kölcsönzésszáma: {max} alkalom");

int db = konyvek.Count(x => x.Mufaj == "Sci-Fi");
Console.WriteLine($"Sci-Fi könyvek száma: {db} db");

bool van = konyvek.Any(x => x.Oldalszam > 1000);
Console.WriteLine($"Van 1000 oldalnál hosszabb könyv? {(van ? "Igen" : "Nem")}");

Console.WriteLine("\nOlvasási idő kalkulátor");