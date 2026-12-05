namespace Aki.UniverseEditor.Interface.Fbs.FixProcessor;

public class IHighPerformanceModeT
{
	public EPerformanceMode Type { get; set; }

	public IHighPerformanceModeT()
	{
		Type = EPerformanceMode.High;
	}
}
