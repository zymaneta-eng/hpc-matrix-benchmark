using System.Diagnostics;

namespace MatrixBenchmark;

internal class Program
{
    private static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        int[] sizes = [100, 400, 800];

        var warmA = GenerateMatrix(32, 1);
        var warmB = GenerateMatrix(32, 2);
        MultiplySequential(warmA, warmB);
        MultiplyParallelByRows(warmA, warmB);

        Console.WriteLine($"Логічних процесорів: {Environment.ProcessorCount}");
        Console.WriteLine();
        Console.WriteLine("| Розмір   | Послідовно (мс) | Паралельно (мс) | Прискорення (S) | Збіг |");
        Console.WriteLine("|----------|-----------------|-----------------|-----------------|------|");

        foreach (int n in sizes)
        {
            var a = GenerateMatrix(n, 42);
            var b = GenerateMatrix(n, 99);

            var sw = Stopwatch.StartNew();
            var seqResult = MultiplySequential(a, b);
            sw.Stop();
            double seqMs = sw.Elapsed.TotalMilliseconds;

            sw.Restart();
            var parResult = MultiplyParallelByRows(a, b);
            sw.Stop();
            double parMs = sw.Elapsed.TotalMilliseconds;

            double speedup = seqMs / parMs;
            bool isEqual = MatricesEqual(seqResult, parResult);

            Console.WriteLine($"| {n,3}x{n,-4} | {seqMs,15:F2} | {parMs,15:F2} | {speedup,15:F2} | {(isEqual ? "OK" : "FAIL"),-4} |");
        }
    }

    private static double[,] GenerateMatrix(int n, int seed)
    {
        var random = new Random(seed);
        var matrix = new double[n, n];

        for (int i = 0; i < n; i++)
        {
            for (int j = 0; j < n; j++)
            {
                matrix[i, j] = Math.Round(random.NextDouble() * 10.0, 2);
            }
        }

        return matrix;
    }

    private static double[,] MultiplySequential(double[,] a, double[,] b)
    {
        int n = a.GetLength(0);
        var c = new double[n, n];

        for (int i = 0; i < n; i++)
        {
            for (int k = 0; k < n; k++)
            {
                double aik = a[i, k];
                for (int j = 0; j < n; j++)
                {
                    c[i, j] += aik * b[k, j];
                }
            }
        }

        return c;
    }

    private static double[,] MultiplyParallelByRows(double[,] a, double[,] b)
    {
        int n = a.GetLength(0);
        var c = new double[n, n];

        Parallel.For(0, n, i =>
        {
            for (int k = 0; k < n; k++)
            {
                double aik = a[i, k];
                for (int j = 0; j < n; j++)
                {
                    c[i, j] += aik * b[k, j];
                }
            }
        });

        return c;
    }

    private static bool MatricesEqual(double[,] a, double[,] b, double eps = 1e-6)
    {
        int n = a.GetLength(0);
        for (int i = 0; i < n; i++)
        {
            for (int j = 0; j < n; j++)
            {
                if (Math.Abs(a[i, j] - b[i, j]) > eps)
                    return false;
            }
        }
        return true;
    }
}
