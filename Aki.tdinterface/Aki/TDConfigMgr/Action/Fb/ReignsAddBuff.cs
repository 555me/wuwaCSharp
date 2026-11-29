using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ReignsAddBuff : ActionParams
{
	private IReignsAddBuff Instance;

	public virtual int BuffId => Instance.BuffId;

	public static ReignsAddBuff Create(IReignsAddBuff? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ReignsAddBuff
		{
			Instance = instance.Value
		};
	}
}
