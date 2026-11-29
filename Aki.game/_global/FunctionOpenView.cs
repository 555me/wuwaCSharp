using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Plot;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class FunctionOpenView : UiViewBase
{
	private enum EFunctionOpenViewDefine
	{
		Icon,
		TitleText,
		DescText,
		CloseButton,
		CloseText
	}

	public FunctionOpenView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUITexture));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (3, new Action(OnClickClose));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		if (PlotModel.Instance.IsInHighLevelPlot())
		{
			RootItem.SetUIActive(false);
		}
		RefreshInfo(FunctionModel.Instance.PopNewOpenFunctionList().Value);
	}

	protected override void OnAfterShow()
	{
		UiViewSequence.PlaySequence("Show", blockClick: true);
	}

	private void ShowNextFunction(FunctionCondition functionCondition)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		UiViewSequence.PlaySequence("Show", blockClick: true);
		RefreshInfo(functionCondition);
	}

	private void RefreshInfo(FunctionCondition functionCondition)
	{
		UUITexture texture = GetTexture(0);
		SetTextureByPath(functionCondition.Icon, texture);
		GetText(1).ShowTextNew(functionCondition.Title);
		GetText(2).ShowTextNew(functionCondition.Desc);
	}

	private void OnClickClose()
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		Nullable val = FunctionModel.Instance.PopNewOpenFunctionList();
		if (val.HasValue)
		{
			ShowNextFunction(val.Value);
		}
		else
		{
			CloseMe();
		}
	}

	protected override void OnBeforeShow()
	{
		GameSettingsDeviceRender.Instance.TemporaryDisableFrameGeneration("FunctionOpenView");
	}

	protected override void OnAfterHide()
	{
		GameSettingsDeviceRender.Instance.CancelTemporaryDisableFrameGeneration("FunctionOpenView");
	}
}
