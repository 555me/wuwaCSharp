namespace CSharpScript.Game.LevelGamePlay.NpcSequencePerform;

public sealed class NpcSequenceBlendOutConfig
{
	public readonly int Target;

	public readonly int MontageId;

	public NpcSequenceBlendOutConfig(int target, int montageId)
	{
		Target = target;
		MontageId = montageId;
	}
}
