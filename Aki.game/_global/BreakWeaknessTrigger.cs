using System;
using System.Collections.Generic;
using CSharpScript.Game.Common.Event;
using CSharpScript.Utils;

public class BreakWeaknessTrigger : Trigger
{
	protected ETriggerTargetType TargetType;

	public BreakWeaknessTrigger(ITriggerConfig? c, int h, CharacterTriggerComponent? o, Dictionary<string, Func<TFormulaValue[], TFormulaValue>> f, TTriggerCallback? cb, TTriggerChecker? ck)
		: base(c, h, o, f, cb, ck)
	{
	}

	public override void OnInitParams(string[] triggerParams)
	{
		TargetType = (ETriggerTargetType)Convert.ToInt32((triggerParams.Length != 0) ? triggerParams[0] : "0");
	}

	protected override void OnActive()
	{
		CharacterTriggerComponent? ownerTriggerComp = OwnerTriggerComp;
		object target = TriggerUtils.GetTarget((ownerTriggerComp != null) ? ((EntityComponent)ownerTriggerComp).Entity : null, TargetType);
		if (target != null && !EventSystem.Instance.HasWithTarget<Entity, Entity, string>(target, EEventName.TriggerBreakWeakness, OnEvent))
		{
			EventSystem.Instance.AddWithTarget<Entity, Entity, string>(target, EEventName.TriggerBreakWeakness, OnEvent);
		}
	}

	protected override void OnInactive()
	{
		CharacterTriggerComponent? ownerTriggerComp = OwnerTriggerComp;
		object target = TriggerUtils.GetTarget((ownerTriggerComp != null) ? ((EntityComponent)ownerTriggerComp).Entity : null, TargetType);
		if (target != null && EventSystem.Instance.HasWithTarget<Entity, Entity, string>(target, EEventName.TriggerBreakWeakness, OnEvent))
		{
			EventSystem.Instance.RemoveWithTarget<Entity, Entity, string>(target, EEventName.TriggerBreakWeakness, OnEvent);
		}
	}

	private void OnEvent(Entity attacker, Entity target, string targetSocket)
	{
		if (Checker == null || Checker())
		{
			EvaluateAndExecute(new Dictionary<string, TFormulaValue>
			{
				["Attacker"] = attacker,
				["Target"] = target,
				["TargetSocket"] = targetSocket
			});
		}
	}

	public override string GetDebugTriggerType()
	{
		return string.Empty;
	}
}
