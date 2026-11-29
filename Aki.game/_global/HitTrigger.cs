using System;
using System.Collections.Generic;
using CSharpScript.Game.NewWorld.Character.Common.Component.Abilities.Follow;
using CSharpScript.Utils;

public class HitTrigger : Trigger
{
	protected ETriggerTargetType TargetType;

	public HitTrigger(ITriggerConfig? c, int h, CharacterTriggerComponent? o, Dictionary<string, Func<TFormulaValue[], TFormulaValue>> f, TTriggerCallback? cb, TTriggerChecker? ck)
		: base(c, h, o, f, cb, ck)
	{
	}

	public override void OnInitParams(string[] triggerParams)
	{
		TargetType = (ETriggerTargetType)Convert.ToInt32((triggerParams.Length != 0) ? triggerParams[0] : "0");
	}

	protected override void OnActive()
	{
		CharacterTriggerComponent? ownerTriggerComp = OwnerTriggerComp;
		object target = TriggerUtils.GetTarget((ownerTriggerComp != null) ? ((EntityComponent)ownerTriggerComp).Entity : null, TargetType);
		if (target != null)
		{
			if (!TriggerEventHelper.HasWithTarget(target, EEventName.CharHitLocal, new Action<HitInformation, HitContext>(OnHitLocal)))
			{
				TriggerEventHelper.AddWithTarget(target, EEventName.CharHitLocal, new Action<HitInformation, HitContext>(OnHitLocal));
			}
			if (!TriggerEventHelper.HasWithTarget(target, EEventName.CharHitRemote, new Action<HitContext>(OnHitRemote)))
			{
				TriggerEventHelper.AddWithTarget(target, EEventName.CharHitRemote, new Action<HitContext>(OnHitRemote));
			}
		}
	}

	protected override void OnInactive()
	{
		CharacterTriggerComponent? ownerTriggerComp = OwnerTriggerComp;
		object target = TriggerUtils.GetTarget((ownerTriggerComp != null) ? ((EntityComponent)ownerTriggerComp).Entity : null, TargetType);
		if (target != null)
		{
			if (TriggerEventHelper.HasWithTarget(target, EEventName.CharHitLocal, new Action<HitInformation, HitContext>(OnHitLocal)))
			{
				TriggerEventHelper.RemoveWithTarget(target, EEventName.CharHitLocal, new Action<HitInformation, HitContext>(OnHitLocal));
			}
			if (TriggerEventHelper.HasWithTarget(target, EEventName.CharHitRemote, new Action<HitContext>(OnHitRemote)))
			{
				TriggerEventHelper.RemoveWithTarget(target, EEventName.CharHitRemote, new Action<HitContext>(OnHitRemote));
			}
		}
	}

	protected void OnHitLocal(HitInformation _, HitContext hitContext)
	{
		OnEvent(hitContext);
	}

	protected void OnHitRemote(HitContext hitContext)
	{
		OnEvent(hitContext);
	}

	protected virtual void OnEvent(HitContext hitContext)
	{
		if (Checker == null || Checker())
		{
			Entity val = hitContext.Attacker;
			if (val != null && FollowUtils.IsFollowShooterByEntity(val))
			{
				val = FollowUtils.ShouldForwardToFrontChar(val);
			}
			int[] skillTypes = TriggerUtils.GetSkillTypes(hitContext.SkillGenres);
			EvaluateAndExecute(new Dictionary<string, TFormulaValue>
			{
				["Attacker"] = val,
				["Victim"] = hitContext.Target,
				["SkillID"] = hitContext.SkillId,
				["SkillTypes"] = skillTypes,
				["BulletID"] = Convert.ToInt64(hitContext.BulletId),
				["CounterType"] = (int)hitContext.CounterAttackType,
				["SkillHitCount"] = hitContext.SkillHitCount ?? 9999,
				["SkillHitCountByVictim"] = hitContext.SkillHitCountByVictim ?? 9999,
				["BulletHitCount"] = hitContext.BulletHitCount ?? 9999,
				["BulletHitCountByVictim"] = hitContext.BulletHitCountByVictim ?? 9999,
				["BattleFlags"] = hitContext.BattleFlags
			});
		}
	}

	public override string GetDebugTriggerType()
	{
		return string.Empty;
	}
}
