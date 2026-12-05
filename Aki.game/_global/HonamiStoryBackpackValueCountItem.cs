using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.HonamiStory;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class HonamiStoryBackpackValueCountItem : UiPanelBase
{
	private enum EItem
	{
		BtnCancel,
		Texture,
		TxtCost,
		Toggle,
		TxtTips,
		TogglePluginA,
		TogglePluginB,
		PanelToggle
	}

	private bool InDungeon;

	protected override void OnRegisterComponent()
	{
		int num = 8;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (6, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 4;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnClickedCancel));
		num++;
		span2[num] = (3, new Action<EToggleState>(OnClickedToggle));
		num++;
		span2[num] = (5, new Action<EToggleState>(OnClickedTogglePluginA));
		num++;
		span2[num] = (6, new Action<EToggleState>(OnClickedTogglePluginB));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		InDungeon = HonamiStoryUtil.CheckInHonamiStoryDungeon();
		int activityId = HonamiStoryModel.Instance.ActivityId;
		HonamiStoryActivity value = HonamiStoryConfig.Instance.GetHonamiStoryActivityConfig(activityId).Value;
		int itemId = (InDungeon ? value.InnerItemId : value.OutCoinItemId);
		SetItemIcon(GetTexture(1), itemId);
		GetItem(7).SetUIActive(!InDungeon);
		((ULGUIBehaviour)GetButton(0)).RootUIComp.Get().SetUIActive(!InDungeon);
		string textStringId = (InDungeon ? "HonamiStory_SellValue_Inner" : "HonamiStory_SellValue_Outer");
		LguiUtil.Instance.SetLocalTextNew(GetText(4), textStringId);
	}

	public void SetVisible(bool isVisible)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		SetUiActive(isVisible);
		if (!InDungeon & isVisible)
		{
			GetExtendToggle(3).SetToggleState((EToggleState)0, false, false, false);
			GetExtendToggle(5).SetToggleState((EToggleState)0, false, false, false);
			GetExtendToggle(6).SetToggleState((EToggleState)0, false, false, false);
		}
	}

	public void SetValue(int value)
	{
		if (value < 0)
		{
			Log.Instance.Error((ELogModule)284, (ELogAuthor)78, "Controller value calculate Error", default(ReadOnlySpan<(string, object)>));
		}
		UUIText? text = GetText(2);
		if (text != null)
		{
			text.SetText(HonamiStoryUtil.GetPriceNumFormat(value), true);
		}
	}

	public void RefreshInGame()
	{
		string text = HonamiStoryUtil.GetPriceNumFormat(HonamiStoryModel.Instance.GetBackPackData(2).GetTotalValue()) ?? "";
		UUIText? text2 = GetText(2);
		if (text2 != null)
		{
			text2.SetText(text, true);
		}
	}

	private void OnClickedCancel()
	{
		HonamiStoryModel.Instance.GetBackpackLogic()?.SetLogicState(EHonamiStoryBackpackLogicState.Normal);
	}

	private void OnClickedToggle(EToggleState toggleState)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Invalid comparison between Unknown and I4
		bool isSelected = (int)GetExtendToggle(3).GetToggleState() == 1;
		HonamiStoryModel.Instance.GetBackpackLogic()?.DoSellToAll(isSelected, EHonamiStoryItemType.Normal);
	}

	private void OnClickedTogglePluginA(EToggleState toggleState)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Invalid comparison between Unknown and I4
		bool isSelected = (int)GetExtendToggle(5).GetToggleState() == 1;
		HonamiStoryModel.Instance.GetBackpackLogic()?.DoSellToAll(isSelected, EHonamiStoryItemType.Plugin, 1);
	}

	private void OnClickedTogglePluginB(EToggleState toggleState)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Invalid comparison between Unknown and I4
		bool isSelected = (int)GetExtendToggle(6).GetToggleState() == 1;
		HonamiStoryModel.Instance.GetBackpackLogic()?.DoSellToAll(isSelected, EHonamiStoryItemType.Plugin, 2);
	}
}
