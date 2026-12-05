using System;
using System.Collections.Generic;
using CSharpScript.Game.Common.Event;
using CSharpScript.Utils;

public class BeHitTrigger : Trigger
{
	protected ETriggerTargetType TargetType;

	public const int INVALID_HIT_COUNT = 9999;

	public BeHitTrigger(ITriggerConfig? c, int h, CharacterTriggerComponent? o, Dictionary<string, Func<TFormulaValue[], TFormulaValue>> f, TTriggerCallback? cb, TTriggerChecker? ck)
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
		if (target != null)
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

	protected void OnHitLocal(HitInformation _, HitContext hitContext)
	{
		OnEvent(hitContext);
	}

	protected void OnHitRemote(HitContext hitContext)
	{
		OnEvent(hitContext);
	}

	protected void OnEvent(HitContext hitContext)
	{
		if (Checker == null || Checker())
		{
			int[] skillTypes = TriggerUtils.GetSkillTypes(hitContext.SkillGenres);
			Dictionary<string, TFormulaValue> extraParams = new Dictionary<string, TFormulaValue>
			{
				["Attacker"] = hitContext.Attacker,
				["Victim"] = hitContext.Target,
				["SkillID"] = hitContext.SkillId,
				["SkillTypes"] = skillTypes,
				["BulletID"] = Convert.ToInt64(hitContext.BulletId),
				["CounterType"] = (int)hitContext.CounterAttackType,
				["SkillHitCount"] = hitContext.SkillHitCount ?? 9999,
				["BulletHitCount"] = hitContext.BulletHitCount ?? 9999,
				["BattleFlags"] = hitContext.BattleFlags
			};
			EvaluateAndExecute(extraParams);
		}
	}

	public override string GetDebugTriggerType()
	{
		return string.Empty;
	}
}
