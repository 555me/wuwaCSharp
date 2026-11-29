namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IStateRepPerfItemT
{
	public string StateTag { get; set; }

	public TStateRepPerfUnion ReplacePerformance { get; set; }

	public IStateRepPerfItemT()
	{
		StateTag = null;
		ReplacePerformance = null;
	}
}
