using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Activity.ActivityContent.FarmGold;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class FarmGoldInstanceTabItem : GridProxyAbstract<FarmGoldLevelData>
{
	private enum EComponents
	{
		NumText,
		TitleText,
		SubTitleValueText,
		FinishItem,
		LockItem,
		RedDotItem,
		TabItem,
		ToggleItem,
		SubTitleText,
		SubTitleValueZeroText
	}

	private Action<FarmGoldLevelData, int>? Callback;

	private FarmGoldLevelData? Data;

	protected override void OnRegisterComponent()
	{
		int num = 9;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (8, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (9, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (7, new Action<EToggleState>(OnClickItem));
		BtnBindInfo = list2;
	}

	private void OnClickItem(EToggleState toggleState)
	{
		Callback?.Invoke(Data, GridIndex);
	}

	public void SetClickCallback(Action<FarmGoldLevelData, int> callback)
	{
		Callback = callback;
	}

	public override void Refresh(FarmGoldLevelData data, bool isSelected, int gridIndex)
	{
		Data = data;
		GetText(0).SetText((gridIndex + 1).ToString(), true);
		GetText(1).SetText(data.GetNameText(), true);
		GetItem(4).SetUIActive(!data.GetIsOpen());
		GetItem(5).SetUIActive(data.GetRedDotState());
		RefreshSubTitle();
		SetToggleState(isSelected);
	}

	private void RefreshSubTitle()
	{
		FarmGoldLevelData data = Data;
		if (!data.GetIsOpen())
		{
			string unlockTimeText = data.GetUnlockTimeText();
			UUIText? text = GetText(8);
			if (text != null)
			{
				text.SetText(unlockTimeText, true);
			}
		}
		else
		{
			string subTitleText = data.GetSubTitleText();
			UUIText? text2 = GetText(8);
			if (text2 != null)
			{
				text2.SetText(subTitleText, true);
			}
		}
	}

	private void RefreshSubTitleValueText(bool isSelected)
	{
		if (Data == null || !(Data?.GetIsOpen() ?? true))
		{
			((UUIItem)GetText(2)).SetUIActive(false);
			((UUIItem)GetText(9)).SetUIActive(false);
			return;
		}
		bool flag = Data.GetPoint() == 0;
		((UUIItem)GetText(2)).SetUIActive(!flag);
		((UUIItem)GetText(9)).SetUIActive(flag);
		if (!flag)
		{
			string subTitleValueText = Data.GetSubTitleValueText(isSelected);
			UUIText? text = GetText(2);
			if (text != null)
			{
				text.SetText(subTitleValueText, true);
			}
		}
		else
		{
			GetText(9).SetText("0", true);
		}
	}

	private void SetToggleState(bool isSelected)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		EToggleState val = (EToggleState)(isSelected ? 1 : 0);
		GetExtendToggle(7).SetToggleState(val, false, false, false);
		RefreshSubTitleValueText(isSelected);
	}

	public override void OnSelected(bool fireEvent)
	{
		SetToggleState(isSelected: true);
	}

	public override void OnDeselected(bool fireEvent)
	{
		SetToggleState(isSelected: false);
	}
}
