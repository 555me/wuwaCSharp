using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ISceneItemRoadNetworkNavigation : IRoadNetworkNavigationTarget
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ISceneItemRoadNetworkNavigation Instance;

	public override ERoadNetworkNavigationTarget Type => (ERoadNetworkNavigationTarget)Instance.Type;

	public virtual int TargetId => Instance.TargetId;

	public static ISceneItemRoadNetworkNavigation Create(Aki.UniverseEditor.Interface.Fbs.Action.ISceneItemRoadNetworkNavigation? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ISceneItemRoadNetworkNavigation
		{
			Instance = instance.Value
		};
	}
}
