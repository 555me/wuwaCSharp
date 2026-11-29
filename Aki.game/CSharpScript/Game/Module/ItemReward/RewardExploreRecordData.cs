namespace CSharpScript.Game.Module.ItemReward;

public class RewardExploreRecordData : IRewardExploreRecord
{
	public string TitleTextId { get; set; }

	public string Record { get; set; }

	public int? RecordRollingTo { get; set; }

	public bool IsNewRecord { get; set; }
}
