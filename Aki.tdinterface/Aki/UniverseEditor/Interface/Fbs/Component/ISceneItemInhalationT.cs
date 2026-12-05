namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ISceneItemInhalationT
{
	public EInhalationPerformanceType Type { get; set; }

	public ISceneItemInhalationT()
	{
		Type = EInhalationPerformanceType.Role;
	}
}
