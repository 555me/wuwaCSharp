using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class UnlockTeleportTrigger : ActionParams
{
	private IUnlockTeleportTrigger Instance;

	public virtual int TeleportId => Instance.TeleportId;

	public static UnlockTeleportTrigger Create(IUnlockTeleportTrigger? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new UnlockTeleportTrigger
		{
			Instance = instance.Value
		};
	}
}
