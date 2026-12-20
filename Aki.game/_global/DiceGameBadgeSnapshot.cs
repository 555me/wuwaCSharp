using Aki.Protocol;

public class DiceGameBadgeSnapshot
{
	public int Id { get; }

	public DiceGameBadgeSnapshot(DiceGameBadgeInfo badgeInfo)
	{
		Id = badgeInfo.Id;
	}

	public DiceGameBadgeSnapshot(int id)
	{
		Id = id;
	}
}
