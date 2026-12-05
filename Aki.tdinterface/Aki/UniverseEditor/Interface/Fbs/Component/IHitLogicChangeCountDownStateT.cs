namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IHitLogicChangeCountDownStateT
{
	public EHitLogicType Type { get; set; }

	public IHitLogicChangeCountDownStateT()
	{
		Type = EHitLogicType.ChangeNextState;
	}
}
