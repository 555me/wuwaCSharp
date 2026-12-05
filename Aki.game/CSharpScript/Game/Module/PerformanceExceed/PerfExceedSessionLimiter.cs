namespace CSharpScript.Game.Module.PerformanceExceed;

public class PerfExceedSessionLimiter
{
	private int ReportCount;

	public readonly int Limit;

	public bool CanReport => ReportCount < Limit;

	public int Remaining => Limit - ReportCount;

	public PerfExceedSessionLimiter(int limit = 50)
	{
		Limit = limit;
	}

	public void OnReported()
	{
		ReportCount++;
	}
}
