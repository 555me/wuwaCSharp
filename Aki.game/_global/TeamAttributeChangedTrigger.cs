using System;
using System.Collections.Generic;
using CSharpScript.Utils;

public class TeamAttributeChangedTrigger(ITriggerConfig? c, int h, CharacterTriggerComponent? o, Dictionary<string, Func<TFormulaValue[], TFormulaValue>> f, TTriggerCallback? cb, TTriggerChecker? ck) : Trigger(c, h, o, f, cb, ck)
{
	protected EFormationAttributeId AttributeId = EFormationAttributeId.Strength;

	public override void OnInitParams(string[] triggerParams)
	{
		AttributeId = (EFormationAttributeId)Convert.ToInt32((triggerParams.Length != 0) ? triggerParams[0] : "0");
	}

	protected override void OnActive()
	{
		float num = FormationAttributeController.Instance?.GetValue(AttributeId) ?? 0f;
		OnEvent(AttributeId, num, num);
		FormationAttributeController.Instance?.AddValueListener(AttributeId, OnEvent);
	}

	protected override void OnInactive()
	{
		FormationAttributeController.Instance?.RemoveValueListener(AttributeId, OnEvent);
	}

	protected void OnEvent(EFormationAttributeId attrId, float newValue, float oldValue)
	{
		if (Checker == null || Checker())
		{
			EvaluateAndExecute(new Dictionary<string, TFormulaValue>
			{
				["NewValue"] = newValue,
				["OldValue"] = oldValue,
				["MaxValue"] = FormationAttributeController.Instance?.GetMax(attrId) ?? 0f
			});
		}
	}

	public override string GetDebugTriggerType()
	{
		return string.Empty;
	}
}
