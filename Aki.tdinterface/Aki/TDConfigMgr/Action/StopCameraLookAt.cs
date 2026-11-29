using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class StopCameraLookAt : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.StopCameraLookAt? FbInstance;

	public static StopCameraLookAt Create(Aki.TDConfigMgr.Action.Fb.StopCameraLookAt? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new StopCameraLookAt
		{
			FbInstance = instance
		};
	}
}
