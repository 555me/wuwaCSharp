using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class FinishDungeon : ActionParams
{
	private IFinishDungeon Instance;

	public virtual bool IsSuccess => Instance.IsSuccess;

	public static FinishDungeon Create(IFinishDungeon? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new FinishDungeon
		{
			Instance = instance.Value
		};
	}
}
