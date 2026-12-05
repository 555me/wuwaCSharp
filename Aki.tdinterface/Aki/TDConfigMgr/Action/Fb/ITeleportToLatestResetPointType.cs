using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ITeleportToLatestResetPointType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ITeleportToLatestResetPointType Instance;

	public virtual ETeleportToLatestResetPointType Type => (ETeleportToLatestResetPointType)Instance.Type;

	public static ITeleportToLatestResetPointType Create(Aki.UniverseEditor.Interface.Fbs.Action.ITeleportToLatestResetPointType? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ITeleportToLatestResetPointType
		{
			Instance = instance.Value
		};
	}
}
