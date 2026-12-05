namespace CSharpScript.Game.Module.ItemReward;

public interface IRewardExploreRecord
{
	string TitleTextId { get; set; }

	string Record { get; set; }

	int? RecordRollingTo { get; set; }

	bool IsNewRecord { get; set; }
}
