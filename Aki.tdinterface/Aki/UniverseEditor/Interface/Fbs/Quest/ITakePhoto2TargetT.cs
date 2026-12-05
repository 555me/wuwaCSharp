namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class ITakePhoto2TargetT
{
	public ETakePhoto2TargetType Type { get; set; }

	public bool IsOptionalTarget { get; set; }

	public ITakePhoto2TargetCameraDistanceConditionT TargetCameraDistanceCondition { get; set; }

	public byte NullMask { get; set; }

	public ITakePhoto2TargetT()
	{
		Type = ETakePhoto2TargetType.Entity;
		IsOptionalTarget = false;
		TargetCameraDistanceCondition = null;
		NullMask = 0;
	}
}
