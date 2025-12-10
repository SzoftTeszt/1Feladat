int[,] matrix = {
    { 1, 2, 3 },
    { 4, 5, 6 },
    { 7, 8, 9 } };
//int[,,] matrix = {
//    {
//        { 1, 2, 3, 6 },
//        { 4, 5, 6 , 6},
//        { 7, 8, 9, 10 } 
//    },
//    {
//        { 1, 2, 3, 6 },
//        { 4, 5, 6 , 6},
//        { 7, 8, 9, 10 } 
//    }
//}; 
//Console.WriteLine(matrix[0, 0]);
//Console.WriteLine(matrix[1, 2]);
//Console.WriteLine(matrix[2, 2]);
Console.WriteLine(matrix.Length);
Console.WriteLine(matrix.Rank);
Console.WriteLine(matrix.GetLength(0));
Console.WriteLine(matrix.GetLength(1));
//Console.WriteLine(matrix.GetLength(2));

for (int i = 0; i < matrix.GetLength(0); i++) 
{
    for (int j = 0; j < matrix.GetLength(1); j++)
        Console.Write(matrix[i, j] + ", ");
    Console.WriteLine();
}
Console.WriteLine();
Console.WriteLine("Főátló: ");
for (int i = 0; i < matrix.GetLength(0); i++)
{
    Console.Write(matrix[i, i]+", ");
}

Console.WriteLine();
Console.WriteLine("Mellékátló: ");
for (int i = 0; i < matrix.GetLength(0); i++)
{
    Console.Write(matrix[i, 2-i]+", ");
}


//0=>0,2
//1=>1,1
//2=>2,0