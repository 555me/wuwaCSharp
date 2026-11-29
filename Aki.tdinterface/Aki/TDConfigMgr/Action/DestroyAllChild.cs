using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class DestroyAllChild : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.DestroyAllChild? FbInstance;

	public static DestroyAllChild Create(Aki.TDConfigMgr.Action.Fb.DestroyAllChild? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new DestroyAllChild
		{
			FbInstance = instance
		};
	}
}
