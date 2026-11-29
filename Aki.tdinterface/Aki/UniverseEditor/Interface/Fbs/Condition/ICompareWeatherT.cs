namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ICompareWeatherT
{
	public ECondition Type { get; set; }

	public ECompare Compare { get; set; }

	public EWeather Weather { get; set; }

	public int WeatherId { get; set; }

	public byte NullMask { get; set; }

	public ICompareWeatherT()
	{
		Type = ECondition.CompareVar;
		Compare = ECompare.Eq;
		Weather = EWeather.Sunny;
		WeatherId = 0;
		NullMask = 0;
	}
}
