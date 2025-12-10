using System.Numerics;

int[] szamok = { 4, 8, -15, 16, 23, 42, 1 };
Console.WriteLine("Összeg: "+szamok.Sum());

int osszeg = 0;
for (int i = 0; i < szamok.Length; i++)
{
    osszeg += szamok[i];
}
Console.WriteLine("Összeg ciklussal: " + osszeg);

double atlag= (double)osszeg/szamok.Length;
Console.WriteLine("Átlag: "+atlag);
Console.WriteLine("Átlag: "+szamok.Average());

int lk = int.MaxValue;
int index= -1;

for (int i = 0; i < szamok.Length; i++)
{
    if (szamok[i] < lk)
    {
        index= i;
        lk = szamok[i];
    }
}
Console.WriteLine($"A legkisebb elem a {lk}, a helye a tömbben a {index}.");

int paros = 0;
for (int i = 0; i < szamok.Length; i++) {
    if (szamok[i] % 2 == 0) paros++;
}

Console.WriteLine(String.Join("; ", szamok));
Console.Write("Mi a keresendő elem:");
int keresendo = Convert.ToInt32(Console.ReadLine());
int hely = -1;
bool megtalalt = false;
for (int i = 0; i < szamok.Length; i++)
{
    if (szamok[i] == keresendo) {
        hely = i;
        megtalalt = true;
        break;
    }
}
Console.WriteLine(hely == -1 ? "Nem tartalmazza" : $"Tartalmazza a {hely} helyen.");
Console.WriteLine(!megtalalt ? "Nem tartalmazza" : $"Tartalmazza a {hely} helyen.");