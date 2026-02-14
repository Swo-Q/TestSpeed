using System;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;

class MonsterBenchmark
{
    static void Main()
    {
        Console.WriteLine("--- .NET 10 MONSTER HARDWARE TEST ---");
        Console.WriteLine("Target: Maximize Ryzen 9 / i7 High-Performance Cores");
        Console.WriteLine("--------------------------------------------------\n");

        RunTest("1. Prime Number Sieve (to 50 Million)", () => {
            int limit = 50_000_000;
            bool[] isPrime = new bool[limit + 1];
            Parallel.For(2, (int)Math.Sqrt(limit) + 1, i => {
                if (!isPrime[i])
                {
                    for (int j = i * i; j <= limit; j += i) isPrime[j] = true;
                }
            });
        });

        RunTest("2. Matrix Multiplication (1000x1000 double)", () => {
            int size = 1000;
            double[,] a = new double[size, size];
            double[,] b = new double[size, size];
            double[,] result = new double[size, size];

            Parallel.For(0, size, i => {
                for (int j = 0; j < size; j++)
                {
                    double sum = 0;
                    for (int k = 0; k < size; k++) sum += a[i, k] * b[k, j];
                    result[i, j] = sum;
                }
            });
        });

        RunTest("3. Monte Carlo Pi Estimation (100 Million points)", () => {
            int totalPoints = 100_000_000;
            int coreCount = Environment.ProcessorCount;
            int pointsPerThread = totalPoints / coreCount;
            int[] insideCirclePerThread = new int[coreCount];

            Parallel.For(0, coreCount, i => {
                Random rnd = new Random(i);
                int count = 0;
                for (int j = 0; j < pointsPerThread; j++)
                {
                    double x = rnd.NextDouble();
                    double y = rnd.NextDouble();
                    if (x * x + y * y <= 1) count++;
                }
                insideCirclePerThread[i] = count;
            });
            double pi = 4.0 * insideCirclePerThread.Sum() / totalPoints;
        });

        Console.WriteLine("\n--- TEST COMPLETE ---");
        Console.ReadLine();
    }

    static void RunTest(string name, Action testAction)
    {
        Console.Write($"{name.PadRight(45)}... ");
        Stopwatch sw = Stopwatch.StartNew();
        testAction();
        sw.Stop();
        Console.WriteLine($"[{sw.Elapsed.TotalSeconds:F3} sec]");
    }
}