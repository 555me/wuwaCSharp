using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Condition;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IQuestFailedConditionT
{
	public ITimerConfigT Timer { get; set; }

	public ITimeRangeT TimeRange { get; set; }

	public bool CanGiveUp { get; set; }

	public string TidGiveUpText { get; set; }

	public string TidGiveUpConfirmText { get; set; }

	public bool IsTransferFailure { get; set; }

	public bool IsTeamDeathFailure { get; set; }

	public bool IsNonAiTeamDeathFailure { get; set; }

	public bool IsLeaveDungeonFailure { get; set; }

	public List<int> CheckDungeonFailure { get; set; }

	public IRangeLimitingConditionT RangeLimiting { get; set; }

	public IEntityDistanceLimitingConditionT EntityDistanceLimiting { get; set; }

	public IQuestFailedConditionEntityAlertT EntityAlert { get; set; }

	public IQuestFailedConditionEntityDeathT EntityDeathCondition { get; set; }

	public IQuestFailedConditionEntityStateT EntityStateCondition { get; set; }

	public ISneakPlayConditionT SneakPlayCondition { get; set; }

	public IQuestFailedConditionPlayerMotionStateT PlayerMotionStateCondition { get; set; }

	public IQuestFailedConditionPlayerMovementModeT PlayerMovementModeCondition { get; set; }

	public ICheckDataLayerT CheckDataLayer { get; set; }

	public IFailedTeleportT FailedTeleport { get; set; }

	public IAddTimeConfigT AddTimeConfig { get; set; }

	public ICompareVarConditionInQuestFailedT CompareVar { get; set; }

	public IRecallFishingBoatT RecallVehicle { get; set; }

	public bool SwitchGameDifficulty { get; set; }

	public byte NullMask { get; set; }

	public IQuestFailedConditionT()
	{
		Timer = null;
		TimeRange = null;
		CanGiveUp = false;
		TidGiveUpText = null;
		TidGiveUpConfirmText = null;
		IsTransferFailure = false;
		IsTeamDeathFailure = false;
		IsNonAiTeamDeathFailure = false;
		IsLeaveDungeonFailure = false;
		CheckDungeonFailure = null;
		RangeLimiting = null;
		EntityDistanceLimiting = null;
		EntityAlert = null;
		EntityDeathCondition = null;
		EntityStateCondition = null;
		SneakPlayCondition = null;
		PlayerMotionStateCondition = null;
		PlayerMovementModeCondition = null;
		CheckDataLayer = null;
		FailedTeleport = null;
		AddTimeConfig = null;
		CompareVar = null;
		RecallVehicle = null;
		SwitchGameDifficulty = false;
		NullMask = 0;
	}
}
