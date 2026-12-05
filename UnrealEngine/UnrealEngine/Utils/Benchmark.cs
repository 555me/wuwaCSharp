using System;
using System.Diagnostics;

namespace UnrealEngine.Utils;

public class Benchmark : IDisposable
{
	private readonly string Name;

	private readonly Stopwatch Stopwatch;

	public Benchmark(string InName)
	{
		Name = InName;
		Stopwatch = System.Diagnostics.Stopwatch.StartNew();
	}

	public void Dispose()
	{
		Stopwatch.Stop();
		UnrealLogger.Info($"Benchmark {Name} took {Stopwatch.Elapsed.TotalMilliseconds} ms");
	}
}
