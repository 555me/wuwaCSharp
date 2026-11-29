using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class InventoryGiftItem : GridProxyAbstract<GiftItemData>
{
	private enum EInventoryGiftItemType
	{
		ItemGridItem,
		ItemNameText,
		ItemCountText,
		ReduceButton,
		Toggle,
		WeaponTypeIcon
	}

	private UUIText? ItemNameText;

	private UUIText? ItemCountText;

	private UUIButtonComponent? ReduceButton;

	private int? ItemConfigId;

	private UUIExtendToggle? Toggle;

	private GiftItemData? ItemData;

	private InventoryGiftCellItem? ItemGrid;

	private Action<UUIExtendToggle, UUIButtonComponent, bool, GiftItemData>? OnToggleStateChangeFunction;

	private Action<GiftItemData>? OnReduceFunction;

	private Func<GiftItemData, bool>? IsSelectOn;

	private UUISprite? WeaponTypeIcon;

	public void Initialize(UUIItem? uiItem = null)
	{
		if (uiItem != null)
		{
			CreateThenShowByActor(((UActorComponent)uiItem).GetOwner());
		}
	}

	protected override void OnRegisterComponent()
	{
		int num = 6;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (4, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (5, typeof(UUISprite));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (3, new Action(OnClickReduce));
		BtnBindInfo = list2;
	}

	private void OnClickReduce()
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		Toggle.SetToggleState((EToggleState)0, false, false, false);
		((ULGUIBehaviour)ReduceButton).RootUIComp.Get().SetUIActive(false);
		if (OnReduceFunction != null)
		{
			OnReduceFunction(ItemData);
		}
	}

	private void OnToggleStateChange(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		bool flag = (int)state == 1;
		if (ReduceButton != null)
		{
			((ULGUIBehaviour)ReduceButton).RootUIComp.Get().SetUIActive(flag);
		}
		if (OnToggleStateChangeFunction != null)
		{
			OnToggleStateChangeFunction(Toggle, ReduceButton, flag, ItemData);
		}
	}

	protected override void OnStart()
	{
		InitView();
	}

	protected override void OnBeforeDestroy()
	{
		ItemNameText = null;
		ItemCountText = null;
		ReduceButton = null;
		ItemConfigId = null;
		Toggle = null;
		ItemData = null;
		ItemGrid = null;
		WeaponTypeIcon = null;
	}

	private void InitView()
	{
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		ItemNameText = GetText(1);
		ItemCountText = GetText(2);
		Toggle = GetExtendToggle(4);
		Toggle.OnStateChange.Add((Action<EToggleState>)OnToggleStateChange);
		ReduceButton = GetButton(3);
		((ULGUIBehaviour)ReduceButton).RootUIComp.Get().SetUIActive(false);
		ItemGrid = new InventoryGiftCellItem();
		ItemGrid.Initialize(((UActorComponent)GetItem(0)).GetOwner());
		WeaponTypeIcon = GetSprite(5);
		((UUIItem)WeaponTypeIcon).SetUIActive(false);
	}

	public override void Refresh(GiftItemData data, bool isSelect, int gridIndex)
	{
		ItemData = data;
		RefreshItem(data);
		if (IsSelectOn != null)
		{
			SetSelected(IsSelectOn(data));
		}
	}

	public override void OnSelected(bool fireEvent)
	{
		if (IsSelectOn != null && ItemData != null)
		{
			SetSelected(IsSelectOn(ItemData));
		}
	}

	public void RefreshItem(GiftItemData data)
	{
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		ItemConfigId = data.ItemId;
		ItemConfig? itemConfigData = InventoryConfig.Instance.GetItemConfigData(ItemConfigId.Value);
		string text = ConfigMultiTextLang.GetLocalTextNew(itemConfigData.Name, (string)null) ?? "";
		ItemNameText.SetText(text, true);
		LguiUtil.Instance.SetLocalText(ItemCountText, "Quantity", new _003C_003Ez__ReadOnlySingleElementList<object>(data.ItemCount));
		ItemGrid.RefreshByConfigId(data);
		((UUIItem)WeaponTypeIcon).SetUIActive(false);
		if (itemConfigData.ItemType != InventoryDefine.EItemType.Weapon)
		{
			return;
		}
		IReadOnlyList<Mapping> weaponConfList = MappingConfig.Instance.GetWeaponConfList();
		Nullable weaponConfigByItemId = WeaponConfig.Instance.GetWeaponConfigByItemId(ItemConfigId.Value);
		foreach (Mapping item in weaponConfList)
		{
			Mapping current = item;
			WeaponConf value = weaponConfigByItemId.Value;
			if (value.WeaponType == current.Value)
			{
				((UUIItem)WeaponTypeIcon).SetUIActive(true);
				SetSpriteByPath(current.Icon, WeaponTypeIcon, setSize: false);
				break;
			}
		}
	}

	private void SetSelected(bool bSelectOn, bool bFireEvent = false)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		Toggle.SetToggleState((EToggleState)(bSelectOn ? 1 : 0), bFireEvent, false, false);
		((ULGUIBehaviour)ReduceButton).RootUIComp.Get().SetUIActive(bSelectOn);
	}

	public void RefreshSelectState()
	{
		if (IsSelectOn != null && ItemData != null)
		{
			SetSelected(IsSelectOn(ItemData));
		}
	}

	public void SetOnToggleStateChangeFunction(Action<UUIExtendToggle, UUIButtonComponent, bool, GiftItemData> onToggleStateChangeFunction)
	{
		OnToggleStateChangeFunction = onToggleStateChangeFunction;
	}

	public void SetOnReduceFunction(Action<GiftItemData> onReduceFunction)
	{
		OnReduceFunction = onReduceFunction;
	}

	public void SetIsSelectOn(Func<GiftItemData, bool> isSelectOnFunction)
	{
		IsSelectOn = isSelectOnFunction;
	}
}
