using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ITeleportTransitionType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ITeleportTransitionType Instance;

	public virtual ETeleportTransitionType Type => (ETeleportTransitionType)Instance.Type;

	public static ITeleportTransitionType Create(Aki.UniverseEditor.Interface.Fbs.Action.ITeleportTransitionType? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ITeleportTransitionType
		{
			Instance = instance.Value
		};
	}
}
