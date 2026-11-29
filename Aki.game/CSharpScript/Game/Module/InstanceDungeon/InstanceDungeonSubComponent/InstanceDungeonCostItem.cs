using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.InstanceDungeon.InstanceDungeonSubComponent;

public class InstanceDungeonCostItem : UiPanelBase
{
	private enum EChildType
	{
		TextureConsume,
		TextConsume,
		ButtonPowerHelp,
		PowerCostDiscountsItem
	}

	private InstanceDungeonCostItemData? ItemDataHandle;

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUITexture));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (2, new Action(OnClickBtnPowerHelp));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		UUIItem? item = GetItem(3);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		UUIButtonComponent? button = GetButton(2);
		if (button != null)
		{
			((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(false);
		}
		if (ItemDataHandle != null)
		{
			RefreshItem(ItemDataHandle.Item);
		}
		EventSystem.Instance.Add(EEventName.OnPowerChanged, (Action)OnPowerChanged);
	}

	protected override void OnBeforeDestroy()
	{
		EventSystem.Instance.Remove(EEventName.OnPowerChanged, (Action)OnPowerChanged);
	}

	private void OnPowerChanged()
	{
		if (ItemDataHandle != null && ItemDataHandle.Item.ItemData.ItemId == 5)
		{
			RefreshItem(ItemDataHandle.Item);
		}
	}

	public void RefreshItem(TItem item)
	{
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		ItemDataHandle = new InstanceDungeonCostItemData
		{
			Item = item
		};
		if (!InAsyncLoading())
		{
			bool flag = item.ItemData.ItemId == 5 && !PowerModel.Instance.IsPowerEnough(item.Count);
			UUIText text = GetText(1);
			if (text != null)
			{
				text.SetText("x" + item.Count, true);
			}
			if (text != null)
			{
				bool flag2 = flag;
				Nullable val = ((UUIItem)text).changeColor;
				((UUIItem)text).SetChangeColor(flag2, ref val);
			}
			SetItemIcon(GetTexture(0), item.ItemData.ItemId);
		}
	}

	private void OnClickBtnPowerHelp()
	{
		HelpController.Instance.OpenHelpById(26);
	}
}
