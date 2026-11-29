namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IInhalationConfigT
{
	public IInhalationMatchingT InhalationMatching { get; set; }

	public TInhalationPerformanceUnion InhalationPerformance { get; set; }

	public IInhalationConfigT()
	{
		InhalationMatching = null;
		InhalationPerformance = null;
	}
}
