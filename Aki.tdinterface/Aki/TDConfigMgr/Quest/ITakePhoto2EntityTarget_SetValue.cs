namespace Aki.TDConfigMgr.Quest;

public class ITakePhoto2EntityTarget_SetValue
{
	public ETakePhoto2TargetType Type;

	public bool? IsOptionalTarget;

	public ITakePhoto2TargetCameraDistanceCondition? TargetCameraDistanceCondition;

	public int EntityId;

	public ITakePhoto2TargetPosByRangeCondition? TargetPosCondition;

	public ITakePhoto2TargetPlayMontageCondition? TargetPlayMontageCondition;

	public ITakePhoto2TargetAnsTagCondition? TargetAnsTagCondition;

	public ITakePhoto2TargetPartCondition? TargetPartCondition;
}
