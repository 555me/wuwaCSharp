namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class ITakePhoto2TaggedActorTargetT
{
	public ETakePhoto2TargetType Type { get; set; }

	public bool IsOptionalTarget { get; set; }

	public ITakePhoto2TargetCameraDistanceConditionT TargetCameraDistanceCondition { get; set; }

	public string Tag { get; set; }

	public ITakePhoto2TargetPosByRangeConditionT TargetPosCondition { get; set; }

	public int TargetSatisfiedCount { get; set; }

	public byte NullMask { get; set; }

	public ITakePhoto2TaggedActorTargetT()
	{
		Type = ETakePhoto2TargetType.Entity;
		IsOptionalTarget = false;
		TargetCameraDistanceCondition = null;
		Tag = null;
		TargetPosCondition = null;
		TargetSatisfiedCount = 0;
		NullMask = 0;
	}
}
