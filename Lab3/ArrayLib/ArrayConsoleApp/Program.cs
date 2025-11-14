using System;
using ArrayLib;

class Program
{
    static OneDimArray ReadArrayFromConsole(string name)
    {
        Console.Write($"Введите размер массива {name}: ");
        int size = int.Parse(Console.ReadLine() ?? "0");
        OneDimArray arr = new OneDimArray(size);

        double[] values = new double[size];
        for (int i = 0; i < size; i++)
        {
            Console.Write($"Введите элемент [{i}]: ");
            values[i] = double.Parse(Console.ReadLine() ?? "0");
        }

        arr.SetValues(values);
        return arr;
    }

    static void Main()
    {
        OneDimArray A = ReadArrayFromConsole("A");
        OneDimArray B = ReadArrayFromConsole("B");
        OneDimArray C = ReadArrayFromConsole("C");

        Console.WriteLine("\nМассив A:");
        Console.WriteLine(A);
        Console.WriteLine("Массив B:");
        Console.WriteLine(B);
        Console.WriteLine("Массив C:");
        Console.WriteLine(C);

        // 1. Сумма элементов A+B+C
        var total = (A + B + C).Sum();
        Console.WriteLine($"\nСумма элементов A+B+C: {total}");

        // 2. Сумма элементов с номерами 2,5,6,8,12 в A и C
        int[] indices = { 2, 5, 6, 8, 12 };
        double sumAC = 0;
        foreach (var idx in indices)
        {
            if (idx < A.Length) sumAC += A[idx];
            if (idx < C.Length) sumAC += C[idx];
        }
        Console.WriteLine($"Сумма элементов с номерами 2,5,6,8,12 в A и C: {sumAC}");

        // 3. Сумма элементов с чётными номерами в B
        double sumEvenB = 0;
        for (int i = 0; i < B.Length; i += 2)
            sumEvenB += B[i];
        Console.WriteLine($"Сумма элементов с чётными номерами в B: {sumEvenB}");

        // 4. Замена нулей в C
        if (A.HasNonZeroElements() && B.HasNonZeroElements())
        {
            double sumAB = (A + B).Sum();
            for (int i = 0; i < C.Length; i++)
            {
                if (C[i] == 0)
                    C[i] = sumAB;
            }

            Console.WriteLine("\nПосле замены нулей в C:");
            Console.WriteLine(C);
        }
        else
        {
            Console.WriteLine("\nВ A или B нет ненулевых элементов → массив C не изменён.");
        }
    }
}
