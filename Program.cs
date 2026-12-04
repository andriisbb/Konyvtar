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
//LinQ műveletek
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

//C Interaktív
Console.WriteLine("\nOlvasási idő kalkulátor");

Console.Write("Add meg a keresett műfajt (pl. Sci-Fi, Fantasy, Történelmi): ");
string keresett = Console.ReadLine();

Console.Write("Hány oldalt olvasol el egy óra alatt? ");
if (int.TryParse(Console.ReadLine(), out int oldalora) && oldalora>0)
{
    bool talalat = false;
    foreach(Konyv k in konyvek)
    {
        if (k.MufajEgyezik(keresett))
        {
            talalat = true;
            Console.WriteLine($"- {k.Szerzo}: {k.Cim} ({k.Oldalszam} oldal) -> Becsült idő: {k.BecsultOlvasasiIdoPercben(oldalora)} perc");
        }
    }
    if (!talalat)
    {
        Console.WriteLine("Nincs ilyen műfajú könyv");
    }
}

//D, szűrés, kiírás
List<string> kiir = new List<string>();

foreach(Konyv k in konyvek)
{
    if(k.KolcsonzesekSzama > 40)
    {
        kiir.Add(k.ToString());
    }
}
int kiirdb = kiir.Count;
if (kiirdb> 0)
{
    File.WriteAllLines("nepszeru_konyvek.txt", kiir);
}
Console.WriteLine($"\nSikeresen elmentve {kiirdb} db népszerű könyv a 'nepszeru_konyvek.txt' fájlba.");