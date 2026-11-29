namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class ITakePhoto2EntityTargetT
{
	public ETakePhoto2TargetType Type { get; set; }

	public bool IsOptionalTarget { get; set; }

	public ITakePhoto2TargetCameraDistanceConditionT TargetCameraDistanceCondition { get; set; }

	public int EntityId { get; set; }

	public ITakePhoto2TargetPosByRangeConditionT TargetPosCondition { get; set; }

	public ITakePhoto2TargetPlayMontageConditionT TargetPlayMontageCondition { get; set; }

	public ITakePhoto2TargetAnsTagConditionT TargetAnsTagCondition { get; set; }

	public ITakePhoto2TargetPartConditionT TargetPartCondition { get; set; }

	public byte NullMask { get; set; }

	public ITakePhoto2EntityTargetT()
	{
		Type = ETakePhoto2TargetType.Entity;
		IsOptionalTarget = false;
		TargetCameraDistanceCondition = null;
		EntityId = 0;
		TargetPosCondition = null;
		TargetPlayMontageCondition = null;
		TargetAnsTagCondition = null;
		TargetPartCondition = null;
		NullMask = 0;
	}
}
