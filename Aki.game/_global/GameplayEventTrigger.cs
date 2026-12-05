using System;
using System.Collections.Generic;
using CSharpScript.Utils;
using UnrealEngine;

public class GameplayEventTrigger : Trigger
{
	protected int TagId;

	public GameplayEventTrigger(ITriggerConfig? c, int h, CharacterTriggerComponent? o, Dictionary<string, Func<TFormulaValue[], TFormulaValue>> f, TTriggerCallback? cb, TTriggerChecker? ck)
		: base(c, h, o, f, cb, ck)
	{
	}

	public override void OnInitParams(string[] triggerParams)
	{
		string text = ((triggerParams.Length != 0) ? triggerParams[0].Trim() : string.Empty);
		TagId = GameplayTagUtils.GetTagIdByName(text);
	}

	protected override void OnActive()
	{
		CharacterTriggerComponent? ownerTriggerComp = OwnerTriggerComp;
		object obj;
		if (ownerTriggerComp == null)
		{
			obj = null;
		}
		else
		{
			Entity entity = ((EntityComponent)ownerTriggerComp).Entity;
			obj = ((entity != null) ? entity.GetComponent<BaseAbilityComponent>() : null);
		}
		((BaseAbilityComponent)obj)?.AddGameplayEventListener(TagId, (TGameplayEventCallback)OnEvent);
	}

	protected override void OnInactive()
	{
		CharacterTriggerComponent? ownerTriggerComp = OwnerTriggerComp;
		object obj;
		if (ownerTriggerComp == null)
		{
			obj = null;
		}
		else
		{
			Entity entity = ((EntityComponent)ownerTriggerComp).Entity;
			obj = ((entity != null) ? entity.GetComponent<BaseAbilityComponent>() : null);
		}
		((BaseAbilityComponent)obj)?.RemoveGameplayEventListener(TagId, (TGameplayEventCallback)OnEvent);
	}

	private void OnEvent(int _, FGameplayEventData payload)
	{
		if (Checker == null || Checker())
		{
			WorldEntity worldEntity = ((payload.Target == null) ? null : ActorUtils.GetEntityByActor(payload.Target, showLog: false)?.Entity);
			EvaluateAndExecute(new Dictionary<string, TFormulaValue> { ["Target"] = (Entity)(object)worldEntity });
		}
	}

	public override string GetDebugTriggerType()
	{
		return string.Empty;
	}
}
