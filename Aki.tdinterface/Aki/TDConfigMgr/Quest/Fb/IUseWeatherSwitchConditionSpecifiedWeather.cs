using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class IUseWeatherSwitchConditionSpecifiedWeather : IUseWeatherSwitchConditionBase
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.IUseWeatherSwitchConditionSpecifiedWeather Instance;

	public override EUseWeatherSwitchCheckType Type => (EUseWeatherSwitchCheckType)Instance.Type;

	public virtual int WeatherSwitchId => Instance.WeatherSwitchId;

	public static IUseWeatherSwitchConditionSpecifiedWeather Create(Aki.UniverseEditor.Interface.Fbs.Quest.IUseWeatherSwitchConditionSpecifiedWeather? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IUseWeatherSwitchConditionSpecifiedWeather
		{
			Instance = instance.Value
		};
	}
}
