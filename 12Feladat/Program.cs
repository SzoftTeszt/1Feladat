int[] tomb = new int[150];

Random rnd = new Random();

for (int i = 0; i < tomb.Length; i++)
{
    tomb[i] = rnd.Next(1,101);
}
Console.WriteLine(String.Join(",",tomb));

int db = 0;

for (int i = 0; i < tomb.Length; i++) { 
    bool kozott= tomb[i]>=10 && tomb[i]<=50;
    bool paros= tomb[i]%2==0;
    if (paros && kozott) db++;
}

Console.WriteLine("db: "+db);