using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.TDConfigMgr.Component;
using CSharpScript.Game.NewWorld.SceneItem.Common.Component;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class ProgressControlHeadState : HeadStateViewBase
{
	private enum EChildType
	{
		BarProgress,
		TxtProgress
	}

	private float BarFullWidth;

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUISprite));
		num2++;
		span[num2] = (1, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	protected override string GetResourceId()
	{
		return "UiItem_BarInteractive";
	}

	protected override void ActiveBattleHeadState(HeadStateData headStateData)
	{
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Invalid comparison between Unknown and I4
		base.ActiveBattleHeadState(headStateData);
		UUISprite? sprite = GetSprite(0);
		UUIText text = GetText(1);
		float stretchLeft = ((UUIItem)sprite).GetStretchLeft();
		float width = ((UUIItem)sprite).GetParentAsUIItem().GetWidth();
		BarFullWidth = width - 2f * stretchLeft;
		((UUIItem)sprite).SetUIActive(true);
		((UUIItem)text).SetUIActive(true);
		SceneItemProgressControlComponent.TProgressData progressControlData = headStateData.GetProgressControlData();
		EProgressBarControlType progressCtrlType = progressControlData.ProgressCtrlType;
		if ((int)progressCtrlType <= 2)
		{
			SetProgress(progressControlData.CurrentValue / progressControlData.MaxValue);
		}
	}

	protected override void BindCallback()
	{
		base.BindCallback();
		HeadStateData.BindOnProgressControlDataChange(OnProgressControlDataChange);
	}

	public void OnProgressControlDataChange(SceneItemProgressControlComponent.TProgressData progressData)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Invalid comparison between Unknown and I4
		EProgressBarControlType progressCtrlType = progressData.ProgressCtrlType;
		if ((int)progressCtrlType <= 2)
		{
			SetProgress(progressData.CurrentValue / progressData.MaxValue);
		}
	}

	private void SetProgress(float progress)
	{
		float width = MathUtils.Instance.Clamp(progress, 0f, 1f) * BarFullWidth;
		((UUIItem)GetSprite(0)).SetWidth(width);
		int num = (int)Math.Round(MathUtils.Instance.RangeClamp(progress, 0f, 1f, 0f, 100f));
		GetText(1).SetText(num + "%", true);
	}
}
