namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IMidViewDistanceT
{
	public EViewDistanceType Type { get; set; }

	public IMidViewDistanceT()
	{
		Type = EViewDistanceType.Low;
	}
}
