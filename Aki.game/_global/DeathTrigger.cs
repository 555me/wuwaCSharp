using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Utils;
using UnrealEngine;

public class DeathTrigger : Trigger
{
	protected enum EListenDeathType
	{
		DamageDeath,
		AllDeath
	}

	protected ETriggerTargetType TargetType;

	protected EListenDeathType ListenDeathType;

	public DeathTrigger(ITriggerConfig? c, int h, CharacterTriggerComponent? o, Dictionary<string, Func<TFormulaValue[], TFormulaValue>> f, TTriggerCallback? cb, TTriggerChecker? ck)
		: base(c, h, o, f, cb, ck)
	{
	}

	public override void OnInitParams(string[] triggerParams)
	{
		TargetType = (ETriggerTargetType)Convert.ToInt32((triggerParams.Length != 0) ? triggerParams[0] : "0");
		ListenDeathType = (EListenDeathType)Convert.ToInt32((triggerParams.Length > 1) ? triggerParams[1] : "0");
	}

	protected override void OnActive()
	{
		CharacterTriggerComponent? ownerTriggerComp = OwnerTriggerComp;
		object target = TriggerUtils.GetTarget((ownerTriggerComp != null) ? ((EntityComponent)ownerTriggerComp).Entity : null, TargetType);
		if (target != null)
		{
			if (ListenDeathType == EListenDeathType.DamageDeath && !EventSystem.Instance.HasWithTarget(target, EEventName.CharBeKilled, (Delegate)new Action<Entity, Entity, RequirementPayload, DamageResult, FVectorDouble>(OnEvent)))
			{
				EventSystem.Instance.AddWithTarget(target, EEventName.CharBeKilled, (Delegate)new Action<Entity, Entity, RequirementPayload, DamageResult, FVectorDouble>(OnEvent));
			}
			else if (ListenDeathType == EListenDeathType.AllDeath && !EventSystem.Instance.HasWithTarget(target, EEventName.CharOnRoleDeadBefore, OnDeathBefore))
			{
				EventSystem.Instance.AddWithTarget(target, EEventName.CharOnRoleDeadBefore, OnDeathBefore);
			}
		}
	}

	protected override void OnInactive()
	{
		CharacterTriggerComponent? ownerTriggerComp = OwnerTriggerComp;
		object target = TriggerUtils.GetTarget((ownerTriggerComp != null) ? ((EntityComponent)ownerTriggerComp).Entity : null, TargetType);
		if (target != null)
		{
			if (ListenDeathType == EListenDeathType.DamageDeath && EventSystem.Instance.HasWithTarget(target, EEventName.CharBeKilled, (Delegate)new Action<Entity, Entity, RequirementPayload, DamageResult, FVectorDouble>(OnEvent)))
			{
				EventSystem.Instance.RemoveWithTarget(target, EEventName.CharBeKilled, (Delegate)new Action<Entity, Entity, RequirementPayload, DamageResult, FVectorDouble>(OnEvent));
			}
			else if (ListenDeathType == EListenDeathType.AllDeath && EventSystem.Instance.HasWithTarget(target, EEventName.CharOnRoleDeadBefore, OnDeathBefore))
			{
				EventSystem.Instance.RemoveWithTarget(target, EEventName.CharOnRoleDeadBefore, OnDeathBefore);
			}
		}
	}

	private void OnEvent(Entity attacker, Entity victim, RequirementPayload req, DamageResult result, FVectorDouble hitPos)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		if (Checker == null || Checker())
		{
			float damage = result.Damage;
			Damage damageData = result.DamageData;
			int[] skillTypes = TriggerUtils.GetSkillTypes(req.SkillGenres);
			EvaluateAndExecute(new Dictionary<string, TFormulaValue>
			{
				["Attacker"] = attacker,
				["Victim"] = victim,
				["DamageID"] = damageData.Id,
				["SkillID"] = req.SkillId.GetValueOrDefault(),
				["SkillTypes"] = skillTypes,
				["DamageType"] = damageData.Type,
				["DamageSubType"] = damageData.SubType(),
				["ElementType"] = (int)result.Element,
				["DamageValue"] = 0f - damage,
				["IsCritical"] = req.IsCritical == true
			});
		}
	}

	private void OnDeathBefore()
	{
		if (Checker == null || Checker())
		{
			EvaluateAndExecute(new Dictionary<string, TFormulaValue>());
		}
	}

	public override string GetDebugTriggerType()
	{
		return string.Empty;
	}
}
