using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.NewWorld.Character.Common.Component.Abilities.Follow;
using CSharpScript.Utils;
using UnrealEngine;

public class DamageTrigger : Trigger
{
	protected ETriggerTargetType TargetType;

	protected ECalculationType CalculateType;

	public DamageTrigger(ITriggerConfig? c, int h, CharacterTriggerComponent? o, Dictionary<string, Func<TFormulaValue[], TFormulaValue>> f, TTriggerCallback? cb, TTriggerChecker? ck)
		: base(c, h, o, f, cb, ck)
	{
	}

	public override void OnInitParams(string[] triggerParams)
	{
		TargetType = (ETriggerTargetType)Convert.ToInt32((triggerParams.Length != 0) ? triggerParams[0] : "0");
		CalculateType = (ECalculationType)Convert.ToInt32((triggerParams.Length > 1) ? triggerParams[1] : 0.ToString());
	}

	protected override void OnActive()
	{
		CharacterTriggerComponent? ownerTriggerComp = OwnerTriggerComp;
		object target = TriggerUtils.GetTarget((ownerTriggerComp != null) ? ((EntityComponent)ownerTriggerComp).Entity : null, TargetType);
		if (target != null && !TriggerEventHelper.HasWithTarget(target, EEventName.CharDamage, new Action<Entity, Entity, RequirementPayload, DamageResult, FVectorDouble>(OnEvent)))
		{
			TriggerEventHelper.AddWithTarget(target, EEventName.CharDamage, new Action<Entity, Entity, RequirementPayload, DamageResult, FVectorDouble>(OnEvent));
		}
	}

	protected override void OnInactive()
	{
		CharacterTriggerComponent? ownerTriggerComp = OwnerTriggerComp;
		object target = TriggerUtils.GetTarget((ownerTriggerComp != null) ? ((EntityComponent)ownerTriggerComp).Entity : null, TargetType);
		if (target != null && TriggerEventHelper.HasWithTarget(target, EEventName.CharDamage, new Action<Entity, Entity, RequirementPayload, DamageResult, FVectorDouble>(OnEvent)))
		{
			TriggerEventHelper.RemoveWithTarget(target, EEventName.CharDamage, new Action<Entity, Entity, RequirementPayload, DamageResult, FVectorDouble>(OnEvent));
		}
	}

	private void OnEvent(Entity attacker, Entity victim, RequirementPayload req, DamageResult result, FVectorDouble _)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		if (Checker != null && !Checker())
		{
			return;
		}
		float damage = result.Damage;
		Damage damageData = result.DamageData;
		if (damageData.CalculateType == (int)CalculateType)
		{
			Entity val = attacker;
			if (FollowUtils.IsFollowShooterByEntity(val))
			{
				val = FollowUtils.ShouldForwardToFrontChar(val);
			}
			int[] skillTypes = TriggerUtils.GetSkillTypes(req.SkillGenres);
			EvaluateAndExecute(new Dictionary<string, TFormulaValue>
			{
				["Attacker"] = val,
				["Victim"] = victim,
				["DamageID"] = damageData.Id,
				["SkillID"] = req.SkillId.GetValueOrDefault(),
				["SkillTypes"] = skillTypes,
				["DamageType"] = damageData.Type,
				["DamageSubType"] = damageData.SubType(),
				["ElementType"] = (int)result.Element,
				["DamageValue"] = 0f - damage,
				["IsCritical"] = req.IsCritical == true,
				["SkillDamageCount"] = req.SkillDamageCount ?? 9999,
				["SkillDamageCountByVictim"] = req.SkillDamageCountByVictim ?? 9999,
				["BattleFlags"] = TriggerUtils.GetBattleFlags(req.BattleFlags),
				["CounterType"] = (int)req.CounterType.GetValueOrDefault()
			});
		}
	}

	public override string GetDebugTriggerType()
	{
		return string.Empty;
	}
}
