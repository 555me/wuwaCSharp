namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IMovieModeFadeOutMaskConfigT
{
	public bool IsEnableMask { get; set; }

	public float TransitionTime { get; set; }

	public byte NullMask { get; set; }

	public IMovieModeFadeOutMaskConfigT()
	{
		IsEnableMask = false;
		TransitionTime = 0f;
		NullMask = 0;
	}
}
