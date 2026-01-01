using System;

class Program
{
    static void Main()
    {
        Random rand = new Random();

        // ===== ЗАВДАННЯ 1 =====
        Console.WriteLine("Task 1:");
        int[] arr1 = { 1, 2, 2, 3, 4, 5, 5, 6 };

        int even = 0;
        int odd = 0;
        int unique = 0;

        for (int i = 0; i < arr1.Length; i++)
        {
            if (arr1[i] % 2 == 0)
                even++;
            else
                odd++;

            bool isUnique = true;
            for (int j = 0; j < arr1.Length; j++)
            {
                if (i != j && arr1[i] == arr1[j])
                {
                    isUnique = false;
                    break;
                }
            }
            if (isUnique)
                unique++;
        }

        Console.WriteLine("Even: " + even);
        Console.WriteLine("Odd: " + odd);
        Console.WriteLine("Unique: " + unique);
        Console.WriteLine();

        // ===== ЗАВДАННЯ 2 =====
        Console.WriteLine("Task 2:");
        Console.Write("Enter number: ");
        int x = int.Parse(Console.ReadLine());

        int countLess = 0;
        for (int i = 0; i < arr1.Length; i++)
        {
            if (arr1[i] < x)
                countLess++;
        }

        Console.WriteLine("Numbers less than " + x + ": " + countLess);
        Console.WriteLine();

        // ===== ЗАВДАННЯ 3 =====
        Console.WriteLine("Task 3:");
        int[] A = new int[5];
        double[,] B = new double[3, 4];

        Console.WriteLine("Enter 5 numbers for array A:");
        for (int i = 0; i < 5; i++)
            A[i] = int.Parse(Console.ReadLine());

        for (int i = 0; i < 3; i++)
            for (int j = 0; j < 4; j++)
                B[i, j] = rand.Next(1, 10);

        Console.WriteLine("Array A:");
        for (int i = 0; i < 5; i++)
            Console.Write(A[i] + " ");
        Console.WriteLine();

        Console.WriteLine("Array B:");
        for (int i = 0; i < 3; i++)
        {
            for (int j = 0; j < 4; j++)
                Console.Write(B[i, j] + " ");
            Console.WriteLine();
        }

        double max = A[0];
        double min = A[0];
        double sum = 0;
        double product = 1;
        int sumEvenA = 0;
        double sumOddColsB = 0;

        for (int i = 0; i < 5; i++)
        {
            sum += A[i];
            product *= A[i];
            if (A[i] > max) max = A[i];
            if (A[i] < min) min = A[i];
            if (A[i] % 2 == 0) sumEvenA += A[i];
        }

        for (int i = 0; i < 3; i++)
        {
            for (int j = 0; j < 4; j++)
            {
                sum += B[i, j];
                product *= B[i, j];
                if (B[i, j] > max) max = B[i, j];
                if (B[i, j] < min) min = B[i, j];
                if (j % 2 != 0) sumOddColsB += B[i, j];
            }
        }

        Console.WriteLine("Max: " + max);
        Console.WriteLine("Min: " + min);
        Console.WriteLine("Sum: " + sum);
        Console.WriteLine("Product: " + product);
        Console.WriteLine("Sum of even elements in A: " + sumEvenA);
        Console.WriteLine("Sum of odd columns in B: " + sumOddColsB);
        Console.WriteLine();

        // ===== ЗАВДАННЯ 4 =====
        Console.WriteLine("Task 4:");
        int[,] M = new int[5, 5];

        int minVal, maxVal;
        int minPos = 0, maxPos = 0;
        int index = 0;

        for (int i = 0; i < 5; i++)
        {
            for (int j = 0; j < 5; j++)
            {
                M[i, j] = rand.Next(-100, 101);
                Console.Write(M[i, j] + "\t");
            }
            Console.WriteLine();
        }

        minVal = maxVal = M[0, 0];

        index = 0;
        for (int i = 0; i < 5; i++)
        {
            for (int j = 0; j < 5; j++)
            {
                if (M[i, j] < minVal)
                {
                    minVal = M[i, j];
                    minPos = index;
                }
                if (M[i, j] > maxVal)
                {
                    maxVal = M[i, j];
                    maxPos = index;
                }
                index++;
            }
        }

        int start = Math.Min(minPos, maxPos);
        int end = Math.Max(minPos, maxPos);
        int sumBetween = 0;

        index = 0;
        for (int i = 0; i < 5; i++)
            for (int j = 0; j < 5; j++)
            {
                if (index > start && index < end)
                    sumBetween += M[i, j];
                index++;
            }

        Console.WriteLine("Sum between min and max: " + sumBetween);
        Console.WriteLine();

        // ===== ЗАВДАННЯ 5 =====
        Console.WriteLine("Task 5:");
        int countDiff = 0;

        for (int i = 0; i < arr1.Length; i++)
        {
            if (arr1[i] - minVal == 5 || minVal - arr1[i] == 5)
                countDiff++;
        }

        Console.WriteLine("Elements different from min by 5: " + countDiff);
    }
}
