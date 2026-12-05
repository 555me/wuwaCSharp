namespace Aki.TDConfigMgr.Quest;

public class ITakePhoto2TaggedActorTarget_SetValue
{
	public ETakePhoto2TargetType Type;

	public bool? IsOptionalTarget;

	public ITakePhoto2TargetCameraDistanceCondition? TargetCameraDistanceCondition;

	public string Tag;

	public ITakePhoto2TargetPosByRangeCondition? TargetPosCondition;

	public int TargetSatisfiedCount;
}
