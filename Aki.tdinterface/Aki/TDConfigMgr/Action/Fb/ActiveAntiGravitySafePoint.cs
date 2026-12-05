using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ActiveAntiGravitySafePoint : ActionParams
{
	private IActiveAntiGravitySafePoint Instance;

	public static ActiveAntiGravitySafePoint Create(IActiveAntiGravitySafePoint? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ActiveAntiGravitySafePoint
		{
			Instance = instance.Value
		};
	}
}
