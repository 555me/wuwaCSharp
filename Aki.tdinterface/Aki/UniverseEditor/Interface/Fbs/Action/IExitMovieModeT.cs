namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IExitMovieModeT
{
	public float BorderAnimDuration { get; set; }

	public TEnterMovieModeDurationTypeUnion DurationType { get; set; }

	public IMovieModeFadeOutMaskConfigT FadeOutMaskConfig { get; set; }

	public byte NullMask { get; set; }

	public IExitMovieModeT()
	{
		BorderAnimDuration = 0f;
		DurationType = null;
		FadeOutMaskConfig = null;
		NullMask = 0;
	}
}
