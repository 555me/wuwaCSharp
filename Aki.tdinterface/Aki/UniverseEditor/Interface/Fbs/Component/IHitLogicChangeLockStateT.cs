namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IHitLogicChangeLockStateT
{
	public EHitLogicType Type { get; set; }

	public IHitLogicChangeLockStateT()
	{
		Type = EHitLogicType.ChangeNextState;
	}
}
