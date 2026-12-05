using System;

namespace CSharpScript.Game.Render;

public class WuYinQuBattleStateIdle : WuYinQuBattleStateBase
{
	public WuYinQuBattleStateIdle(WuYinQuBattleActor Owner, EWuYinQuBattleState State, StateMachine<WuYinQuBattleActor, EWuYinQuBattleState>? StateMachine = null)
		: base(Owner, State, StateMachine)
	{
	}

	protected override void OnStart()
	{
		((StateBase<WuYinQuBattleActor, EWuYinQuBattleState>)(object)this).OnEnter((EWuYinQuBattleState?)EWuYinQuBattleState.Idle);
	}

	protected override void OnEnter(EWuYinQuBattleState? lastState)
	{
		Log.Instance.Info((ELogModule)76, (ELogAuthor)11, "进入idle状态", default(ReadOnlySpan<(string, object)>));
		((StateBase<WuYinQuBattleActor, EWuYinQuBattleState>)(object)this).Owner.当前状态 = "静止状态";
	}

	protected override void OnUpdate(float delta)
	{
	}

	protected override void OnExit(EWuYinQuBattleState lastState)
	{
	}
}
