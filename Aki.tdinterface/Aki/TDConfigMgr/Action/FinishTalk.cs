using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class FinishTalk : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.FinishTalk? FbInstance;

	public static FinishTalk Create(Aki.TDConfigMgr.Action.Fb.FinishTalk? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new FinishTalk
		{
			FbInstance = instance
		};
	}
}
