using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class SheriffUnlockEnding : ActionParams
{
	private ISheriffUnlockEnding Instance;

	public virtual int EndingId => Instance.EndingId;

	public static SheriffUnlockEnding Create(ISheriffUnlockEnding? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new SheriffUnlockEnding
		{
			Instance = instance.Value
		};
	}
}
