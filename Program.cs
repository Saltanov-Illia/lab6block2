using System;
using System.Text;

namespace lab6_block1
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.Write("Введіть розмір квадратної матриці матриці (одне число): ");
            int scale = int.Parse(Console.ReadLine());
            int[,] matrix = new int[scale, scale];

            for (int i = 0; i < scale; i++)
            {
                for (int k = 0; k < scale; k++)
                {
                    matrix[i, k] = int.Parse(Console.ReadLine());
                }
            }

            int maxRow = MaxElementRow(matrix);

            for (int j = 0; j < scale; j++)
            {
                int temp = matrix[j, j];
                matrix[j, j] = matrix[maxRow, j];
                matrix[maxRow, j] = temp;
            }

            for (int i = 0; i < scale; i++)
            {
                for (int j = 0; j < scale; j++)
                {
                    Console.Write(matrix[i, j] + "\t");
                }
                Console.WriteLine();
            }
        }
        
        static int MaxElementRow(int[,] matrix)
        {
            int max = matrix[0, 0];
            int currRow = 0;

            for (int i = 0; i < matrix.GetLength(0); i++)
            {
                for (int j = 0; j < matrix.GetLength(1); j++)
                {
                    if (max < matrix[i, j])
                    {
                        max = matrix[i, j];
                        currRow = i;
                    } 
                }
            }
            
            return currRow;
        }
    }
}