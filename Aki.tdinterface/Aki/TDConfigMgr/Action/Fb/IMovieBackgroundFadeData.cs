using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IMovieBackgroundFadeData
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IMovieBackgroundFadeData Instance;

	public virtual EMovieBackgroundType FadeInBackgroundType => (EMovieBackgroundType)Instance.FadeInBackgroundType;

	public virtual EMovieBackgroundType FadeOutBackgroundType => (EMovieBackgroundType)Instance.FadeOutBackgroundType;

	public static IMovieBackgroundFadeData Create(Aki.UniverseEditor.Interface.Fbs.Action.IMovieBackgroundFadeData? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IMovieBackgroundFadeData
		{
			Instance = instance.Value
		};
	}
}
