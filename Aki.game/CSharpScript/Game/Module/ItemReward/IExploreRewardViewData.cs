using System;
using System.Collections.Generic;

namespace CSharpScript.Game.Module.ItemReward;

public interface IExploreRewardViewData
{
	int ConfigId { get; set; }

	bool IsSuccess { get; set; }

	List<RewardItemData>? RewardItemDataList { get; set; }

	IRewardExploreRecord? ExploreRecordInfo { get; set; }

	List<IRewardExploreBar>? ExploreBarDataList { get; set; }

	List<IRewardExploreConfirmButton>? ButtonInfoList { get; set; }

	List<IRewardExploreTargetReached>? TargetReached { get; set; }

	IRewardExploreToggle? StateToggle { get; set; }

	Action? OnCloseCallback { get; set; }

	string? Tip { get; set; }

	Action<bool>? FinishCallback { get; set; }

	bool? IsShowOnlineChallengePlayer { get; set; }

	List<IRewardExploreFriendData>? ExploreFriendDataList { get; set; }

	ReachTargetData? ScoreReachedData { get; set; }

	bool? IsRewardMultiLine { get; set; }

	AccumulatedScoreData? AccumulatedScoreData { get; set; }

	string? TitleTextId { get; set; }

	IBabelTowerSuccessData? BabelTowerSuccessData { get; set; }

	bool? IsBagFull { get; set; }

	IDangoAbyssSuccessData? DangoAbyssSuccessData { get; set; }

	IHonamiTowerSuccessData? HonamiTowerSuccessData { get; set; }

	IRoguelikeBossChallengeData? RoguelikeBossChallengeData { get; set; }
}
