using System;
using System.Collections.Generic;
using CSharpScript.Utils;

public class BuffStackInstigatorTrigger(ITriggerConfig? c, int h, CharacterTriggerComponent? o, Dictionary<string, Func<TFormulaValue[], TFormulaValue>> f, TTriggerCallback? cb, TTriggerChecker? ck) : Trigger(c, h, o, f, cb, ck)
{
	protected ETriggerTargetType TargetType;

	protected readonly HashSet<long> ListenBuffIds = new HashSet<long>();

	protected bool HasValidConfig = true;

	public override void OnInitParams(string[] triggerParams)
	{
		HasValidConfig = true;
		ListenBuffIds.Clear();
		ETriggerTargetType eTriggerTargetType = (ETriggerTargetType)Convert.ToInt32((triggerParams.Length != 0) ? triggerParams[0] : "0");
		if (eTriggerTargetType != ETriggerTargetType.Self && eTriggerTargetType != ETriggerTargetType.LocalFormation && eTriggerTargetType != ETriggerTargetType.AllFormation)
		{
			SetInvalidConfig(triggerParams);
			return;
		}
		TargetType = eTriggerTargetType;
		string[] array = ((triggerParams.Length > 1) ? triggerParams[1] : string.Empty).Split('#');
		if (array.Length == 0 || string.IsNullOrEmpty(array[0]))
		{
			SetInvalidConfig(triggerParams);
			return;
		}
		for (int i = 0; i < array.Length; i++)
		{
			if (!long.TryParse(array[i], out var result) || result <= 0)
			{
				SetInvalidConfig(triggerParams);
				return;
			}
			ListenBuffIds.Add(result);
		}
		if (ListenBuffIds.Count <= 0)
		{
			SetInvalidConfig(triggerParams);
		}
	}

	private void SetInvalidConfig(string[] triggerParams)
	{
		HasValidConfig = false;
		ListenBuffIds.Clear();
		CombatLog instance = CombatLog.Instance;
		CharacterTriggerComponent? ownerTriggerComp = OwnerTriggerComp;
		Entity entity = ((ownerTriggerComp != null) ? ((EntityComponent)ownerTriggerComp).Entity : null);
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("triggerName", GetDebugName());
		buffer[1] = ("params", triggerParams);
		instance.Error(CombatLog.EDebugModule.PassiveSkill, entity, "BuffStackInstigatorTrigger参数错误", buffer);
	}

	protected override void OnActive()
	{
		if (!HasValidConfig)
		{
			return;
		}
		CharacterTriggerComponent? ownerTriggerComp = OwnerTriggerComp;
		object target = TriggerUtils.GetTarget((ownerTriggerComp != null) ? ((EntityComponent)ownerTriggerComp).Entity : null, TargetType);
		if (target == null)
		{
			return;
		}
		foreach (long listenBuffId in ListenBuffIds)
		{
			AbilityEvent.Instance.Add(target, EAbilityEventName.BuffStackInstigatorChanged, listenBuffId, new Action<long, int, int, Entity, Entity>(OnEvent));
		}
	}

	protected override void OnInactive()
	{
		if (!HasValidConfig)
		{
			return;
		}
		CharacterTriggerComponent? ownerTriggerComp = OwnerTriggerComp;
		object target = TriggerUtils.GetTarget((ownerTriggerComp != null) ? ((EntityComponent)ownerTriggerComp).Entity : null, TargetType);
		if (target == null)
		{
			return;
		}
		foreach (long listenBuffId in ListenBuffIds)
		{
			AbilityEvent.Instance.Remove(target, EAbilityEventName.BuffStackInstigatorChanged, listenBuffId, new Action<long, int, int, Entity, Entity>(OnEvent));
		}
	}

	private void OnEvent(long buffId, int oldStack, int newStack, Entity victim, Entity attacker)
	{
		if (Checker == null || Checker())
		{
			EvaluateAndExecute(new Dictionary<string, TFormulaValue>
			{
				["BuffId"] = buffId,
				["OldStack"] = oldStack,
				["NewStack"] = newStack,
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
