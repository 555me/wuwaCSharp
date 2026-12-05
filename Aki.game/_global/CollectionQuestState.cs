public class CollectionQuestState : ICollectionQuestState
{
	public int QuestState { get; set; }

	public bool ClaimedReward { get; set; }

	public long QuestUnlockStamp { get; set; }
}
