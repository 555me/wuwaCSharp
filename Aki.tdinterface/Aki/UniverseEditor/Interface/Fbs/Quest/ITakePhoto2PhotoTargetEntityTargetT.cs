namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class ITakePhoto2PhotoTargetEntityTargetT
{
	public ETakePhoto2TargetType Type { get; set; }

	public bool IsOptionalTarget { get; set; }

	public ITakePhoto2TargetCameraDistanceConditionT TargetCameraDistanceCondition { get; set; }

	public int EntityId { get; set; }

	public ITakePhoto2TargetPosByRangeConditionT TargetPosCondition { get; set; }

	public byte NullMask { get; set; }

	public ITakePhoto2PhotoTargetEntityTargetT()
	{
		Type = ETakePhoto2TargetType.Entity;
		IsOptionalTarget = false;
		TargetCameraDistanceCondition = null;
		EntityId = 0;
		TargetPosCondition = null;
		NullMask = 0;
	}
}
