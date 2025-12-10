// See https://aka.ms/new-console-template for more information
Console.Write("Ad meg az elemek számát: ");
int n = int.Parse(Console.ReadLine());

int[] szamok = new int[n];
for (int i = 0; i < szamok.Length; i++)
{
    Console.Write($"Adja meg a(z) {i + 1}. számot: ");
    szamok[i] = int.Parse(Console.ReadLine());
}

for (int i = 0; i < szamok.Length; i++)
{
    Console.Write(szamok[i] + " ");
}