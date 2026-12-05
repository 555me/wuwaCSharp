namespace CSharpScript.Game.Module.PerformanceExceed;

public static class PerfExceedEventNames
{
	public const string PARTICLES = "perf_exceed_particles";

	public const string EMITTERS = "perf_exceed_emitters";

	public const string ACTIVE = "perf_exceed_active";

	public const string SCALABILITY = "perf_exceed_scalability";

	public static string GetEventName(PerfExceedSubMetric metric)
	{
		return metric switch
		{
			PerfExceedSubMetric.Particles => "perf_exceed_particles", 
			PerfExceedSubMetric.Emitters => "perf_exceed_emitters", 
			PerfExceedSubMetric.Active => "perf_exceed_active", 
			PerfExceedSubMetric.Scalability => "perf_exceed_scalability", 
			_ => "perf_exceed_unknown", 
		};
	}
}
