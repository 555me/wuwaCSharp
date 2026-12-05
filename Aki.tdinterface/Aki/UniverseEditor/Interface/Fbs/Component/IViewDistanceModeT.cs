namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IViewDistanceModeT
{
	public EViewDistanceType Type { get; set; }

	public IViewDistanceModeT()
	{
		Type = EViewDistanceType.Low;
	}
}
