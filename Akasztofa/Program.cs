string szo = "cica";
char[] betuk = szo.ToCharArray();
char[] kitalalt = new char[betuk.Length];
Console.Clear();
Console.Write("          Akasztófa");
Array.Fill(kitalalt, '*');
//for (int i = 0; i < tipp.Length; i++) tipp[i] = '*';
do
{
    Console.SetCursorPosition(1, 4);
    Console.Write("Tippelj egy betűt:");
    var tipp = Console.ReadKey(true);

    for (int i = 0; i < betuk.Length; i++)
    {
        if (betuk[i] == tipp.KeyChar)
            kitalalt[i] = betuk[i];
    }
    Console.SetCursorPosition(1, 2);
    Console.WriteLine(String.Join("", kitalalt));
} while (String.Join("", betuk) != String.Join("", kitalalt));

//Console.WriteLine(szo[1]);
//szo[1]= 'x'; //nem módosítható a string egy karaktere
