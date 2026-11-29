using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class DetectTrigger : ActionParams
{
	private IDetectTrigger Instance;

	public static DetectTrigger Create(IDetectTrigger? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new DetectTrigger
		{
			Instance = instance.Value
		};
	}
}
