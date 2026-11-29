using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class ITrampleRayDetection
{
	protected Aki.TDConfigMgr.Component.Fb.ITrampleRayDetection? FbInstance;

	public static ITrampleRayDetection Create(Aki.TDConfigMgr.Component.Fb.ITrampleRayDetection? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ITrampleRayDetection
		{
			FbInstance = instance
		};
	}
}
