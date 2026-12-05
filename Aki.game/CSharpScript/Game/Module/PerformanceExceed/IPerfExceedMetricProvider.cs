namespace CSharpScript.Game.Module.PerformanceExceed;

public interface IPerfExceedMetricProvider
{
	string Name { get; }

	int SampleIntervalMs { get; }

	PerfExceedSample? Sample();

	PerfExceedPayload? BuildPayload(PerfExceedSubMetric subMetric);
}
