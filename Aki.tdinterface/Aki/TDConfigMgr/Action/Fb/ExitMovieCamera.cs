using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ExitMovieCamera : ActionParams
{
	private IExitMovieCamera Instance;

	public static ExitMovieCamera Create(IExitMovieCamera? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ExitMovieCamera
		{
			Instance = instance.Value
		};
	}
}
