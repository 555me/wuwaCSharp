using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class PerformAiHideSelf : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.PerformAiHideSelf? FbInstance;

	public static PerformAiHideSelf Create(Aki.TDConfigMgr.Action.Fb.PerformAiHideSelf? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new PerformAiHideSelf
		{
			FbInstance = instance
		};
	}
}
