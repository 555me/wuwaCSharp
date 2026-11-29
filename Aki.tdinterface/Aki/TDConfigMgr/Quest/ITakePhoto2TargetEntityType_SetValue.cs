using Aki.TDConfigMgr.Component;

namespace Aki.TDConfigMgr.Quest;

public class ITakePhoto2TargetEntityType_SetValue
{
	public ETakePhoto2TargetType Type;

	public bool? IsOptionalTarget;

	public ITakePhoto2TargetCameraDistanceCondition? TargetCameraDistanceCondition;

	public IEntityCategory EntityCategory;

	public ITakePhoto2TargetPosByRangeCondition? TargetPosCondition;

	public ITakePhoto2TargetPlayMontageCondition? TargetPlayMontageCondition;

	public ITakePhoto2TargetAnsTagCondition? TargetAnsTagCondition;

	public int TargetSatisfiedCount;
}
