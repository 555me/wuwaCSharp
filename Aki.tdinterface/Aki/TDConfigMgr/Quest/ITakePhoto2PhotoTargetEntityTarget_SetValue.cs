namespace Aki.TDConfigMgr.Quest;

public class ITakePhoto2PhotoTargetEntityTarget_SetValue
{
	public ETakePhoto2TargetType Type;

	public bool? IsOptionalTarget;

	public ITakePhoto2TargetCameraDistanceCondition? TargetCameraDistanceCondition;

	public int EntityId;

	public ITakePhoto2TargetPosByRangeCondition? TargetPosCondition;
}
