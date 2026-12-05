using System;
using System.Collections.Generic;
using CSharpScript.Game.Common.Event;
using CSharpScript.Utils;

public class HitTriggerIncludingVision : Trigger
{
	protected ETriggerTargetType TargetType;

	public HitTriggerIncludingVision(ITriggerConfig? c, int h, CharacterTriggerComponent? o, Dictionary<string, Func<TFormulaValue[], TFormulaValue>> f, TTriggerCallback? cb, TTriggerChecker? ck)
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
		if (target != null && !EventSystem.Instance.HasWithTarget(target, EEventName.CharHitIncludingVision, (Delegate)new Action<HitInformation, HitContext>(OnEvent)))
		{
			EventSystem.Instance.AddWithTarget(target, EEventName.CharHitIncludingVision, (Delegate)new Action<HitInformation, HitContext>(OnEvent));
		}
	}

	protected override void OnInactive()
	{
		CharacterTriggerComponent? ownerTriggerComp = OwnerTriggerComp;
		object target = TriggerUtils.GetTarget((ownerTriggerComp != null) ? ((EntityComponent)ownerTriggerComp).Entity : null, TargetType);
		if (target != null && EventSystem.Instance.HasWithTarget(target, EEventName.CharHitIncludingVision, (Delegate)new Action<HitInformation, HitContext>(OnEvent)))
		{
			EventSystem.Instance.RemoveWithTarget(target, EEventName.CharHitIncludingVision, (Delegate)new Action<HitInformation, HitContext>(OnEvent));
		}
	}

	private void OnEvent(HitInformation _, HitContext c)
	{
		if (Checker == null || Checker())
		{
			int[] skillTypes = TriggerUtils.GetSkillTypes(c.SkillGenres);
			EvaluateAndExecute(new Dictionary<string, TFormulaValue>
			{
				["Attacker"] = c.Attacker,
				["Victim"] = c.Target,
				["SkillID"] = c.SkillId,
				["SkillTypes"] = skillTypes,
				["BulletID"] = Convert.ToInt64(c.BulletId),
				["CounterType"] = (int)c.CounterAttackType
			});
		}
	}

	public override string GetDebugTriggerType()
	{
		return string.Empty;
	}
}
