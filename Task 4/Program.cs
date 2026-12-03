namespace Task_4;

class Program
{
    static void Main(string[] args)
    {
        int[,] matrix =
        {
            { 5, 1, 2, 8 },
            { 3, 7, 4, 1 },
            { 6, 2, 9, 0 },
            { 1, 4, 3, 2 }
        };

        int sum = 0;
        Console.Write("Diagonal: ");

        for (int i = 0; i < matrix.GetLength(0); i++)
        {
            Console.Write(matrix[i, i] + " ");
            sum += matrix[i, i];
        }
        Console.WriteLine();
        Console.WriteLine("Sum: " + sum);
    }
}