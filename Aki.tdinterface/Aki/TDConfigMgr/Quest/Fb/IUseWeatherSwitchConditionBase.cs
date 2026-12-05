using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class IUseWeatherSwitchConditionBase
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.IUseWeatherSwitchConditionBase Instance;

	public virtual EUseWeatherSwitchCheckType Type => (EUseWeatherSwitchCheckType)Instance.Type;

	public static IUseWeatherSwitchConditionBase Create(Aki.UniverseEditor.Interface.Fbs.Quest.IUseWeatherSwitchConditionBase? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IUseWeatherSwitchConditionBase
		{
			Instance = instance.Value
		};
	}
}
