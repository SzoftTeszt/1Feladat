// See https://aka.ms/new-console-template for more information
Console.WriteLine(args.Length);

int osszeg = 0;

for (int i = 0; i < args.Length; i++)
{
    osszeg += int.Parse(args[i]);
}

Console.WriteLine("Összeg: " + osszeg);