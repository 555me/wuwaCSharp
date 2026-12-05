namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IHighViewDistanceT
{
	public EViewDistanceType Type { get; set; }

	public IHighViewDistanceT()
	{
		Type = EViewDistanceType.Low;
	}
}
