using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace SP.Measurement;

internal static class Timing
{
    private const int Samples = 9;
    private static double Nanoseconds(long ticks) => ticks * (1_000_000_000d / Stopwatch.Frequency);

    internal static void Header() =>
        Console.WriteLine("Type,Operation,WireBytes,ns,AllocatedBytes,Iterations,MinLoopNs,MaxLoopNs");

    internal static void Initialization(long elapsed, long bytes)
    {
        double ns = Nanoseconds(elapsed);
        Console.WriteLine($"all,init,0,{ns:F3},{bytes},1,{ns:F3},{ns:F3}");
    }

    // Public API and component tests share exactly the same per-operation delegate dispatch.
    // Direct loops below the delegate boundary pay for a single call per entire batch.
    internal static void Sample(string type, string operation, int bytes, Action action) =>
        Batch(type, operation, bytes, count => Invoke(action, count));

    // Keep this shared loop out of tiered PGO. Otherwise it can specialize on
    // the first few callbacks and charge later operations for the failed guards.
    [MethodImpl(MethodImplOptions.NoInlining | MethodImplOptions.AggressiveOptimization)]
    private static void Invoke(Action action, int count)
    {
        for (int i = 0; i < count; ++i) action();
    }

    internal static void Batch(string type, string operation, int bytes, Action<int> run)
    {
        // A shorter warmup let tier changes land in the nine measured batches
        // for some generic readers. Use the same window for every runtime.
        // Limit memory churn on bulk reads.
        int limit = bytes >= 65536 ? 2048 : 16_777_216;
        int count = 1024;
        long start = Stopwatch.GetTimestamp();
        do
        {
            long t = Stopwatch.GetTimestamp();
            run(count);
            long ticks = Stopwatch.GetTimestamp() - t;
            if (ticks < Stopwatch.Frequency / 200 && count < limit) count *= 2;
            else if (ticks > Stopwatch.Frequency / 50 && count > 1024) count /= 2;
        }
        while (Stopwatch.GetElapsedTime(start).TotalMilliseconds < 500);

        var times = new double[Samples];
        var allocations = new long[Samples];
        for (int sample = 0; sample < Samples; ++sample)
        {
            long before = GC.GetAllocatedBytesForCurrentThread();
            long t = Stopwatch.GetTimestamp();
            run(count);
            long ticks = Stopwatch.GetTimestamp() - t;
            allocations[sample] = GC.GetAllocatedBytesForCurrentThread() - before;
            times[sample] = Nanoseconds(ticks) / count;
        }
        Array.Sort(times);
        Array.Sort(allocations);
        double memory = (double)allocations[Samples / 2] / count;
        Console.WriteLine($"{type},{operation},{bytes},{times[Samples / 2]:F3},{memory:0.###},{count},{times[0]:F3},{times[^1]:F3}");
    }
}
