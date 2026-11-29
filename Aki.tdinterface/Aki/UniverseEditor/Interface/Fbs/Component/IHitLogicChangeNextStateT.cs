namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IHitLogicChangeNextStateT
{
	public EHitLogicType Type { get; set; }

	public IHitLogicChangeNextStateT()
	{
		Type = EHitLogicType.ChangeNextState;
	}
}
