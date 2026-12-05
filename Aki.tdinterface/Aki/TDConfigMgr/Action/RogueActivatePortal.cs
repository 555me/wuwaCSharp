using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class RogueActivatePortal : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.RogueActivatePortal? FbInstance;

	public static RogueActivatePortal Create(Aki.TDConfigMgr.Action.Fb.RogueActivatePortal? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new RogueActivatePortal
		{
			FbInstance = instance
		};
	}
}
