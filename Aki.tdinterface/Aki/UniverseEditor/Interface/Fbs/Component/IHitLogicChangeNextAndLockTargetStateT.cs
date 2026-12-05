namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IHitLogicChangeNextAndLockTargetStateT
{
	public EHitLogicType Type { get; set; }

	public string TargetState { get; set; }

	public IHitLogicChangeNextAndLockTargetStateT()
	{
		Type = EHitLogicType.ChangeNextState;
		TargetState = null;
	}
}
