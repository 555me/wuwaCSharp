using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ExitDungeon : ActionParams
{
	private IExitDungeon Instance;

	public virtual bool? IsNeedSecondaryConfirmation
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.IsNeedSecondaryConfirmation;
		}
	}

	public static ExitDungeon Create(IExitDungeon? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ExitDungeon
		{
			Instance = instance.Value
		};
	}
}
