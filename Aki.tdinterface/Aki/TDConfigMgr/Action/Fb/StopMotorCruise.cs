using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class StopMotorCruise : ActionParams
{
	private IStopMotorCruise Instance;

	public static StopMotorCruise Create(IStopMotorCruise? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new StopMotorCruise
		{
			Instance = instance.Value
		};
	}
}
