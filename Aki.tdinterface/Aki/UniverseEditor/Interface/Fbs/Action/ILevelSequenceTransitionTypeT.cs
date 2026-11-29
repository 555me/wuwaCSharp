namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ILevelSequenceTransitionTypeT
{
	public ELevelSequenceTransition Type { get; set; }

	public float Duration { get; set; }

	public byte NullMask { get; set; }

	public ILevelSequenceTransitionTypeT()
	{
		Type = ELevelSequenceTransition.Camera;
		Duration = 0f;
		NullMask = 0;
	}
}
