namespace CSharpScript.Game.LevelGamePlay.NpcSequencePerform;

public sealed class NpcSequencePlayItem
{
	public readonly string Mark;

	public readonly bool IsLoop;

	public readonly bool IsWaitCurrentSequenceFinish;

	public NpcSequencePlayItem(string mark, bool isLoop, bool isWaitCurrentSequenceFinish)
	{
		Mark = mark;
		IsLoop = isLoop;
		IsWaitCurrentSequenceFinish = isWaitCurrentSequenceFinish;
	}

	public bool IsSame(NpcSequencePlayItem other)
	{
		if (Mark == other.Mark && IsLoop == other.IsLoop)
		{
			return IsWaitCurrentSequenceFinish == other.IsWaitCurrentSequenceFinish;
		}
		return false;
	}
}
