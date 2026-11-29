using System;
using System.Collections.Generic;
using CSharpScript.Utils;

public class BuffAddFailureTrigger(ITriggerConfig? c, int h, CharacterTriggerComponent? o, Dictionary<string, Func<TFormulaValue[], TFormulaValue>> f, TTriggerCallback? cb, TTriggerChecker? ck) : Trigger(c, h, o, f, cb, ck)
{
	protected ETriggerTargetType TargetType;

	protected readonly List<long> ListenBuffIds = new List<long>();

	protected readonly List<long> ContextIds = new List<long>();

	protected readonly List<int> VictimIds = new List<int>();

	protected const int ContextCapacity = 15;

	protected bool TriggerOncePerContext;

	public override void OnInitParams(string[] triggerParams)
	{
		TargetType = (ETriggerTargetType)Convert.ToInt32((triggerParams.Length != 0) ? triggerParams[0] : "0");
		ListenBuffIds.Clear();
		string[] array = ((triggerParams.Length > 1) ? triggerParams[1] : string.Empty).Split('#');
		for (int i = 0; i < array.Length; i++)
		{
			if (long.TryParse(array[i], out var result))
			{
				ListenBuffIds.Add(result);
			}
		}
		TriggerOncePerContext = Convert.ToInt32((triggerParams.Length > 2) ? triggerParams[2] : "0") == 1;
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
			AbilityEvent.Instance.Add(target, EAbilityEventName.AddBuffFailure, listenBuffId, new Action<long, Entity, Entity, int, long?>(OnEvent));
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
			AbilityEvent.Instance.Remove(target, EAbilityEventName.AddBuffFailure, listenBuffId, new Action<long, Entity, Entity, int, long?>(OnEvent));
		}
	}

	private void OnEvent(long buffId, Entity victim, Entity attacker, int stackCount, long? bulletContextId)
	{
		if (Checker != null && !Checker())
		{
			return;
		}
		if (TriggerOncePerContext)
		{
			long checkContext = bulletContextId.GetValueOrDefault();
			int num = ContextIds.FindIndex((long v) => v == checkContext);
			if (num == -1)
			{
				ContextIds.Add(checkContext);
				VictimIds.Add(((ObjectBase)victim).Id);
				if (ContextIds.Count > 15)
				{
					ContextIds.RemoveAt(0);
					VictimIds.RemoveAt(0);
				}
			}
			else if (VictimIds[num] != ((ObjectBase)victim).Id)
			{
				return;
			}
		}
		Dictionary<string, TFormulaValue> dictionary = new Dictionary<string, TFormulaValue>
		{
			["BuffId"] = buffId,
			["Victim"] = victim,
			["Attacker"] = attacker,
			["StackCount"] = stackCount
		};
		CharacterTriggerComponent? ownerTriggerComp = OwnerTriggerComp;
		dictionary["Listener"] = ((ownerTriggerComp != null) ? ((EntityComponent)ownerTriggerComp).Entity : null);
		EvaluateAndExecute(dictionary);
	}

	public override string GetDebugTriggerType()
	{
		return string.Empty;
	}
}
