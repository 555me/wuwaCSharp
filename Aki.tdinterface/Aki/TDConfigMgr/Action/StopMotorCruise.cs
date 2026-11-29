using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class StopMotorCruise : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.StopMotorCruise? FbInstance;

	public static StopMotorCruise Create(Aki.TDConfigMgr.Action.Fb.StopMotorCruise? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new StopMotorCruise
		{
			FbInstance = instance
		};
	}
}
