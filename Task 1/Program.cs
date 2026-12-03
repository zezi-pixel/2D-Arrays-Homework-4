namespace _2D_Arrays_Homework_4;

class Program
{
    static void Main(string[] args)
    {
        int[,] matrix =
        {
            { 1, 2, 3, 4 },
            { 6, -5, 10, 0 },
            { 3, 3, 3, 3 }
        };
        
        for (int row = 0; row < matrix.GetLength(0); row++)
        {
            int sum = 0;

            for (int col = 0; col < matrix.GetLength(1); col++)
            {
                Console.Write(matrix[row, col] + " ");
                sum += matrix[row, col];
            }
            Console.WriteLine("= " + sum);
        }

    }
}