using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class BossPilingEnterNextInst : ActionParams
{
	private IBossPilingEnterNextInst Instance;

	public static BossPilingEnterNextInst Create(IBossPilingEnterNextInst? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new BossPilingEnterNextInst
		{
			Instance = instance.Value
		};
	}
}
