namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IUseWeatherSwitchConditionAnyWeatherT
{
	public EUseWeatherSwitchCheckType Type { get; set; }

	public IUseWeatherSwitchConditionAnyWeatherT()
	{
		Type = EUseWeatherSwitchCheckType.SpecifiedWeather;
	}
}
