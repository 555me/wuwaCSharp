using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Item;
using CSharpScript.Game.Module.Manufacture.Common;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Cook.Item;

public class CookMaterialItemContent : UiPanelBase
{
	private enum ECookMaterialItemComponents
	{
		SprQuality,
		TexIcon,
		TxtNum,
		PnlNum,
		PnlItemBase,
		PnlRedPoint,
		PnlRedPoint1,
		PnlCD,
		BarCd,
		TxtCD,
		SprDark,
		SprLock
	}

	private ISingleItemInfo? CookItemData;

	public Action? ClickDelegate;

	protected override void OnRegisterComponent()
	{
		int num = 12;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUISprite));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIText));
		num2++;
		span[num2] = (10, typeof(UUISprite));
		num2++;
		span[num2] = (11, typeof(UUISprite));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (4, new Action<EToggleState>(OnClick));
		BtnBindInfo = list2;
	}

	private void OnClick(EToggleState toggleState)
	{
		ClickDelegate?.Invoke();
	}

	public void SetSelect()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		GetExtendToggle(4).SetToggleState((EToggleState)1, false, false, false);
	}

	public void SetDelect()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		GetExtendToggle(4).SetToggleState((EToggleState)0, false, false, false);
	}

	protected override void OnStart()
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		((UUIItem)GetSprite(0)).SetUIActive(true);
		((UUIItem)GetTexture(1)).SetUIActive(true);
		((UUIItem)GetText(2)).SetUIActive(true);
		UActorComponent componentByClass = ((UActorComponent)GetExtendToggle(4)).GetOwner().GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUITexture.StaticClass()));
		UActorComponent obj = ((componentByClass is UUIItem) ? componentByClass : null);
		if (obj != null)
		{
			((UUIItem)obj).SetUIActive(true);
		}
		GetItem(3).SetUIActive(true);
		GetItem(5).SetUIActive(false);
		GetItem(6).SetUIActive(false);
		GetItem(7).SetUIActive(false);
		GetItem(8).SetUIActive(false);
		((UUIItem)GetText(9)).SetUIActive(false);
		((UUIItem)GetSprite(10)).SetUIActive(false);
		((UUIItem)GetSprite(11)).SetUIActive(false);
	}

	public void Update(ISingleItemInfo data)
	{
		CookItemData = data;
		RefreshHave();
		RefreshIcon();
		RefreshQuality();
	}

	public void RefreshNeed(int num = 1)
	{
		RefreshHave(num);
	}

	protected void RefreshHave(int times = 1)
	{
		int num = CookItemData.Proto_ItemNum * times;
		int itemCountByConfigId = InventoryModel.Instance.GetItemCountByConfigId(CookItemData.Proto_ItemId);
		string text = null;
		if (CookItemData.Proto_IsUnlock)
		{
			text = ((itemCountByConfigId >= CookItemData.Proto_ItemNum) ? StringUtils.Format("<color=#f7eba6>{0}</color>/{1}", new string[2]
			{
				itemCountByConfigId.ToString(),
				num.ToString()
			}) : StringUtils.Format("<color=#f55e66>{0}</color>/{1}", new string[2]
			{
				itemCountByConfigId.ToString(),
				num.ToString()
			}));
		}
		else
		{
			text = StringUtils.Format("--/{0}", new string[1] { num.ToString() });
		}
		GetText(2).SetText(text, true);
	}

	private void RefreshIcon()
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		if (CookItemData.Proto_IsUnlock)
		{
			((UUIItem)GetTexture(1)).SetUIActive(true);
			Nullable config = ItemConfig.Instance.GetConfig(CookItemData.Proto_ItemId);
			ItemInfo value = config.Value;
			SetTextureByPath(value.Icon, GetTexture(1));
		}
		else
		{
			((UUIItem)GetTexture(1)).SetUIActive(false);
		}
	}

	private void RefreshQuality()
	{
		if (CookItemData.Proto_IsUnlock)
		{
			((UUIItem)GetSprite(0)).SetUIActive(true);
			SetItemQualityIcon(GetSprite(0), CookItemData.Proto_ItemId, null, (EQualityIconType)0);
		}
		else
		{
			((UUIItem)GetSprite(0)).SetUIActive(false);
		}
	}

	protected override void OnBeforeDestroy()
	{
	}
}
