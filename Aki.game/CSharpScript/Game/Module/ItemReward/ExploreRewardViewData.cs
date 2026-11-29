using System;
using System.Collections.Generic;

namespace CSharpScript.Game.Module.ItemReward;

public class ExploreRewardViewData : IExploreRewardViewData
{
	public int ConfigId { get; set; }

	public bool IsSuccess { get; set; }

	public List<RewardItemData>? RewardItemDataList { get; set; }

	public IRewardExploreRecord? ExploreRecordInfo { get; set; }

	public List<IRewardExploreBar>? ExploreBarDataList { get; set; }

	public List<IRewardExploreConfirmButton>? ButtonInfoList { get; set; }

	public List<IRewardExploreTargetReached>? TargetReached { get; set; }

	public IRewardExploreToggle? StateToggle { get; set; }

	public Action? OnCloseCallback { get; set; }

	public string? Tip { get; set; }

	public Action<bool>? FinishCallback { get; set; }

	public bool? IsShowOnlineChallengePlayer { get; set; }

	public List<IRewardExploreFriendData>? ExploreFriendDataList { get; set; }

	public ReachTargetData? ScoreReachedData { get; set; }

	public bool? IsRewardMultiLine { get; set; }

	public AccumulatedScoreData? AccumulatedScoreData { get; set; }

	public string? TitleTextId { get; set; }

	public IBabelTowerSuccessData? BabelTowerSuccessData { get; set; }

	public bool? IsBagFull { get; set; }

	public IDangoAbyssSuccessData? DangoAbyssSuccessData { get; set; }

	public IHonamiTowerSuccessData? HonamiTowerSuccessData { get; set; }

	public IRoguelikeBossChallengeData? RoguelikeBossChallengeData { get; set; }
}
