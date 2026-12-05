using System;
using System.Collections.Generic;
using CSharpScript.Game.Common.Event;
using CSharpScript.Utils;

public class VisionTrigger(ITriggerConfig? c, int h, CharacterTriggerComponent? o, Dictionary<string, Func<TFormulaValue[], TFormulaValue>> f, TTriggerCallback? cb, TTriggerChecker? ck) : Trigger(c, h, o, f, cb, ck)
{
	protected ETriggerTargetType TargetType;

	protected readonly List<int> VisionIds = new List<int>();

	protected bool AllVision;

	protected int TriggerCount;

	protected int EachVisionMaxTriggerCount = -1;

	protected readonly Dictionary<int, int> TriggerCountMap = new Dictionary<int, int>();

	public override void OnInitParams(string[] triggerParams)
	{
		TargetType = (ETriggerTargetType)Convert.ToInt32((triggerParams.Length != 0) ? triggerParams[0] : "0");
		VisionIds.Clear();
		AllVision = false;
		TriggerCount = 0;
		TriggerCountMap.Clear();
		string[] array = ((triggerParams.Length > 1) ? triggerParams[1] : string.Empty).Split('#');
		for (int i = 0; i < array.Length; i++)
		{
			if (int.TryParse(array[i], out var result))
			{
				VisionIds.Add(result);
				if (result == -1)
				{
					AllVision = true;
				}
			}
		}
		EachVisionMaxTriggerCount = Convert.ToInt32((triggerParams.Length > 2) ? triggerParams[2] : "-1");
	}

	protected override void OnActive()
	{
		CharacterTriggerComponent? ownerTriggerComp = OwnerTriggerComp;
		object target = TriggerUtils.GetTarget((ownerTriggerComp != null) ? ((EntityComponent)ownerTriggerComp).Entity : null, TargetType);
		if (target != null && !EventSystem.Instance.HasWithTarget<int>(target, EEventName.ActivateAbilityVision, OnEvent))
		{
			EventSystem.Instance.AddWithTarget<int>(target, EEventName.ActivateAbilityVision, OnEvent);
		}
	}

	protected override void OnInactive()
	{
		CharacterTriggerComponent? ownerTriggerComp = OwnerTriggerComp;
		object target = TriggerUtils.GetTarget((ownerTriggerComp != null) ? ((EntityComponent)ownerTriggerComp).Entity : null, TargetType);
		if (target != null && EventSystem.Instance.HasWithTarget<int>(target, EEventName.ActivateAbilityVision, OnEvent))
		{
			EventSystem.Instance.RemoveWithTarget<int>(target, EEventName.ActivateAbilityVision, OnEvent);
		}
	}

	private void OnEvent(int visionId)
	{
		if (Checker != null && !Checker())
		{
			return;
		}
		if (!AllVision)
		{
			bool flag = false;
			for (int i = 0; i < VisionIds.Count; i++)
			{
				if (VisionIds[i] == visionId)
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				return;
			}
		}
		int num = (TriggerCountMap.TryGetValue(visionId, out var value) ? value : 0);
		TriggerCountMap[visionId] = num + 1;
		if (EachVisionMaxTriggerCount < 0 || num < EachVisionMaxTriggerCount)
		{
			TriggerCount++;
			EvaluateAndExecute(new Dictionary<string, TFormulaValue> { ["TriggerCount"] = TriggerCount });
		}
	}

	public override string GetDebugTriggerType()
	{
		return string.Empty;
	}
}
