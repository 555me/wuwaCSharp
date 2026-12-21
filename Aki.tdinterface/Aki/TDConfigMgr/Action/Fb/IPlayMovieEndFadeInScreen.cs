using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IPlayMovieEndFadeInScreen
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IPlayMovieEndFadeInScreen Instance;

	private IPlayMovieEndFadeInScreenBlack? _FadeInConfigCache;

	private bool _FadeInConfigInited;

	public virtual IPlayMovieEndFadeInScreenBlack FadeInConfig
	{
		get
		{
			if (_FadeInConfigInited)
			{
				return _FadeInConfigCache;
			}
			_FadeInConfigInited = true;
			_FadeInConfigCache = IPlayMovieEndFadeInScreenBlack.Create(Instance.FadeInConfig);
			return _FadeInConfigCache;
		}
	}

	public static IPlayMovieEndFadeInScreen Create(Aki.UniverseEditor.Interface.Fbs.Action.IPlayMovieEndFadeInScreen? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IPlayMovieEndFadeInScreen
		{
			Instance = instance.Value
		};
	}
}
