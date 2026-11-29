using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ActivateGiantTotalProgressNode : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.ActivateGiantTotalProgressNode? FbInstance;

	public static ActivateGiantTotalProgressNode Create(Aki.TDConfigMgr.Action.Fb.ActivateGiantTotalProgressNode? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ActivateGiantTotalProgressNode
		{
			FbInstance = instance
		};
	}
}
