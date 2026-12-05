using System.Collections.Generic;

namespace CSharpScript.Game.Module.ItemReward;

public interface IExtendRewardInfo
{
	List<RewardItemData>? ItemList { get; set; }

	List<IRewardProgress>? ProgressQueue { get; set; }

	IRewardExploreRecord? ExploreRecordInfo { get; set; }

	List<IRewardExploreBar>? ExploreBarDataList { get; set; }

	List<IRewardExploreFriendData>? ExploreFriendDataList { get; set; }

	List<IRewardExploreConfirmButton>? ButtonInfoList { get; set; }

	List<IRewardExploreTargetReached>? TargetReached { get; set; }

	IRewardExploreScoreBelongHalfArea? ScoreHalfArea { get; set; }

	ReachTargetData? ScoreReached { get; set; }

	IRewardExploreToggle? StateToggle { get; set; }

	AccumulatedScoreData? AccumulatedScoreData { get; set; }

	IBabelTowerSuccessData? BabelTowerSuccessData { get; set; }

	IDangoAbyssSuccessData? DangoAbyssSuccessData { get; set; }

	IHonamiTowerSuccessData? HonamiTowerSuccessData { get; set; }

	IRoguelikeBossChallengeData? RoguelikeBossChallengeData { get; set; }
}
