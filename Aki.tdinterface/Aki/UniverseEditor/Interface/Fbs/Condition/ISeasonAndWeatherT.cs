namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ISeasonAndWeatherT
{
	public EVisibleCondition Type { get; set; }

	public ECompare Compare { get; set; }

	public int Season { get; set; }

	public int Weather { get; set; }

	public byte NullMask { get; set; }

	public ISeasonAndWeatherT()
	{
		Type = EVisibleCondition.Weather;
		Compare = ECompare.Eq;
		Season = 0;
		Weather = 0;
		NullMask = 0;
	}
}
