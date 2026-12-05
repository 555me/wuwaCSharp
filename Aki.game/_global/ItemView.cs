using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class ItemView : GridProxyAbstract<ItemViewData>
{
	private enum EChildComponentType
	{
		ItemTexture,
		StarUiItem,
		QualitySprite,
		LevelText,
		CountText,
		ItemToggle,
		LockSprite,
		NewFlagSprite,
		Star1,
		Star2,
		Star3,
		Star4,
		Star5,
		Star6,
		RoleHeadItem,
		RoleHeadTexture,
		CdItem,
		CdSprite,
		CdText
	}

	private ItemViewData? ItemViewData;

	private LevelSequencePlayer? LevelSequencePlayer;

	private Action<ItemViewData>? OnItemButtonClickedCallback;

	protected override void OnRegisterComponent()
	{
		int num = 19;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUITexture));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUISprite));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (6, typeof(UUISprite));
		num2++;
		span[num2] = (7, typeof(UUISprite));
		num2++;
		span[num2] = (8, typeof(UUISprite));
		num2++;
		span[num2] = (9, typeof(UUISprite));
		num2++;
		span[num2] = (10, typeof(UUISprite));
		num2++;
		span[num2] = (11, typeof(UUISprite));
		num2++;
		span[num2] = (12, typeof(UUISprite));
		num2++;
		span[num2] = (13, typeof(UUISprite));
		num2++;
		span[num2] = (14, typeof(UUIItem));
		num2++;
		span[num2] = (15, typeof(UUITexture));
		num2++;
		span[num2] = (16, typeof(UUIItem));
		num2++;
		span[num2] = (17, typeof(UUISprite));
		num2++;
		span[num2] = (18, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (5, new Action<EToggleState>(OnToggleStateChanged));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		LevelSequencePlayer = new LevelSequencePlayer(RootItem);
	}

	protected override void OnBeforeDestroy()
	{
		OnItemButtonClickedCallback = null;
		LevelSequencePlayer.Clear();
		LevelSequencePlayer = null;
	}

	private void OnToggleStateChanged(EToggleState state)
	{
		if (OnItemButtonClickedCallback != null)
		{
			OnItemButtonClickedCallback(ItemViewData);
		}
	}

	public void BindOnItemButtonClickedCallback(Action<ItemViewData> onItemButtonClicked)
	{
		OnItemButtonClickedCallback = onItemButtonClicked;
	}

	public override void Refresh(ItemViewData data, bool isSelected, int gridIndex)
	{
		RefreshItemViewByItemData(data);
		SetSelected(isSelected);
	}

	public override void OnSelected(bool fireEvent)
	{
		SetSelected(bSelected: true);
	}

	public override void OnDeselected(bool fireEvent)
	{
		SetSelected(bSelected: false);
	}

	public void RefreshItemViewByItemData(ItemViewData itemViewData)
	{
		ItemViewData = itemViewData;
		InventoryDefine.IItemViewDataInfo itemViewInfo = itemViewData.GetItemViewInfo();
		int qualityId = itemViewInfo.QualityId;
		bool isLock = itemViewInfo.IsLock;
		bool isNewItem = itemViewInfo.IsNewItem;
		InventoryDefine.EItemDataType itemDataType = itemViewInfo.ItemDataType;
		SetItemTexture();
		SetQualityIcon(qualityId);
		SetLock(isLock);
		SetIsNewItem(isNewItem);
		RefreshCdTimeDisplay();
		switch (itemDataType)
		{
		case InventoryDefine.EItemDataType.CommonItem:
		{
			int count2 = ItemViewData.GetCount();
			SetItemCount(count2);
			break;
		}
		case InventoryDefine.EItemDataType.WeaponItem:
		{
			int uniqueId2 = (ItemViewData.GetItemDataBase() as WeaponItemData).GetUniqueId();
			int level = WeaponModel.Instance.GetWeaponDataByIncId(uniqueId2).GetLevel();
			SetItemLevel(level);
			break;
		}
		case InventoryDefine.EItemDataType.PhantomItem:
		{
			int uniqueId = (ItemViewData.GetItemDataBase() as PhantomItemData).GetUniqueId();
			int phantomLevel = PhantomBattleModel.Instance.GetPhantomBattleData(uniqueId).GetPhantomLevel();
			SetItemLevel(phantomLevel);
			break;
		}
		default:
		{
			int count = ItemViewData.GetCount();
			SetItemCount(count);
			break;
		}
		}
	}

	private void SetItemTexture()
	{
		UUITexture texture = GetTexture(0);
		SetItemIcon(texture, ItemViewData.GetConfigId());
	}

	private void SetQualityIcon(int qualityId)
	{
		UUISprite sprite = GetSprite(2);
		if (sprite != null)
		{
			SetItemQualityIcon(sprite, ItemViewData.GetConfigId(), null, (EQualityIconType)0);
		}
	}

	public void SetSelected(bool bSelected)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		UUIExtendToggle extendToggle = GetExtendToggle(5);
		if (bSelected)
		{
			extendToggle.SetToggleState((EToggleState)1, false, false, false);
		}
		else
		{
			extendToggle.SetToggleState((EToggleState)0, false, false, false);
		}
	}

	private void SetLock(bool bLock)
	{
		UUISprite sprite = GetSprite(6);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(bLock);
		}
	}

	public void SetIsNewItem(bool bNewItem)
	{
		((UUIItem)GetSprite(7)).SetUIActive(bNewItem);
	}

	private void SetItemCount(int count)
	{
		UUIText text = GetText(4);
		if (text != null)
		{
			text.SetText(count.ToString(), true);
			((UUIItem)text).SetUIActive(true);
			UUIText text2 = GetText(3);
			if (text2 != null)
			{
				((UUIItem)text2).SetUIActive(false);
			}
		}
	}

	private void SetItemLevel(int weaponLevel)
	{
		UUIText text = GetText(3);
		if (text != null)
		{
			LguiUtil.Instance.SetLocalText(text, "LevelShow", new _003C_003Ez__ReadOnlySingleElementList<object>(weaponLevel));
			((UUIItem)text).SetUIActive(true);
			UUIText text2 = GetText(4);
			if (text2 != null)
			{
				((UUIItem)text2).SetUIActive(false);
			}
		}
	}

	public void SetRoleHeadVisible(bool bVisible)
	{
		GetItem(14).SetUIActive(bVisible);
	}

	private void SetCdItemVisible(bool bVisible)
	{
		UUIItem item = GetItem(16);
		if (item.bIsUIActive != bVisible)
		{
			item.SetUIActive(bVisible);
			if (bVisible)
			{
				LevelSequencePlayer.PlayLevelSequenceByName("EnterCd");
			}
		}
	}

	public void RefreshCdTimeDisplay()
	{
		int configId = ItemViewData.GetConfigId();
		BuffItemModel instance = BuffItemModel.Instance;
		double buffItemRemainCdTime = instance.GetBuffItemRemainCdTime(configId);
		if (buffItemRemainCdTime <= 0.0)
		{
			SetCdItemVisible(bVisible: false);
			return;
		}
		double buffItemTotalCdTime = instance.GetBuffItemTotalCdTime(configId);
		SetCdTimePercent(buffItemRemainCdTime, buffItemTotalCdTime);
		SetCdItemVisible(bVisible: true);
	}

	private void SetCdTimePercent(double remainingCdTime, double totalCdTime)
	{
		double num = Math.Ceiling(remainingCdTime);
		UUISprite sprite = GetSprite(17);
		UUIText? text = GetText(18);
		double num2 = num / totalCdTime;
		sprite.SetFillAmount((float)num2);
		text.SetText(num.ToString(), true);
	}
}
