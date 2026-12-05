using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ITeammateTeleportConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ITeammateTeleportConfig Instance;

	public virtual ETeammateTeleportType Type => (ETeammateTeleportType)Instance.Type;

	public static ITeammateTeleportConfig Create(Aki.UniverseEditor.Interface.Fbs.Action.ITeammateTeleportConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ITeammateTeleportConfig
		{
			Instance = instance.Value
		};
	}
}
