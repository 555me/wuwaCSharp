using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IRefreshOnDeath : IRefreshConditionBase
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IRefreshOnDeath Instance;

	public override ERewardDropType Type => (ERewardDropType)Instance.Type;

	public static IRefreshOnDeath Create(Aki.UniverseEditor.Interface.Fbs.Component.IRefreshOnDeath? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IRefreshOnDeath
		{
			Instance = instance.Value
		};
	}
}
