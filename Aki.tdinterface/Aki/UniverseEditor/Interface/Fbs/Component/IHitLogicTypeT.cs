namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IHitLogicTypeT
{
	public EHitLogicType Type { get; set; }

	public IHitLogicTypeT()
	{
		Type = EHitLogicType.ChangeNextState;
	}
}
