namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ICheckDollGrabMachineFinishedT
{
	public ECondition Type { get; set; }

	public TTargetEntityUnion Target { get; set; }

	public ICheckDollGrabMachineFinishedT()
	{
		Type = ECondition.CompareVar;
		Target = null;
	}
}
