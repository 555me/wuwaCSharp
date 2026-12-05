namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IUseWeatherSwitchConditionSpecifiedWeatherT
{
	public EUseWeatherSwitchCheckType Type { get; set; }

	public int WeatherSwitchId { get; set; }

	public IUseWeatherSwitchConditionSpecifiedWeatherT()
	{
		Type = EUseWeatherSwitchCheckType.SpecifiedWeather;
		WeatherSwitchId = 0;
	}
}
