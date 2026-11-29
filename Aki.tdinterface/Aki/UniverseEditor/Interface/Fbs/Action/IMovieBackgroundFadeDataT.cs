namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IMovieBackgroundFadeDataT
{
	public EMovieBackgroundType FadeInBackgroundType { get; set; }

	public EMovieBackgroundType FadeOutBackgroundType { get; set; }

	public IMovieBackgroundFadeDataT()
	{
		FadeInBackgroundType = EMovieBackgroundType.White;
		FadeOutBackgroundType = EMovieBackgroundType.White;
	}
}
