namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ICheckEnterTriggerDirTypeT
{
	public ECheckEnterTriggerDirType Type { get; set; }

	public ICheckEnterTriggerDirTypeT()
	{
		Type = ECheckEnterTriggerDirType.ForwardAngle;
	}
}
