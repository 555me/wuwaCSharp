namespace CSharpScript.Game.Module.PerformanceExceed;

public static class PerfExceedDefaults
{
	public const int SAMPLE_INTERVAL_MS = 500;

	public const int TRIGGER_WINDOW_MS = 2500;

	public const int RE_REPORT_INTERVAL_MS = 60000;

	public const int RE_ARM_DELAY_MS = 3000;

	public const int SESSION_REPORT_LIMIT = 50;

	public static bool IsEnabled => false;
}
