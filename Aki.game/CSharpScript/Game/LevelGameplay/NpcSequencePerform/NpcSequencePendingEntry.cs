namespace CSharpScript.Game.LevelGamePlay.NpcSequencePerform;

public sealed class NpcSequencePendingEntry
{
	public readonly NpcSequencePerformRequest? Request;

	public bool IsRemove => Request == null;

	public NpcSequencePendingEntry(NpcSequencePerformRequest? request)
	{
		Request = request;
	}

	public bool IsSame(NpcSequencePendingEntry other)
	{
		if (Request == null || other.Request == null)
		{
			if (Request == null)
			{
				return other.Request == null;
			}
			return false;
		}
		return Request.IsSameContent(other.Request);
	}
}
