using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class IUseWeatherSwitchConditionAnyWeather : IUseWeatherSwitchConditionBase
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.IUseWeatherSwitchConditionAnyWeather Instance;

	public override EUseWeatherSwitchCheckType Type => (EUseWeatherSwitchCheckType)Instance.Type;

	public static IUseWeatherSwitchConditionAnyWeather Create(Aki.UniverseEditor.Interface.Fbs.Quest.IUseWeatherSwitchConditionAnyWeather? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IUseWeatherSwitchConditionAnyWeather
		{
			Instance = instance.Value
		};
	}
}
