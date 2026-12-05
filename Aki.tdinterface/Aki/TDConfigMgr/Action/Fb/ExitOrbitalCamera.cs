using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ExitOrbitalCamera : ActionParams
{
	private IExitOrbitalCamera Instance;

	public static ExitOrbitalCamera Create(IExitOrbitalCamera? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ExitOrbitalCamera
		{
			Instance = instance.Value
		};
	}
}
