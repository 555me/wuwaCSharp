using System.Collections.Generic;

namespace CSharpScript.Game.Module.ItemReward;

public class ExtendRewardInfo : IExtendRewardInfo
{
	public List<RewardItemData>? ItemList { get; set; }

	public List<IRewardProgress>? ProgressQueue { get; set; }

	public IRewardExploreRecord? ExploreRecordInfo { get; set; }

	public List<IRewardExploreBar>? ExploreBarDataList { get; set; }

	public List<IRewardExploreFriendData>? ExploreFriendDataList { get; set; }

	public List<IRewardExploreConfirmButton>? ButtonInfoList { get; set; }

	public List<IRewardExploreTargetReached>? TargetReached { get; set; }

	public IRewardExploreScoreBelongHalfArea? ScoreHalfArea { get; set; }

	public ReachTargetData? ScoreReached { get; set; }

	public IRewardExploreToggle? StateToggle { get; set; }

	public AccumulatedScoreData? AccumulatedScoreData { get; set; }

	public IBabelTowerSuccessData? BabelTowerSuccessData { get; set; }

	public IDangoAbyssSuccessData? DangoAbyssSuccessData { get; set; }

	public IHonamiTowerSuccessData? HonamiTowerSuccessData { get; set; }

	public IRoguelikeBossChallengeData? RoguelikeBossChallengeData { get; set; }
}
