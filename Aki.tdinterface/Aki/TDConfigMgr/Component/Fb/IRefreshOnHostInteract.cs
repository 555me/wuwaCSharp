using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IRefreshOnHostInteract : IRefreshConditionBase
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IRefreshOnHostInteract Instance;

	public override ERewardDropType Type => (ERewardDropType)Instance.Type;

	public static IRefreshOnHostInteract Create(Aki.UniverseEditor.Interface.Fbs.Component.IRefreshOnHostInteract? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IRefreshOnHostInteract
		{
			Instance = instance.Value
		};
	}
}
