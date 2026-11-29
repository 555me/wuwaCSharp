using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IRefreshConditionBase
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IRefreshConditionBase Instance;

	public virtual ERewardDropType Type => (ERewardDropType)Instance.Type;

	public static IRefreshConditionBase Create(Aki.UniverseEditor.Interface.Fbs.Component.IRefreshConditionBase? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IRefreshConditionBase
		{
			Instance = instance.Value
		};
	}
}
