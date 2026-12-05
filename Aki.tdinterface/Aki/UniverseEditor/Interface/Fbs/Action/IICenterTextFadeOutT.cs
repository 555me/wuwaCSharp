namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IICenterTextFadeOutT
{
	public ECenterTextShowAnim Type { get; set; }

	public float FadeInTime { get; set; }

	public float FadeOutTime { get; set; }

	public IICenterTextFadeOutT()
	{
		Type = ECenterTextShowAnim.ShowAll;
		FadeInTime = 0f;
		FadeOutTime = 0f;
	}
}
