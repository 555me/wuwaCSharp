using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class SheriffUnlockProgress : ActionParams
{
	private ISheriffUnlockProgress Instance;

	public virtual int ProgressId => Instance.ProgressId;

	public static SheriffUnlockProgress Create(ISheriffUnlockProgress? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new SheriffUnlockProgress
		{
			Instance = instance.Value
		};
	}
}
