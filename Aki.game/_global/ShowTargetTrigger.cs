using System;
using System.Collections.Generic;
using CSharpScript.Game.Common.Event;
using CSharpScript.Utils;

public class ShowTargetTrigger : Trigger
{
	protected ETriggerTargetType TargetType;

	public ShowTargetTrigger(ITriggerConfig? c, int h, CharacterTriggerComponent? o, Dictionary<string, Func<TFormulaValue[], TFormulaValue>> f, TTriggerCallback? cb, TTriggerChecker? ck)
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
		if (target != null && !EventSystem.Instance.HasWithTarget<int, string, bool>(target, EEventName.CharSetShowTarget, OnEvent))
		{
			EventSystem.Instance.AddWithTarget<int, string, bool>(target, EEventName.CharSetShowTarget, OnEvent);
		}
	}

	protected override void OnInactive()
	{
		CharacterTriggerComponent? ownerTriggerComp = OwnerTriggerComp;
		object target = TriggerUtils.GetTarget((ownerTriggerComp != null) ? ((EntityComponent)ownerTriggerComp).Entity : null, TargetType);
		if (target != null && EventSystem.Instance.HasWithTarget<int, string, bool>(target, EEventName.CharSetShowTarget, OnEvent))
		{
			EventSystem.Instance.RemoveWithTarget<int, string, bool>(target, EEventName.CharSetShowTarget, OnEvent);
		}
	}

	private void OnEvent(int targetId, string targetSocket, bool isHardLock)
	{
		if (Checker == null || Checker())
		{
			EvaluateAndExecute(new Dictionary<string, TFormulaValue>
			{
				["ShowTarget"] = EntitySystem.Instance.Get(targetId),
				["TargetSocket"] = targetSocket,
				["IsHardLock"] = isHardLock
			});
		}
	}

	public override string GetDebugTriggerType()
	{
		return string.Empty;
	}
}
