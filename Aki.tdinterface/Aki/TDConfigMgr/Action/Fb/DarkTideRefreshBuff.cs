using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class DarkTideRefreshBuff : ActionParams
{
	private IDarkTideRefreshBuff Instance;

	public static DarkTideRefreshBuff Create(IDarkTideRefreshBuff? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new DarkTideRefreshBuff
		{
			Instance = instance.Value
		};
	}
}
