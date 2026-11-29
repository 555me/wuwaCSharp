using System;
using System.Collections.Generic;
using AkiClient.Game.Aki.Character.BaseCharacter;
using CSharpScript.Game.Common.Event;
using CSharpScript.Utils;
using UnrealEngine;

public class DamageIdTrigger(ITriggerConfig? c, int h, CharacterTriggerComponent? o, Dictionary<string, Func<TFormulaValue[], TFormulaValue>> f, TTriggerCallback? cb, TTriggerChecker? ck) : Trigger(c, h, o, f, cb, ck)
{
	protected ETriggerTargetType TargetType;

	protected double DistSquared;

	protected readonly List<long> ListenDamageIds = new List<long>();

	public override void OnInitParams(string[] triggerParams)
	{
		TargetType = (ETriggerTargetType)Convert.ToInt32((triggerParams.Length != 0) ? triggerParams[0] : "0");
		double num = Convert.ToDouble((triggerParams.Length > 1) ? triggerParams[1] : "0");
		DistSquared = num * num;
		ListenDamageIds.Clear();
		string[] array = ((triggerParams.Length > 2) ? triggerParams[2] : string.Empty).Split('#');
		for (int i = 0; i < array.Length; i++)
		{
			if (long.TryParse(array[i], out var result))
			{
				ListenDamageIds.Add(result);
			}
		}
	}

	protected override void OnActive()
	{
		if (TargetType == ETriggerTargetType.Enemy)
		{
			EventSystem.Instance.Add<Entity, Entity, RequirementPayload, DamageResult, FVectorDouble>(EEventName.GlobalCharDamage, OnEvent);
			return;
		}
		CharacterTriggerComponent? ownerTriggerComp = OwnerTriggerComp;
		object target = TriggerUtils.GetTarget((ownerTriggerComp != null) ? ((EntityComponent)ownerTriggerComp).Entity : null, TargetType);
		if (target != null && !EventSystem.Instance.HasWithTarget(target, EEventName.CharBeDamage, (Delegate)new Action<Entity, Entity, RequirementPayload, DamageResult, FVectorDouble>(OnEvent)))
		{
			EventSystem.Instance.AddWithTarget(target, EEventName.CharBeDamage, (Delegate)new Action<Entity, Entity, RequirementPayload, DamageResult, FVectorDouble>(OnEvent));
		}
	}

	protected override void OnInactive()
	{
		if (TargetType == ETriggerTargetType.Enemy)
		{
			EventSystem.Instance.Remove<Entity, Entity, RequirementPayload, DamageResult, FVectorDouble>(EEventName.GlobalCharDamage, OnEvent);
			return;
		}
		CharacterTriggerComponent? ownerTriggerComp = OwnerTriggerComp;
		object target = TriggerUtils.GetTarget((ownerTriggerComp != null) ? ((EntityComponent)ownerTriggerComp).Entity : null, TargetType);
		if (target != null && EventSystem.Instance.HasWithTarget(target, EEventName.CharBeDamage, (Delegate)new Action<Entity, Entity, RequirementPayload, DamageResult, FVectorDouble>(OnEvent)))
		{
			EventSystem.Instance.RemoveWithTarget(target, EEventName.CharBeDamage, (Delegate)new Action<Entity, Entity, RequirementPayload, DamageResult, FVectorDouble>(OnEvent));
		}
	}

	private void OnEvent(Entity attacker, Entity victim, RequirementPayload req, DamageResult result, FVectorDouble hitPos)
	{
		long id = result.DamageData.Id;
		bool flag = false;
		for (int i = 0; i < ListenDamageIds.Count; i++)
		{
			if (ListenDamageIds[i] == id)
			{
				flag = true;
				break;
			}
		}
		if (!flag || (Checker != null && !Checker()))
		{
			return;
		}
		CharacterTriggerComponent? ownerTriggerComp = OwnerTriggerComp;
		if (ownerTriggerComp == null)
		{
			return;
		}
		Entity entity = ((EntityComponent)ownerTriggerComp).Entity;
		if (((entity != null) ? new bool?(((ObjectBase)entity).Valid) : ((bool?)null)) != true)
		{
			return;
		}
		if (TargetType == ETriggerTargetType.Enemy)
		{
			CharacterTriggerComponent? ownerTriggerComp2 = OwnerTriggerComp;
			ECamp? eCamp;
			if (ownerTriggerComp2 == null)
			{
				eCamp = null;
			}
			else
			{
				Entity entity2 = ((EntityComponent)ownerTriggerComp2).Entity;
				eCamp = ((entity2 == null) ? ((ECamp?)null) : entity2.GetComponent<CharacterActorComponent>()?.Actor.Camp);
			}
			ECamp? eCamp2 = eCamp;
			ECamp? eCamp3 = victim.GetComponent<CharacterActorComponent>()?.Actor.Camp;
			if (!eCamp2.HasValue || !eCamp3.HasValue || CampUtils.GetCampRelationship(eCamp2.Value, eCamp3.Value) != ERelation.Enemy)
			{
				return;
			}
		}
		CharacterTriggerComponent? ownerTriggerComp3 = OwnerTriggerComp;
		object obj;
		if (ownerTriggerComp3 == null)
		{
			obj = null;
		}
		else
		{
			Entity entity3 = ((EntityComponent)ownerTriggerComp3).Entity;
			obj = ((entity3 == null) ? null : entity3.GetComponent<CharacterActorComponent>()?.ActorLocationProxy);
		}
		Vector val = (Vector)obj;
		Vector val2 = victim.GetComponent<CharacterActorComponent>()?.ActorLocationProxy;
		if (val != null && val2 != null && !(Vector.DistSquared(val, val2) > DistSquared))
		{
			EvaluateAndExecute();
		}
	}

	public override string GetDebugTriggerType()
	{
		return string.Empty;
	}
}
