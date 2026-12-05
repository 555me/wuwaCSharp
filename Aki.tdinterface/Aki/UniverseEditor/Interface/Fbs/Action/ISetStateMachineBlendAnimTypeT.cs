namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISetStateMachineBlendAnimTypeT
{
	public EBlendAnimType Type { get; set; }

	public EBlendAnimState State { get; set; }

	public ISetStateMachineBlendAnimTypeT()
	{
		Type = EBlendAnimType.StateMachine;
		State = EBlendAnimState.CombatIdle;
	}
}
