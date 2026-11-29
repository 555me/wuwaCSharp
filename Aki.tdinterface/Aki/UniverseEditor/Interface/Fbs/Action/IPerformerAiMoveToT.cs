namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IPerformerAiMoveToT
{
	public TPerformerAiMoveToConfigUnion Config { get; set; }

	public float StopDistance { get; set; }

	public byte NullMask { get; set; }

	public IPerformerAiMoveToT()
	{
		Config = null;
		StopDistance = 0f;
		NullMask = 0;
	}
}
