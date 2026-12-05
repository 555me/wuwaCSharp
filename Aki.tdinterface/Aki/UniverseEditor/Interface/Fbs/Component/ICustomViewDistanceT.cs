namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ICustomViewDistanceT
{
	public EViewDistanceType Type { get; set; }

	public int Distance { get; set; }

	public ICustomViewDistanceT()
	{
		Type = EViewDistanceType.Low;
		Distance = 0;
	}
}
