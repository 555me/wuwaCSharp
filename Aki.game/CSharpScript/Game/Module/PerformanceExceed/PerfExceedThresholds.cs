using CSharpScript.Launcher.Platform;

namespace CSharpScript.Game.Module.PerformanceExceed;

public static class PerfExceedThresholds
{
	public const int ACTIVE = 1000;

	public const int SCALABILITY = 1000;

	public const int PARTICLES = 4000;

	public const int PC_CONSOLE_EMITTERS = 600;

	public const int MOBILE_EMITTERS = 400;

	public static int GetThreshold(PerfExceedSubMetric metric)
	{
		return metric switch
		{
			PerfExceedSubMetric.Particles => 4000, 
			PerfExceedSubMetric.Active => 1000, 
			PerfExceedSubMetric.Scalability => 1000, 
			PerfExceedSubMetric.Emitters => (Platform.Instance.IsHomeConsolePlatform() || Platform.Instance.IsPcPlatform()) ? 600 : 400, 
			_ => int.MaxValue, 
		};
	}
}
