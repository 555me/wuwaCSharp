namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IUseWeatherSwitchConditionBaseT
{
	public EUseWeatherSwitchCheckType Type { get; set; }

	public IUseWeatherSwitchConditionBaseT()
	{
		Type = EUseWeatherSwitchCheckType.SpecifiedWeather;
	}
}
