namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ICheckEnterTriggerDirTypeForwardAngleT
{
	public ECheckEnterTriggerDirType Type { get; set; }

	public IEllipseConeRangeT AngleRange { get; set; }

	public ICheckEnterTriggerDirTypeForwardAngleT()
	{
		Type = ECheckEnterTriggerDirType.ForwardAngle;
		AngleRange = null;
	}
}
