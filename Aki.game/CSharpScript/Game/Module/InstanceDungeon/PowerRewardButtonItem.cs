using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.InstanceDungeon;

public class PowerRewardButtonItem : UiPanelBase
{
	private enum EComponent
	{
		RewardButton,
		RewardText,
		RedDotItem,
		PowerTexture,
		PowerNumText
	}

	private IPowerRewardButtonItemData? Data;

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUITexture));
		num2++;
		span[num2] = (4, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnRewardButtonClick));
		BtnBindInfo = list2;
	}

	private void OnRewardButtonClick()
	{
		Data?.RewardCallBack();
	}

	protected override void OnStart()
	{
		SetItemIcon(GetTexture(3), 5);
	}

	public void Update(IPowerRewardButtonItemData data)
	{
		Data = data;
		Refresh();
	}

	public void Refresh()
	{
		if (Data != null)
		{
			UUIText? text = GetText(4);
			if (text != null)
			{
				text.SetText(Data.PowerNum.ToString(), true);
			}
			string[] args = Data.RewardTextArgs ?? Array.Empty<string>();
			LguiUtil.Instance.SetLocalTextNew(GetText(1), Data.RewardTextId, args);
			RefreshPowerState();
		}
	}

	public void RefreshPowerState()
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		if (Data != null)
		{
			int powerNum = Data.PowerNum;
			bool flag = PowerModel.Instance.IsPowerEnough(powerNum);
			UUIText text = GetText(4);
			bool flag2 = !flag;
			Nullable val = ((UUIItem)text).changeColor;
			((UUIItem)text).SetChangeColor(flag2, ref val);
		}
	}

	public void SetIsEnable(bool isEnable)
	{
		UUIButtonComponent? button = GetButton(0);
		if (button != null)
		{
			((UUISelectableComponent)button).SetSelfInteractive(isEnable);
		}
	}
}
