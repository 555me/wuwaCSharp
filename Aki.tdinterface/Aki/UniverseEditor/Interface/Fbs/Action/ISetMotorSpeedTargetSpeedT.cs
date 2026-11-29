using Aki.UniverseEditor.Interface.Fbs.Common;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISetMotorSpeedTargetSpeedT
{
	public EMotorSpeedType Type { get; set; }

	public float TargetSpeed { get; set; }

	public float TransitionTime { get; set; }

	public TEaseCurveTypeUnion ChangeSpeedCurve { get; set; }

	public bool NotAllowSpeedAdjustmentIfExceed { get; set; }

	public bool NotAllowSpeedAdjustmentIfBelow { get; set; }

	public byte NullMask { get; set; }

	public ISetMotorSpeedTargetSpeedT()
	{
		Type = EMotorSpeedType.TargetSpeed;
		TargetSpeed = 0f;
		TransitionTime = 0f;
		ChangeSpeedCurve = null;
		NotAllowSpeedAdjustmentIfExceed = false;
		NotAllowSpeedAdjustmentIfBelow = false;
		NullMask = 0;
	}
}
