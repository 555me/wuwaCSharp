using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ITalkAkEvent
{
	protected Aki.TDConfigMgr.Action.Fb.ITalkAkEvent? FbInstance;

	public static ITalkAkEvent Create(Aki.TDConfigMgr.Action.Fb.ITalkAkEvent? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ITalkAkEvent
		{
			FbInstance = instance
		};
	}
}
