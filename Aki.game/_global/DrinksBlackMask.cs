using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class DrinksBlackMask : UiPanelBase
{
	private static class EDefine
	{
		public const int Txt = 0;
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)> { (0, typeof(UUIText)) };
	}

	protected override void OnStart()
	{
		UUIText? text = GetText(0);
		if (text != null)
		{
			((UUIItem)text).SetUIActive(false);
		}
	}

	public int ShowBackMask(EDrinksPlayStep curStep)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Expected Obj, but got Unknown
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		Nullable stepConfig = DrinksConfig.Instance.GetStepConfig(curStep);
		SetUiActive(visibility: true);
		AudioSystem instance = AudioSystem.Instance;
		DrinksStepConfig value = stepConfig.Value;
		instance.PostEvent(value.PrevMaskEvent);
		TimerSystemInstance instance2 = TimerSystem.Instance;
		TTimerAction val = (float _) =>
		{
			HideMask();
		};
		value = stepConfig.Value;
		instance2.Delay(val, (float)value.PrevMaskEventDelay, (Stat)null, (string)null, true, 1f);
		value = stepConfig.Value;
		return value.PrevMaskEventDelay / 2;
	}

	protected void HideMask()
	{
		SetUiActive(visibility: false);
	}
}
