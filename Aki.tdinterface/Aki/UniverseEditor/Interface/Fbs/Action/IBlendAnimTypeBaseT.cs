namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IBlendAnimTypeBaseT
{
	public EBlendAnimType Type { get; set; }

	public IBlendAnimTypeBaseT()
	{
		Type = EBlendAnimType.StateMachine;
	}
}
