using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ExitMovieCamera : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.ExitMovieCamera? FbInstance;

	public static ExitMovieCamera Create(Aki.TDConfigMgr.Action.Fb.ExitMovieCamera? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ExitMovieCamera
		{
			FbInstance = instance
		};
	}
}
