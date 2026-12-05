using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ITeleportToLatestResetPointDirectly : ITeleportToLatestResetPointType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ITeleportToLatestResetPointDirectly Instance;

	public override ETeleportToLatestResetPointType Type => (ETeleportToLatestResetPointType)Instance.Type;

	public static ITeleportToLatestResetPointDirectly Create(Aki.UniverseEditor.Interface.Fbs.Action.ITeleportToLatestResetPointDirectly? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ITeleportToLatestResetPointDirectly
		{
			Instance = instance.Value
		};
	}
}
