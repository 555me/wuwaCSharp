using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Item;
using CSharpScript.Game.Module.Manufacture.Common;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Cook.View;

public class MaterialItem : UiPanelBase
{
	public enum EMaterialDefine
	{
		MaterialExtendToggle,
		HaveText,
		NeedText,
		MaterialIconTexture,
		MaterialQualitySprite
	}

	protected ISingleItemInfo? ItemData;

	protected Nullable ItemInfo;

	protected int Index;

	private Action<ISingleItemInfo, int>? OnClickedCallback;

	public MaterialItem(UUIItem uiItem)
	{
		CreateThenShowByActor(((UActorComponent)uiItem).GetOwner());
	}

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUITexture));
		num2++;
		span[num2] = (4, typeof(UUISprite));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action<EToggleState>(OnClick));
		BtnBindInfo = list2;
	}

	public void Update(ISingleItemInfo info, int index)
	{
		ItemData = info;
		Index = index;
		if (ItemData.Proto_ItemId != 0)
		{
			ItemInfo = ItemConfig.Instance.GetConfig(ItemData.Proto_ItemId);
		}
		else
		{
			ItemInfo = null;
		}
		RefreshNeed();
		RefreshHave();
		RefreshIcon();
		RefreshQuality();
	}

	public void RefreshNeed(int num = 1)
	{
		int num2 = ItemData.Proto_ItemNum;
		if (num != 1)
		{
			num2 = num * num2;
		}
		GetText(2).SetText(num2.ToString(), true);
	}

	protected void RefreshHave()
	{
		int commonItemCount = InventoryModel.Instance.GetCommonItemCount(ItemData.Proto_ItemId);
		string text;
		if (ItemData.Proto_IsUnlock)
		{
			text = ((commonItemCount >= ItemData.Proto_ItemNum) ? $"<color=#{"aa9b6a"}>{commonItemCount}</color>" : $"<color=#{"ece5d8"}>{commonItemCount}</color>");
		}
		else
		{
			text = "<color=#aa9b6a>--</color>";
		}
		GetText(1).SetText(text, true);
	}

	private void RefreshIcon()
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		if (ItemData.Proto_IsUnlock)
		{
			((UUIItem)GetTexture(3)).SetUIActive(true);
			ItemInfo value = ItemInfo.Value;
			SetTextureByPath(value.Icon, GetTexture(3));
		}
		else
		{
			((UUIItem)GetTexture(3)).SetUIActive(false);
		}
	}

	private void RefreshQuality()
	{
		if (ItemData.Proto_IsUnlock)
		{
			((UUIItem)GetSprite(4)).SetUIActive(true);
			SetItemQualityIcon(GetSprite(4), ItemData.Proto_ItemId, null, (EQualityIconType)0);
		}
		else
		{
			((UUIItem)GetSprite(4)).SetUIActive(false);
		}
	}

	public void BindOnClickedCallback(Action<ISingleItemInfo, int> onItemButtonClicked)
	{
		OnClickedCallback = onItemButtonClicked;
	}

	private void OnClick(EToggleState state)
	{
		if (OnClickedCallback != null)
		{
			OnClickedCallback(ItemData, Index);
		}
	}
}
