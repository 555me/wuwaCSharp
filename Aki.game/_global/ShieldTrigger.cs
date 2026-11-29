using System;
using System.Collections.Generic;
using CSharpScript.Utils;

public class ShieldTrigger : Trigger
{
	protected ETriggerTargetType TargetType;

	public ShieldTrigger(ITriggerConfig? c, int h, CharacterTriggerComponent? o, Dictionary<string, Func<TFormulaValue[], TFormulaValue>> f, TTriggerCallback? cb, TTriggerChecker? ck)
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
		if (target != null)
		{
			AbilityEvent.Instance.Add(target, EAbilityEventName.ShieldChange, 0L, new Action<Entity, float, float, int, int>(OnEvent));
		}
	}

	protected override void OnInactive()
	{
		CharacterTriggerComponent? ownerTriggerComp = OwnerTriggerComp;
		object target = TriggerUtils.GetTarget((ownerTriggerComp != null) ? ((EntityComponent)ownerTriggerComp).Entity : null, TargetType);
		if (target != null)
		{
			AbilityEvent.Instance.Remove(target, EAbilityEventName.ShieldChange, 0L, new Action<Entity, float, float, int, int>(OnEvent));
		}
	}

	private void OnEvent(Entity victim, float oldShieldValue, float newShieldValue, int updateType, int shieldId)
	{
		if (Checker == null || Checker())
		{
			EvaluateAndExecute(new Dictionary<string, TFormulaValue>
			{
				["Victim"] = victim,
				["OldShieldValue"] = oldShieldValue,
				["NewShieldValue"] = newShieldValue,
				["UpdateType"] = updateType,
				["ShieldId"] = shieldId
			});
		}
	}

	public override string GetDebugTriggerType()
	{
		return string.Empty;
	}
}
