using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class EnableTemporaryTeleport : ActionParams
{
	private IEnableTemporaryTeleport Instance;

	public virtual bool Enable => Instance.Enable;

	public virtual int RangeEntity => Instance.RangeEntity;

	public static EnableTemporaryTeleport Create(IEnableTemporaryTeleport? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new EnableTemporaryTeleport
		{
			Instance = instance.Value
		};
	}
}
