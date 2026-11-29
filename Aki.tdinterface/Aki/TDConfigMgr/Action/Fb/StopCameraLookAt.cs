using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class StopCameraLookAt : ActionParams
{
	private IStopCameraLookAt Instance;

	public static StopCameraLookAt Create(IStopCameraLookAt? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new StopCameraLookAt
		{
			Instance = instance.Value
		};
	}
}
