namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISeasonWeatherChangeToT
{
	public int Season { get; set; }

	public int Weather { get; set; }

	public byte NullMask { get; set; }

	public ISeasonWeatherChangeToT()
	{
		Season = 0;
		Weather = 0;
		NullMask = 0;
	}
}
