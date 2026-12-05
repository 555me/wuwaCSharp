using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class ITakePhoto2TargetEntityTypeT
{
	public ETakePhoto2TargetType Type { get; set; }

	public bool IsOptionalTarget { get; set; }

	public ITakePhoto2TargetCameraDistanceConditionT TargetCameraDistanceCondition { get; set; }

	public IEntityCategoryT EntityCategory { get; set; }

	public ITakePhoto2TargetPosByRangeConditionT TargetPosCondition { get; set; }

	public ITakePhoto2TargetPlayMontageConditionT TargetPlayMontageCondition { get; set; }

	public ITakePhoto2TargetAnsTagConditionT TargetAnsTagCondition { get; set; }

	public int TargetSatisfiedCount { get; set; }

	public byte NullMask { get; set; }

	public ITakePhoto2TargetEntityTypeT()
	{
		Type = ETakePhoto2TargetType.Entity;
		IsOptionalTarget = false;
		TargetCameraDistanceCondition = null;
		EntityCategory = null;
		TargetPosCondition = null;
		TargetPlayMontageCondition = null;
		TargetAnsTagCondition = null;
		TargetSatisfiedCount = 0;
		NullMask = 0;
	}
}
