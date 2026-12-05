using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class DetectTrigger : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.DetectTrigger? FbInstance;

	public static DetectTrigger Create(Aki.TDConfigMgr.Action.Fb.DetectTrigger? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new DetectTrigger
		{
			FbInstance = instance
		};
	}
}
