using System;
using System.Collections.Generic;
using CSharpScript.Utils;

public class BuffInstigatorTrigger(ITriggerConfig? c, int h, CharacterTriggerComponent? o, Dictionary<string, Func<TFormulaValue[], TFormulaValue>> f, TTriggerCallback? cb, TTriggerChecker? ck) : Trigger(c, h, o, f, cb, ck)
{
	protected ETriggerTargetType TargetType;

	protected readonly HashSet<long> ListenBuffIds = new HashSet<long>();

	protected bool NotIncludeBornBuff;

	public override void OnInitParams(string[] triggerParams)
	{
		TargetType = (ETriggerTargetType)Convert.ToInt32((triggerParams.Length != 0) ? triggerParams[0] : "0");
		ListenBuffIds.Clear();
		string[] array = ((triggerParams.Length > 1) ? triggerParams[1] : string.Empty).Split('#');
		for (int i = 0; i < array.Length; i++)
		{
			if (long.TryParse(array[i], out var result) && result > 0)
			{
				ListenBuffIds.Add(result);
			}
		}
		NotIncludeBornBuff = ((triggerParams.Length > 2) ? triggerParams[2] : "0") == "1";
		string[] array2 = ((triggerParams.Length > 3) ? triggerParams[3] : string.Empty).Split('#');
		for (int j = 0; j < array2.Length; j++)
		{
			if (int.TryParse(array2[j], out var result2) && result2 > 0)
			{
				long[] buffIdsByGroup = BuffController.GetBuffIdsByGroup(result2);
				foreach (long item in buffIdsByGroup)
				{
					ListenBuffIds.Add(item);
				}
			}
		}
	}

	protected override void OnActive()
	{
		CharacterTriggerComponent? ownerTriggerComp = OwnerTriggerComp;
		object target = TriggerUtils.GetTarget((ownerTriggerComp != null) ? ((EntityComponent)ownerTriggerComp).Entity : null, TargetType);
		if (target == null)
		{
			return;
		}
		foreach (long listenBuffId in ListenBuffIds)
		{
			AbilityEvent.Instance.Add(target, EAbilityEventName.AddBuffToOthers, listenBuffId, new Action<long, Entity, Entity, bool?>(OnEvent));
		}
	}

	protected override void OnInactive()
	{
		CharacterTriggerComponent? ownerTriggerComp = OwnerTriggerComp;
		object target = TriggerUtils.GetTarget((ownerTriggerComp != null) ? ((EntityComponent)ownerTriggerComp).Entity : null, TargetType);
		if (target == null)
		{
			return;
		}
		foreach (long listenBuffId in ListenBuffIds)
		{
			AbilityEvent.Instance.Remove(target, EAbilityEventName.AddBuffToOthers, listenBuffId, new Action<long, Entity, Entity, bool?>(OnEvent));
		}
	}

	private void OnEvent(long buffId, Entity victim, Entity attacker, bool? bornBuff)
	{
		if ((Checker == null || Checker()) && (!NotIncludeBornBuff || bornBuff != true))
		{
			EvaluateAndExecute(new Dictionary<string, TFormulaValue>
			{
				["BuffId"] = buffId,
				["Victim"] = victim,
				["Attacker"] = attacker
			});
		}
	}

	public override string GetDebugTriggerType()
	{
		return string.Empty;
	}
}
