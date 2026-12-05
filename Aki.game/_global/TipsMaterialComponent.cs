using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.RecallQuest.Model;
using CSharpScript.Game.Module.RoleUi.RoleDevelop;
using UnrealEngine;

public class TipsMaterialComponent : TipsBaseSubComponent
{
	private class ETipsMaterialNode
	{
		public const int TxtType = 0;

		public const int SpriteIcon = 1;

		public const int PanelNum = 2;

		public const int TxtNum = 3;

		public const int TxtEffect = 4;

		public const int TxtDescription = 5;

		public const int PanelPath = 6;

		public const int PanelLimitTime = 7;

		public const int TxtLimitTime = 8;

		public const int PnlRoleDevelopMat = 9;

		public const int TexRole = 10;

		public const int TxtLinkDesc = 11;

		public const int UiItemRoleDevelopMatFull = 12;

		public const int ExTxtDescription = 13;
	}

	private TipsMaterialData? Data;

	private TipsGetWayPanel? TipsGetWayPanel;

	public TipsMaterialComponent(UUIItem rootUiItem)
		: base(rootUiItem)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		CreateThenShowByResourceIdAsync("UiItem_TipsMaterial", rootUiItem);
	}

	protected override void OnRegisterComponent()
	{
		int num = 14;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUISprite));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIText));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUITexture));
		num2++;
		span[num2] = (11, typeof(UUIText));
		num2++;
		span[num2] = (12, typeof(UUIItem));
		num2++;
		span[num2] = (13, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		UUIItem item = GetItem(6);
		TipsGetWayPanel = new TipsGetWayPanel(item);
	}

	protected override void OnBeforeDestroy()
	{
		if (Data != null)
		{
			Data = null;
			ItemTipsModel.Instance.SetCurrentItemTipsData(null);
		}
	}

	public override void Refresh(ItemTipsData data)
	{
		TipsMaterialData tipsMaterialData = (TipsMaterialData)data;
		Action action = () =>
		{
			TipsMaterialData data2 = Data;
			RefreshBaseInfo(data2);
			ItemConfig itemConfigData = InventoryConfig.Instance.GetItemConfigData(data2.ConfigId);
			bool isHideHave = GetIsHideHave((int)(itemConfigData?.ItemType).Value);
			RefreshStockAndGetWay(data2, (int)(itemConfigData?.ItemType).Value, isHideHave);
			RefreshRoleDevelopPanel(data2);
		};
		Data = tipsMaterialData;
		ItemTipsModel.Instance.SetCurrentItemTipsData(tipsMaterialData);
		if (InAsyncLoading())
		{
			OperationMap["Refresh"] = action;
		}
		else
		{
			action();
		}
	}

	private void RefreshBaseInfo(TipsMaterialData data)
	{
		bool flag = !StringUtils.IsEmpty(data.MaterialType);
		if (flag)
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(0), data.MaterialType);
		}
		((UUIItem)GetText(0)).SetUIActive(flag);
		((UUIItem)GetSprite(1)).SetUIActive(data.FunctionSpritePath != null);
		if (!string.IsNullOrEmpty(data.FunctionSpritePath))
		{
			SetSpriteByPath(data.FunctionSpritePath, GetSprite(1), setSize: false);
		}
		bool flag2 = !StringUtils.IsEmpty(data.TxtEffect);
		if (flag2)
		{
			if (data.EffectAutoLocalText)
			{
				LguiUtil.Instance.SetLocalTextNew(GetText(4), data.TxtEffect, data.TxtEffectArgs);
			}
			else
			{
				UUIText? text = GetText(4);
				if (text != null)
				{
					text.SetText(data.TxtEffect, true);
				}
			}
		}
		((UUIItem)GetText(4)).SetUIActive(flag2);
		bool flag3 = !StringUtils.IsEmpty(data.TxtDescription);
		if (flag3)
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(5), data.TxtDescription);
		}
		if (!string.IsNullOrEmpty(data.ExTxtDescription))
		{
			UUIText? text2 = GetText(13);
			if (text2 != null)
			{
				text2.SetText(data.ExTxtDescription, true);
			}
			UUIText? text3 = GetText(13);
			if (text3 != null)
			{
				((UUIItem)text3).SetUIActive(true);
			}
		}
		else
		{
			UUIText? text4 = GetText(13);
			if (text4 != null)
			{
				((UUIItem)text4).SetUIActive(false);
			}
		}
		((UUIItem)GetText(5)).SetUIActive(flag3);
		RefreshLimitTimePanel(data.LimitTimeTxt);
	}

	private bool GetIsHideHave(int? itemType)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		bool result = false;
		if (itemType.HasValue)
		{
			Nullable itemTypeConfig = InventoryConfig.Instance.GetItemTypeConfig(itemType.Value);
			if (itemTypeConfig.HasValue)
			{
				TypeInfo value = itemTypeConfig.Value;
				if (!value.ShowStock)
				{
					result = true;
				}
			}
		}
		return result;
	}

	private void RefreshStockAndGetWay(TipsMaterialData data, int? itemType, bool isHideHave)
	{
		SetPanelNumVisible(!isHideHave);
		RefreshGetWayPanel(GetWayDataList(data, (InventoryDefine.EItemType?)itemType));
		if (!isHideHave)
		{
			int num = data.Num;
			GetText(3).SetText(num.ToString(), true);
			((UUIItem)GetText(3)).useChangeColor = num == 0;
		}
	}

	private void RefreshRoleDevelopPanel(TipsMaterialData data)
	{
		RoleDevelopModel instance = RoleDevelopModel.Instance;
		int num;
		int num2;
		if (instance != null && instance.DevTargetRoleId != 0)
		{
			num = (instance.IsDevelopRoleNeedItem(data.ConfigId) ? 1 : 0);
			if (num != 0)
			{
				num2 = instance.GetDevelopRoleNeedItemCount(data.ConfigId);
				goto IL_0032;
			}
		}
		else
		{
			num = 0;
		}
		num2 = 0;
		goto IL_0032;
		IL_0032:
		int num3 = num2;
		int num4 = data.Num;
		bool flag = num != 0 && num3 > 0 && num4 < num3;
		GetItem(9).SetUIActive(flag);
		if (flag)
		{
			string developRoleSmallIconPath = instance.GetDevelopRoleSmallIconPath();
			if (!StringUtils.IsEmpty(developRoleSmallIconPath))
			{
				SetTextureByPath(developRoleSmallIconPath, GetTexture(10));
			}
			LguiUtil.Instance.SetLocalTextNew(GetText(11), "RoleProject_ItemCount", new _003C_003Ez__ReadOnlySingleElementList<object>(num3 - num4));
			bool uIActive = instance.IsDevelopRoleNeedItemCanBeSupplemented(data.ConfigId);
			GetItem(12).SetUIActive(uIActive);
		}
	}

	public IGetWayItemData[] GetWayDataList(TipsMaterialData data, InventoryDefine.EItemType? itemType)
	{
		bool flag = data.Num > 0;
		if ((itemType == InventoryDefine.EItemType.ShipTowerBuff) & flag)
		{
			return new IGetWayItemData[0];
		}
		return data.GetWayData ?? new IGetWayItemData[0];
	}

	private void RefreshGetWayPanel(IGetWayItemData[] getWayData)
	{
		bool uIActive = NeedShowTip(getWayData);
		GetItem(6).SetUIActive(uIActive);
		if (getWayData != null)
		{
			TipsGetWayPanel.Refresh(getWayData);
		}
	}

	private bool NeedShowTip(IGetWayItemData[] getWayData)
	{
		if (getWayData.Length != 0)
		{
			return !RecallQuestModel.Instance.IsInRecallInstance();
		}
		return false;
	}

	private void RefreshLimitTimePanel(string limitTimeTxt)
	{
		GetItem(7).SetUIActive(limitTimeTxt != null);
		if (!string.IsNullOrEmpty(limitTimeTxt))
		{
			GetText(8).SetText(limitTimeTxt, true);
		}
	}

	public override void SetPanelNumVisible(bool isShow)
	{
		Action action = () =>
		{
			GetItem(2).SetUIActive(isShow);
		};
		if (InAsyncLoading())
		{
			OperationMap["SetPanelNumVisible"] = action;
		}
		else
		{
			action();
		}
	}
}
