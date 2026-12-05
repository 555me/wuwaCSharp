using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class SheriffUnlockClue : ActionParams
{
	private ISheriffUnlockClue Instance;

	public virtual int ClueId => Instance.ClueId;

	public static SheriffUnlockClue Create(ISheriffUnlockClue? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new SheriffUnlockClue
		{
			Instance = instance.Value
		};
	}
}
