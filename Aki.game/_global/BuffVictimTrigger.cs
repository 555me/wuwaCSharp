using System;
using System.Collections.Generic;
using CSharpScript.Utils;

public class BuffVictimTrigger(ITriggerConfig? c, int h, CharacterTriggerComponent? o, Dictionary<string, Func<TFormulaValue[], TFormulaValue>> f, TTriggerCallback? cb, TTriggerChecker? ck) : Trigger(c, h, o, f, cb, ck)
{
	protected enum EBuffVictimListenIdType
	{
		BuffId,
		BuffGroupId
	}

	protected ETriggerTargetType TargetType;

	protected readonly Dictionary<long, List<(int, int)>> ListenBuffIds = new Dictionary<long, List<(int, int)>>();

	public override void OnInitParams(string[] triggerParams)
	{
		TargetType = (ETriggerTargetType)Convert.ToInt32((triggerParams.Length != 0) ? triggerParams[0] : "0");
		ListenBuffIds.Clear();
		for (int i = 1; i < triggerParams.Length; i++)
		{
			string[] array = triggerParams[i].Split('#');
			if (array.Length < 3)
			{
				continue;
			}
			int direction = Convert.ToInt32(array[0]);
			int threshold = Convert.ToInt32(array[2]);
			if (Convert.ToInt32((array.Length > 3) ? array[3] : "0") == 0)
			{
				long buffId = Convert.ToInt64(array[1]);
				AddBuffIdToListen(buffId, direction, threshold);
				continue;
			}
			long[] buffIdsByGroup = BuffController.GetBuffIdsByGroup(Convert.ToInt32(array[1]));
			foreach (long buffId2 in buffIdsByGroup)
			{
				AddBuffIdToListen(buffId2, direction, threshold);
			}
		}
	}

	private void AddBuffIdToListen(long buffId, int direction, int threshold)
	{
		if (!ListenBuffIds.TryGetValue(buffId, out List<(int, int)> value))
		{
			value = new List<(int, int)>();
			ListenBuffIds[buffId] = value;
		}
		value.Add((direction, threshold));
	}

	protected override void OnActive()
	{
		CharacterTriggerComponent? ownerTriggerComp = OwnerTriggerComp;
		object target = TriggerUtils.GetTarget((ownerTriggerComp != null) ? ((EntityComponent)ownerTriggerComp).Entity : null, TargetType);
		if (target == null)
		{
			return;
		}
		foreach (long key in ListenBuffIds.Keys)
		{
			AbilityEvent.Instance.Add(target, EAbilityEventName.BuffStackChanged, key, new Action<long, int, int, Entity>(OnEvent));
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
		foreach (long key in ListenBuffIds.Keys)
		{
			AbilityEvent.Instance.Remove(target, EAbilityEventName.BuffStackChanged, key, new Action<long, int, int, Entity>(OnEvent));
		}
	}

	private void OnEvent(long buffId, int oldStack, int newStack, Entity victim)
	{
		if ((Checker != null && !Checker()) || !ListenBuffIds.TryGetValue(buffId, out List<(int, int)> value))
		{
			return;
		}
		bool flag = false;
		for (int i = 0; i < value.Count; i++)
		{
			int item = value[i].Item1;
			int item2 = value[i].Item2;
			if ((item == 0 && newStack >= item2 && oldStack < item2) || (item == 1 && newStack <= item2 && oldStack > item2) || (item == 2 && newStack >= item2) || (item == 3 && newStack <= item2))
			{
				flag = true;
				break;
			}
		}
		if (flag)
		{
			EvaluateAndExecute(new Dictionary<string, TFormulaValue>
			{
				["BuffId"] = buffId,
				["OldStack"] = oldStack,
				["NewStack"] = newStack,
				["Victim"] = victim
			});
		}
	}

	public override string GetDebugTriggerType()
	{
		return string.Empty;
	}
}
