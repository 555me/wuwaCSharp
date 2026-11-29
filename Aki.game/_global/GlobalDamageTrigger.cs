using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Utils;
using UnrealEngine;

public class GlobalDamageTrigger : Trigger
{
	protected ECalculationType CalculateType;

	protected double DistSquared;

	public GlobalDamageTrigger(ITriggerConfig? c, int h, CharacterTriggerComponent? o, Dictionary<string, Func<TFormulaValue[], TFormulaValue>> f, TTriggerCallback? cb, TTriggerChecker? ck)
		: base(c, h, o, f, cb, ck)
	{
	}

	public override void OnInitParams(string[] triggerParams)
	{
		CalculateType = (ECalculationType)Convert.ToInt32((triggerParams.Length != 0) ? triggerParams[0] : 0.ToString());
		double num = Convert.ToDouble((triggerParams.Length > 1) ? triggerParams[1] : "0");
		DistSquared = num * num;
	}

	protected override void OnActive()
	{
		EventSystem.Instance.Add<Entity, Entity, RequirementPayload, DamageResult, FVectorDouble>(EEventName.GlobalCharDamage, OnEvent);
	}

	protected override void OnInactive()
	{
		EventSystem.Instance.Remove<Entity, Entity, RequirementPayload, DamageResult, FVectorDouble>(EEventName.GlobalCharDamage, OnEvent);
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
		if (damageData.CalculateType != (int)CalculateType)
		{
			return;
		}
		CharacterTriggerComponent? ownerTriggerComp = OwnerTriggerComp;
		if (ownerTriggerComp == null)
		{
			return;
		}
		Entity entity = ((EntityComponent)ownerTriggerComp).Entity;
		if (((entity != null) ? new bool?(((ObjectBase)entity).Valid) : ((bool?)null)) == true)
		{
			CharacterTriggerComponent? ownerTriggerComp2 = OwnerTriggerComp;
			object obj;
			if (ownerTriggerComp2 == null)
			{
				obj = null;
			}
			else
			{
				Entity entity2 = ((EntityComponent)ownerTriggerComp2).Entity;
				obj = ((entity2 == null) ? null : entity2.GetComponent<CharacterActorComponent>()?.ActorLocationProxy);
			}
			Vector val = (Vector)obj;
			Vector val2 = victim.GetComponent<CharacterActorComponent>()?.ActorLocationProxy;
			if (val != null && val2 != null && !(Vector.DistSquared(val, val2) > DistSquared))
			{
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
					["IsCritical"] = req.IsCritical == true,
					["SkillDamageCount"] = req.SkillDamageCount ?? 9999,
					["BulletDamageCount"] = req.BulletDamageCount ?? 9999,
					["BattleFlags"] = TriggerUtils.GetBattleFlags(req.BattleFlags),
					["CounterType"] = (int)req.CounterType.GetValueOrDefault()
				});
			}
		}
	}

	public override string GetDebugTriggerType()
	{
		return string.Empty;
	}
}
