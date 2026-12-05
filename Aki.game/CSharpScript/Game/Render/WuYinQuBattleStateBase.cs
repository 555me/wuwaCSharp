namespace CSharpScript.Game.Render;

public abstract class WuYinQuBattleStateBase : StateBase<WuYinQuBattleActor, EWuYinQuBattleState>
{
	protected WuYinQuBattleStateBase(WuYinQuBattleActor Owner, EWuYinQuBattleState State, StateMachine<WuYinQuBattleActor, EWuYinQuBattleState>? StateMachine = null)
		: base(Owner, State, StateMachine)
	{
	}

	protected abstract override void OnEnter(EWuYinQuBattleState? lastState);

	protected abstract override void OnUpdate(float delta);

	protected abstract override void OnExit(EWuYinQuBattleState lastState);
}
