using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ExitOrbitalCamera : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.ExitOrbitalCamera? FbInstance;

	public static ExitOrbitalCamera Create(Aki.TDConfigMgr.Action.Fb.ExitOrbitalCamera? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ExitOrbitalCamera
		{
			FbInstance = instance
		};
	}
}
