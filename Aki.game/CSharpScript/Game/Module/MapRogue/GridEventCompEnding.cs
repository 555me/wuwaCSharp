using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.MapRogue;

public class GridEventCompEnding : UiPanelBase, IEventStepItem
{
	public int StepId { get; }

	public EStepType StepType { get; }

	public Action<int, EStepType>? CanInteractCallback { get; set; }

	public Action<int, int>? ExecuteStep { get; set; }

	public GridEventCompEnding(int stepId, EStepType stepType = EStepType.Ending)
	{
		StepId = stepId;
		StepType = stepType;
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIText)),
			(2, typeof(UUIItem))
		};
	}

	public void Refresh()
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		Nullable rogueEventStepById = MapRogueConfig.Instance.GetRogueEventStepById(StepId);
		if (rogueEventStepById.HasValue)
		{
			LguiUtil instance = LguiUtil.Instance;
			UUIText? text = GetText(1);
			RogueResEventStep value = rogueEventStepById.Value;
			instance.SetLocalTextNew(text, value.TitleKey);
			LguiUtil instance2 = LguiUtil.Instance;
			UUIText? text2 = GetText(0);
			value = rogueEventStepById.Value;
			instance2.SetLocalTextNew(text2, value.TextKey);
			CanInteractCallback?.Invoke(StepId, StepType);
		}
	}

	public void MaskClick()
	{
	}
}
