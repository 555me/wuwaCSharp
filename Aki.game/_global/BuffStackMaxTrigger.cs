using System;
using System.Collections.Generic;
using CSharpScript.Utils;

public class BuffStackMaxTrigger(ITriggerConfig? c, int h, CharacterTriggerComponent? o, Dictionary<string, Func<TFormulaValue[], TFormulaValue>> f, TTriggerCallback? cb, TTriggerChecker? ck) : Trigger(c, h, o, f, cb, ck)
{
	protected ETriggerTargetType TargetType;

	protected long ListenBuffId = -1L;

	protected bool TriggerOnAdd = true;

	protected bool HasValidConfig = true;

	public override void OnInitParams(string[] triggerParams)
	{
		HasValidConfig = true;
		ListenBuffId = -1L;
		ETriggerTargetType eTriggerTargetType = (ETriggerTargetType)Convert.ToInt32((triggerParams.Length != 0) ? triggerParams[0] : "0");
		if (eTriggerTargetType != ETriggerTargetType.Self && eTriggerTargetType != ETriggerTargetType.LocalFormation && eTriggerTargetType != ETriggerTargetType.AllFormation)
		{
			SetInvalidConfig(triggerParams);
			return;
		}
		TargetType = eTriggerTargetType;
		if (!long.TryParse((triggerParams.Length > 1) ? triggerParams[1] : string.Empty, out var result) || result <= 0)
		{
			SetInvalidConfig(triggerParams);
			return;
		}
		ListenBuffId = result;
		TriggerOnAdd = Convert.ToInt32((triggerParams.Length > 2) ? triggerParams[2] : "0") == 0;
	}

	private void SetInvalidConfig(string[] triggerParams)
	{
		HasValidConfig = false;
		ListenBuffId = -1L;
		CombatLog instance = CombatLog.Instance;
		CharacterTriggerComponent? ownerTriggerComp = OwnerTriggerComp;
		Entity entity = ((ownerTriggerComp != null) ? ((EntityComponent)ownerTriggerComp).Entity : null);
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("triggerName", GetDebugName());
		buffer[1] = ("params", triggerParams);
		instance.Error(CombatLog.EDebugModule.PassiveSkill, entity, "BuffStackMaxTrigger参数错误", buffer);
	}

	protected override void OnActive()
	{
		if (HasValidConfig)
		{
			CharacterTriggerComponent? ownerTriggerComp = OwnerTriggerComp;
			object target = TriggerUtils.GetTarget((ownerTriggerComp != null) ? ((EntityComponent)ownerTriggerComp).Entity : null, TargetType);
			if (target != null)
			{
				AbilityEvent.Instance.Add(target, EAbilityEventName.BuffStackMaxChanged, ListenBuffId, new Action<long, int, int, Entity>(OnEvent));
			}
			TryTriggerOnActive();
		}
	}

	protected override void OnInactive()
	{
		if (HasValidConfig)
		{
			CharacterTriggerComponent? ownerTriggerComp = OwnerTriggerComp;
			object target = TriggerUtils.GetTarget((ownerTriggerComp != null) ? ((EntityComponent)ownerTriggerComp).Entity : null, TargetType);
			if (target != null)
			{
				AbilityEvent.Instance.Remove(target, EAbilityEventName.BuffStackMaxChanged, ListenBuffId, new Action<long, int, int, Entity>(OnEvent));
			}
		}
	}

	private void TryTriggerOnActive()
	{
		if (!TriggerOnAdd)
		{
			return;
		}
		CharacterTriggerComponent? ownerTriggerComp = OwnerTriggerComp;
		Entity val = ((ownerTriggerComp != null) ? ((EntityComponent)ownerTriggerComp).Entity : null);
		BaseBuffComponent baseBuffComponent = ((val != null) ? val.GetComponent<BaseBuffComponent>() : null);
		if (val != null && baseBuffComponent != null)
		{
			int? num = baseBuffComponent.CalculateBuffStackMax(ListenBuffId);
			if (num.HasValue && num.Value > 0 && num.Value < int.MaxValue)
			{
				OnEvent(ListenBuffId, num.Value, num.Value, val);
			}
		}
	}

	private void OnEvent(long buffId, int oldValue, int newValue, Entity victim)
	{
		if (Checker == null || Checker())
		{
			EvaluateAndExecute(new Dictionary<string, TFormulaValue>
			{
				["BuffId"] = buffId,
				["Victim"] = victim,
				["OldValue"] = oldValue,
				["NewValue"] = newValue
			});
		}
	}

	public override string GetDebugTriggerType()
	{
		return string.Empty;
	}
}
