namespace Aki.UniverseEditor.Interface.Fbs.FixProcessor;

public class IPerformanceModeSettingT
{
	public EPerformanceMode Type { get; set; }

	public IPerformanceModeSettingT()
	{
		Type = EPerformanceMode.High;
	}
}
