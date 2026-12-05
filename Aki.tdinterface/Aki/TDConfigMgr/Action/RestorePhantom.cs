using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class RestorePhantom : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.RestorePhantom? FbInstance;

	public static RestorePhantom Create(Aki.TDConfigMgr.Action.Fb.RestorePhantom? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new RestorePhantom
		{
			FbInstance = instance
		};
	}
}
