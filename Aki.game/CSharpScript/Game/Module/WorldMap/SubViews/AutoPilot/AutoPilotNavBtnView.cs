using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.AutoPilot;
using CSharpScript.Game.Module.WorldMap.SubViews.WorldMapSecondaryUiLayout;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.WorldMap.SubViews.AutoPilot;

public class AutoPilotNavBtnView : UiPanelBase
{
	public static class EComponents
	{
		public static readonly int Button = 0;

		public static readonly int ButtonText = 1;

		public static readonly int RedDot = 2;

		public static readonly int Icon = 3;

		public static readonly int Tips = 4;

		public static readonly int TipsText = 5;
	}

	private readonly WorldMapSecondaryUiAutoPilotContext Context;

	public Action? OnBtnClickCallback { get; set; }

	public AutoPilotNavBtnView(WorldMapSecondaryUiAutoPilotContext context)
	{
		Context = context;
	}

	protected override void OnRegisterComponent()
	{
		int num = 6;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (EComponents.Button, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (EComponents.ButtonText, typeof(UUIText));
		num2++;
		span[num2] = (EComponents.RedDot, typeof(UUIItem));
		num2++;
		span[num2] = (EComponents.Icon, typeof(UUISprite));
		num2++;
		span[num2] = (EComponents.Tips, typeof(UUIItem));
		num2++;
		span[num2] = (EComponents.TipsText, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (EComponents.Button, new Action(OnBtnClick));
		BtnBindInfo = list2;
	}

	private void OnBtnClick()
	{
		OnBtnClickCallback?.Invoke();
		RefreshUi(isAutoPilotTracked: true);
	}

	public void RefreshUi(bool isAutoPilotTracked, bool isInteractive = true)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		UUIButtonComponent? button = GetButton(EComponents.Button);
		if (button != null)
		{
			((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(!isAutoPilotTracked);
		}
		UUIButtonComponent? button2 = GetButton(EComponents.Button);
		if (button2 != null)
		{
			((UUISelectableComponent)button2).SetSelfInteractive(isInteractive);
		}
		UUIItem? item = GetItem(EComponents.Tips);
		if (item != null)
		{
			item.SetUIActive(isAutoPilotTracked);
		}
		if (!isAutoPilotTracked)
		{
			LguiUtil.Instance.TrySetLocalTextNew(GetText(EComponents.ButtonText), Context.IsNeedCustomMarkCreate() ? AutoPilotDefine.EAutoPilotTextId.TextMarkToGuide : AutoPilotDefine.EAutoPilotTextId.TextAutoPilotTrack);
		}
	}

	public bool GetIsInteractive()
	{
		if (RootItem == null)
		{
			return false;
		}
		if (!RootItem.IsUIActiveSelf())
		{
			return false;
		}
		UUIButtonComponent? button = GetButton(EComponents.Button);
		if (button == null)
		{
			return false;
		}
		return ((UUISelectableComponent)button).GetSelfInteractive();
	}
}
