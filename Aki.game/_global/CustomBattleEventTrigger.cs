using System;
using System.Collections.Generic;
using CSharpScript.Utils;

public class CustomBattleEventTrigger : Trigger
{
	private ETriggerTargetType TargetType;

	private int EventType;

	private int EventSubType;

	private int EventAction;

	private bool HasValidConfig;

	public CustomBattleEventTrigger(ITriggerConfig? c, int h, CharacterTriggerComponent? o, Dictionary<string, Func<TFormulaValue[], TFormulaValue>> f, TTriggerCallback? cb, TTriggerChecker? ck)
		: base(c, h, o, f, cb, ck)
	{
	}

	public override void OnInitParams(string[] triggerParams)
	{
		HasValidConfig = false;
		TargetType = (ETriggerTargetType)Convert.ToInt32((triggerParams.Length != 0) ? triggerParams[0] : "0");
		EventType = Convert.ToInt32((triggerParams.Length > 1 && !string.IsNullOrWhiteSpace(triggerParams[1])) ? triggerParams[1] : "0");
		EventSubType = Convert.ToInt32((triggerParams.Length > 2 && !string.IsNullOrWhiteSpace(triggerParams[2])) ? triggerParams[2] : "0");
		EventAction = Convert.ToInt32((triggerParams.Length > 3 && !string.IsNullOrWhiteSpace(triggerParams[3])) ? triggerParams[3] : "0");
		if (TargetType < ETriggerTargetType.Self || TargetType > ETriggerTargetType.AllFormation || EventType <= 0 || EventSubType < 0 || EventAction < 0)
		{
			CombatLog instance = CombatLog.Instance;
			CharacterTriggerComponent? ownerTriggerComp = OwnerTriggerComp;
			Entity entity = ((ownerTriggerComp != null) ? ((EntityComponent)ownerTriggerComp).Entity : null);
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("triggerName", GetDebugName());
			buffer[1] = ("params", triggerParams);
			instance.Error(CombatLog.EDebugModule.PassiveSkill, entity, "CustomBattleEventTrigger 参数错误", buffer);
		}
		else
		{
			HasValidConfig = true;
		}
	}

	protected override void OnActive()
	{
		if (HasValidConfig)
		{
			CharacterTriggerComponent? ownerTriggerComp = OwnerTriggerComp;
			object target = TriggerUtils.GetTarget((ownerTriggerComp != null) ? ((EntityComponent)ownerTriggerComp).Entity : null, TargetType);
			if (target != null)
			{
				AbilityEvent.Instance.Add(target, EAbilityEventName.CustomBattleEvent, EventType, new Action<int, int, int, Entity>(OnEvent));
			}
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
				AbilityEvent.Instance.Remove(target, EAbilityEventName.CustomBattleEvent, EventType, new Action<int, int, int, Entity>(OnEvent));
			}
		}
	}

	private void OnEvent(int eventType, int eventSubType, int eventAction, Entity attacker)
	{
		if (eventType == EventType && eventSubType == EventSubType && eventAction == EventAction && (Checker == null || Checker()))
		{
			EvaluateAndExecute(new Dictionary<string, TFormulaValue> { ["Attacker"] = TFormulaValue.FromEntity(attacker) });
		}
	}

	public override string GetDebugTriggerType()
	{
		return string.Empty;
	}
}
