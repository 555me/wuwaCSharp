using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IPlayMovieEndFadeInScreenBase
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IPlayMovieEndFadeInScreenBase Instance;

	public virtual EPlayMovieEndFadeInScreenType Type => (EPlayMovieEndFadeInScreenType)Instance.Type;

	public static IPlayMovieEndFadeInScreenBase Create(Aki.UniverseEditor.Interface.Fbs.Action.IPlayMovieEndFadeInScreenBase? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IPlayMovieEndFadeInScreenBase
		{
			Instance = instance.Value
		};
	}
}
