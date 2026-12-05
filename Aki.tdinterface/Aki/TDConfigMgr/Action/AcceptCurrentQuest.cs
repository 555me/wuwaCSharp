using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class AcceptCurrentQuest : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.AcceptCurrentQuest? FbInstance;

	public static AcceptCurrentQuest Create(Aki.TDConfigMgr.Action.Fb.AcceptCurrentQuest? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new AcceptCurrentQuest
		{
			FbInstance = instance
		};
	}
}
