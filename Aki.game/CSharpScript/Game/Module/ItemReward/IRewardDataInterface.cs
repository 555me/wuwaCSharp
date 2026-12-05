using System.Collections.Generic;

namespace CSharpScript.Game.Module.ItemReward;

public interface IRewardDataInterface
{
	IExtendRewardInfo? ExtendRewardInfo { get; set; }

	Dictionary<int, RewardItemData> ItemConfigIdMap { get; set; }

	Dictionary<int, RewardItemData> ItemUniqueIdMap { get; set; }

	void SetItemList(List<RewardItemData>? rewardItemList);

	void AddItem(RewardItemData rewardItemData);

	void SetExploreRecordInfo(IRewardExploreRecord exploreRecordInfo);

	void AddItemList(IReadOnlyList<RewardItemData> itemList);

	void SetExploreBarDataList(List<IRewardExploreBar> exploreBarDataList);

	void SetProgressQueue(List<IRewardProgress>? progressQueue = null);

	void SetExploreFriendDataList(List<IRewardExploreFriendData> friendDataList);

	void SetButtonInfoList(List<IRewardExploreConfirmButton> buttonInfoList);
}
