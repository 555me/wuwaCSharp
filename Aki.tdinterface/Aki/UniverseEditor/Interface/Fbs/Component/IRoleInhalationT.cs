namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IRoleInhalationT
{
	public EInhalationPerformanceType Type { get; set; }

	public IRoleInhalationT()
	{
		Type = EInhalationPerformanceType.Role;
	}
}
