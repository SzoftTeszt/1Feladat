
int[] eredeti = { 4, 8, -15, 16, 23, 42, 1 };
int[] forditott = new int[eredeti.Length];


for (int i = eredeti.Length-1; i>=0; i--)
{
    forditott[eredeti.Length - 1 - i] = eredeti[i];
}

Console.WriteLine("Eredeti: " + String.Join(", ", eredeti));
Console.WriteLine("Fordított: " + String.Join(", ", forditott));
Console.WriteLine("Fordított: " + String.Join(", ", eredeti.Reverse()));
