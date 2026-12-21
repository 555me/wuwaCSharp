using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IPlayMovieEndFadeInScreenBlack : IPlayMovieEndFadeInScreenBase
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IPlayMovieEndFadeInScreenBlack Instance;

	public override EPlayMovieEndFadeInScreenType Type => (EPlayMovieEndFadeInScreenType)Instance.Type;

	public virtual EFadeInScreenShowType ScreenType => (EFadeInScreenShowType)Instance.ScreenType;

	public static IPlayMovieEndFadeInScreenBlack Create(Aki.UniverseEditor.Interface.Fbs.Action.IPlayMovieEndFadeInScreenBlack? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IPlayMovieEndFadeInScreenBlack
		{
			Instance = instance.Value
		};
	}
}
