using System;
using AkiClient.Game.Aki.Render.RuntimeBP.Battle;

namespace CSharpScript.Game.Render;

public class WuYinQuBattleStateFighting2 : WuYinQuBattleStateFighting1
{
	public WuYinQuBattleStateFighting2(WuYinQuBattleActor Owner, EWuYinQuBattleState State, StateMachine<WuYinQuBattleActor, EWuYinQuBattleState>? StateMachine = null)
		: base(Owner, State, StateMachine)
	{
	}

	protected override PDA_WuYinQuBattleFightingData_C? GetFightingData()
	{
		return ((StateBase<WuYinQuBattleActor, EWuYinQuBattleState>)(object)this).Owner.WuYinQuFightingData.WuYinQuFightingData2;
	}

	protected override void OnEnter(EWuYinQuBattleState? lastState)
	{
		base.OnEnter(lastState);
		((StateBase<WuYinQuBattleActor, EWuYinQuBattleState>)(object)this).Owner.当前状态 = "战斗阶段2";
		Log.Instance.Info((ELogModule)76, (ELogAuthor)11, "进入战斗阶段2", default(ReadOnlySpan<(string, object)>));
	}

	protected override void OnExit(EWuYinQuBattleState lastState)
	{
		base.OnExit(lastState);
		Log.Instance.Info((ELogModule)76, (ELogAuthor)11, "退出战斗阶段2", default(ReadOnlySpan<(string, object)>));
	}
}
