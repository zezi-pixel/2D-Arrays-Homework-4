namespace Task_2;

class Program
{
    static void Main(string[] args)
    {
        int[,] matrix =
        {
            { 4, 7, 1 },
            { 2, 0, 8 },
            { 9, 3, 5 },
            { 6, 1, 2 }
        };
        for (int row = 0; row < matrix.GetLength(0); row++)
        {
            for (int col = 0; col < matrix.GetLength(1); col++)
            {
                Console.Write(matrix[row, col] + " ");
            }

            Console.WriteLine();
        }

        Console.Write("Column sums: ");

        for (int col = 0; col < matrix.GetLength(1); col++)
        {
            int sum = 0;

            for (int row = 0; row < matrix.GetLength(0); row++)
            {
                sum += matrix[row, col];
            }

            Console.Write(sum + " ");
        }
    }
}

