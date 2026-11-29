using System;
using System.Collections.Generic;
using CSharpScript.Game.Common.Event;
using CSharpScript.Utils;

public class LimitDodgeTrigger(ITriggerConfig? c, int h, CharacterTriggerComponent? o, Dictionary<string, Func<TFormulaValue[], TFormulaValue>> f, TTriggerCallback? cb, TTriggerChecker? ck) : Trigger(c, h, o, f, cb, ck)
{
	protected ETriggerTargetType TargetType;

	private int Source = 1;

	private const int INVALID_HIT_COUNT = 9999;

	public override void OnInitParams(string[] triggerParams)
	{
		TargetType = (ETriggerTargetType)Convert.ToInt32((triggerParams.Length != 0) ? triggerParams[0] : "0");
		Source = Convert.ToInt32((triggerParams.Length > 1) ? triggerParams[1] : "1");
	}

	protected override void OnActive()
	{
		CharacterTriggerComponent? ownerTriggerComp = OwnerTriggerComp;
		object target = TriggerUtils.GetTarget((ownerTriggerComp != null) ? ((EntityComponent)ownerTriggerComp).Entity : null, TargetType);
		if (target == null)
		{
			return;
		}
		if ((Source & 1) != 0 && !EventSystem.Instance.HasWithTarget(target, EEventName.CharLimitDodge, (Delegate)new Action<Entity, Entity, int, long>(OnEvent)))
		{
			EventSystem.Instance.AddWithTarget(target, EEventName.CharLimitDodge, (Delegate)new Action<Entity, Entity, int, long>(OnEvent));
		}
		if ((Source & 2) != 0)
		{
			if (!EventSystem.Instance.HasWithTarget(target, EEventName.CharBeHitLocal, (Delegate)new Action<HitInformation, HitContext>(OnHitLocal)))
			{
				EventSystem.Instance.AddWithTarget(target, EEventName.CharBeHitLocal, (Delegate)new Action<HitInformation, HitContext>(OnHitLocal));
			}
			if (!EventSystem.Instance.HasWithTarget(target, EEventName.CharBeHitRemote, (Delegate)new Action<HitContext>(OnHitRemote)))
			{
				EventSystem.Instance.AddWithTarget(target, EEventName.CharBeHitRemote, (Delegate)new Action<HitContext>(OnHitRemote));
			}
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
		if ((Source & 1) != 0 && EventSystem.Instance.HasWithTarget(target, EEventName.CharLimitDodge, (Delegate)new Action<Entity, Entity, int, long>(OnEvent)))
		{
			EventSystem.Instance.RemoveWithTarget(target, EEventName.CharLimitDodge, (Delegate)new Action<Entity, Entity, int, long>(OnEvent));
		}
		if ((Source & 2) != 0)
		{
			if (EventSystem.Instance.HasWithTarget(target, EEventName.CharBeHitLocal, (Delegate)new Action<HitInformation, HitContext>(OnHitLocal)))
			{
				EventSystem.Instance.RemoveWithTarget(target, EEventName.CharBeHitLocal, (Delegate)new Action<HitInformation, HitContext>(OnHitLocal));
			}
			if (EventSystem.Instance.HasWithTarget(target, EEventName.CharBeHitRemote, (Delegate)new Action<HitContext>(OnHitRemote)))
			{
				EventSystem.Instance.RemoveWithTarget(target, EEventName.CharBeHitRemote, (Delegate)new Action<HitContext>(OnHitRemote));
			}
		}
	}

	protected void OnEvent(Entity attacker, Entity victim, int skillId, long bulletId)
	{
		OnEventInternal(attacker, victim, skillId, bulletId);
	}

	protected void OnHitLocal(HitInformation _, HitContext hitContext)
	{
		OnEventInternal(hitContext.Attacker, hitContext.Target, hitContext.SkillId, Convert.ToInt64(hitContext.BulletId));
	}

	protected void OnHitRemote(HitContext hitContext)
	{
		OnEventInternal(hitContext.Attacker, hitContext.Target, hitContext.SkillId, Convert.ToInt64(hitContext.BulletId));
	}

	private void OnEventInternal(Entity attacker, Entity victim, int skillId, long bulletId)
	{
		if (Checker == null || Checker())
		{
			Entity val = EntitySystem.Instance.Get(((ObjectBase)attacker).Id);
			int[] skillTypes = TriggerUtils.GetSkillTypes(((val != null) ? val.GetComponent<BaseSkillComponent>() : null)?.GetSkillGenres(skillId));
			EvaluateAndExecute(new Dictionary<string, TFormulaValue>
			{
				["Attacker"] = attacker,
				["Victim"] = victim,
				["SkillID"] = skillId,
				["SkillTypes"] = skillTypes,
				["BulletID"] = bulletId
			});
		}
	}

	public override string GetDebugTriggerType()
	{
		return string.Empty;
	}
}
