namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class IComparePlayerMotionState2T
{
	public ECondition Type { get; set; }

	public EPlayerMotionState MotionState { get; set; }

	public ECompare Compare { get; set; }

	public TOnlinePlayerConditionTargetUnion OnlinePlayerConditionTargetOption { get; set; }

	public IComparePlayerMotionState2T()
	{
		Type = ECondition.CompareVar;
		MotionState = EPlayerMotionState.Ground;
		Compare = ECompare.Eq;
		OnlinePlayerConditionTargetOption = null;
	}
}
