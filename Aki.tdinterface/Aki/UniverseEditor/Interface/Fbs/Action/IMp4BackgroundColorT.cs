namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IMp4BackgroundColorT
{
	public EMp4BackgroundColor FadeIn { get; set; }

	public EMp4BackgroundColor FadeOut { get; set; }

	public IMp4BackgroundColorT()
	{
		FadeIn = EMp4BackgroundColor.Black;
		FadeOut = EMp4BackgroundColor.Black;
	}
}
