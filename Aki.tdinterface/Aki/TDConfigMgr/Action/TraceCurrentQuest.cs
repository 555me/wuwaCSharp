using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class TraceCurrentQuest : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.TraceCurrentQuest? FbInstance;

	public static TraceCurrentQuest Create(Aki.TDConfigMgr.Action.Fb.TraceCurrentQuest? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new TraceCurrentQuest
		{
			FbInstance = instance
		};
	}
}
