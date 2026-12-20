using Aki.Protocol;

public class DiceGameCoreBadgeSnapshot
{
	public int Id { get; }

	public int Level { get; }

	public DiceGameCoreBadgeSnapshot(DiceGameCoreBadgeInfo coreBadgeInfo)
	{
		Id = coreBadgeInfo.Id;
		Level = coreBadgeInfo.Level;
	}

	public DiceGameCoreBadgeSnapshot(int id, int level)
	{
		Id = id;
		Level = level;
	}
}
