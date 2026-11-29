namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ICheckEnterTriggerDirTypeVelocityDirAngleT
{
	public ECheckEnterTriggerDirType Type { get; set; }

	public IEllipseConeRangeT AngleRange { get; set; }

	public ICheckEnterTriggerDirTypeVelocityDirAngleT()
	{
		Type = ECheckEnterTriggerDirType.ForwardAngle;
		AngleRange = null;
	}
}
