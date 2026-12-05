using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IRoadNetworkNavigationTarget
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IRoadNetworkNavigationTarget Instance;

	public virtual ERoadNetworkNavigationTarget Type => (ERoadNetworkNavigationTarget)Instance.Type;

	public static IRoadNetworkNavigationTarget Create(Aki.UniverseEditor.Interface.Fbs.Action.IRoadNetworkNavigationTarget? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IRoadNetworkNavigationTarget
		{
			Instance = instance.Value
		};
	}
}
