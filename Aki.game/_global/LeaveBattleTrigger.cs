using System;
using System.Collections.Generic;
using CSharpScript.Game.Common.Event;
using CSharpScript.Utils;

public class LeaveBattleTrigger : Trigger
{
	private bool NotTryTriggerOnActive;

	public LeaveBattleTrigger(ITriggerConfig? c, int h, CharacterTriggerComponent? o, Dictionary<string, Func<TFormulaValue[], TFormulaValue>> f, TTriggerCallback? cb, TTriggerChecker? ck)
		: base(c, h, o, f, cb, ck)
	{
	}

	public override void OnInitParams(string[] triggerParams)
	{
		NotTryTriggerOnActive = Convert.ToInt32((triggerParams.Length > 1) ? triggerParams[1] : "0") == 1;
	}

	protected override void OnActive()
	{
		EventSystem.Instance.Add<bool>(EEventName.OnBattleStateChanged, OnEvent);
		if (!NotTryTriggerOnActive && !FormationDataController.Instance.GlobalIsInFight)
		{
			OnEvent(isInBattleState: false);
		}
	}

	protected override void OnInactive()
	{
		EventSystem.Instance.Remove<bool>(EEventName.OnBattleStateChanged, OnEvent);
	}

	private void OnEvent(bool isInBattleState)
	{
		if ((Checker == null || Checker()) && !isInBattleState)
		{
			EvaluateAndExecute(new Dictionary<string, TFormulaValue>());
		}
	}

	public override string GetDebugTriggerType()
	{
		return string.Empty;
	}
}
