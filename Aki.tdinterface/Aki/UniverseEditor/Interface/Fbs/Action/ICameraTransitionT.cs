namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ICameraTransitionT
{
	public ELevelSequenceTransition Type { get; set; }

	public float Duration { get; set; }

	public byte NullMask { get; set; }

	public ICameraTransitionT()
	{
		Type = ELevelSequenceTransition.Camera;
		Duration = 0f;
		NullMask = 0;
	}
}
