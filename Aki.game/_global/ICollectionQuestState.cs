public interface ICollectionQuestState
{
	int QuestState { get; set; }

	bool ClaimedReward { get; set; }

	long QuestUnlockStamp { get; set; }
}
