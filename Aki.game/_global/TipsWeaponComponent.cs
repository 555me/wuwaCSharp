using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Module.Util.Layout;
using UnrealEngine;

public class TipsWeaponComponent : TipsBaseSubComponent
{
	private class ETipsWeaponNode
	{
		public const int TxtWeaponType = 0;

		public const int TxtLevel = 1;

		public const int TxtLevelLimit = 2;

		public const int PanelStar = 3;

		public const int ItemStar = 4;

		public const int LockButton = 5;

		public const int PanelAttribute = 6;

		public const int ItemAttribute = 7;

		public const int TxtWeaponStage = 8;

		public const int TxtSkillName = 9;

		public const int TxtWeaponEffect = 10;

		public const int TxtDescription = 11;

		public const int PanelPath = 12;

		public const int PanelLimitTime = 13;

		public const int TxtLimitTime = 14;

		public const int PanelEquip = 15;

		public const int TextureEquipIcon = 16;

		public const int TxtEquip = 17;
	}

	private TipsWeaponData? Data;

	private TipsLockButton? TipsLockButton;

	private TipsGetWayPanel? TipsGetWayPanel;

	private GenericLayoutNew<TipsAttributeItem>? TipsAttributePanel;

	protected GenericLayout<CSharpScript.Game.Module.RoleUi.StarItem, IStarItemData>? StarLayout;

	public TipsWeaponComponent(UUIItem rootUiItem)
		: base(rootUiItem)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		CreateThenShowByResourceIdAsync("UiItem_TipsWeapon", rootUiItem);
	}

	protected override void OnRegisterComponent()
	{
		int num = 18;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIText));
		num2++;
		span[num2] = (9, typeof(UUIText));
		num2++;
		span[num2] = (10, typeof(UUIText));
		num2++;
		span[num2] = (11, typeof(UUIText));
		num2++;
		span[num2] = (12, typeof(UUIItem));
		num2++;
		span[num2] = (13, typeof(UUIItem));
		num2++;
		span[num2] = (14, typeof(UUIText));
		num2++;
		span[num2] = (15, typeof(UUIItem));
		num2++;
		span[num2] = (16, typeof(UUITexture));
		num2++;
		span[num2] = (17, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		UUIItem item = GetItem(5);
		TipsLockButton = new TipsLockButton(item);
		TipsAttributePanel = new GenericLayoutNew<TipsAttributeItem>((UUILayoutBase)(object)GetVerticalLayout(6), CreateAttributeItem);
		UUIItem item2 = GetItem(12);
		TipsGetWayPanel = new TipsGetWayPanel(item2);
		StarLayout = new GenericLayout<CSharpScript.Game.Module.RoleUi.StarItem, IStarItemData>((UUILayoutBase)(object)GetHorizontalLayout(3), InitStarItem);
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
		TipsWeaponData tipsWeaponData = (TipsWeaponData)data;
		Action action = () =>
		{
			TipsWeaponData data2 = Data;
			GetText(0).SetText(data2.WeaponType, true);
			GetText(1).SetText(data2.WeaponLevel + "/", true);
			GetText(2).SetText(data2.WeaponLimitLevel.ToString(), true);
			UpdateStar(data2.BreachLevel, data2.BreachMaxLevel);
			if (data2.IncId > 0)
			{
				TipsLockButton.Refresh(data2.IncId, data2.CanClickLockButton);
				TipsLockButton.SetDeprecateToggleVisible(data2.CanDeprecate());
			}
			TipsLockButton.SetUiActive(data2.IncId > 0);
			TipsAttributePanel.RebuildLayoutByDataNew(data2.AttributeData);
			LguiUtil.Instance.SetLocalTextNew(GetText(8), "Text_WeaponResonanceItemLevelText_Text", new _003C_003Ez__ReadOnlySingleElementList<object>(data2.WeaponStage));
			LguiUtil.Instance.SetLocalTextNew(GetText(9), data2.WeaponSkillName);
			int num = data2.WeaponEffectParam.Length;
			string[] array = new string[num];
			for (int i = 0; i < num; i++)
			{
				array[i] = data2.WeaponEffectParam[i];
			}
			LguiUtil.Instance.SetLocalTextNew(GetText(10), data2.WeaponEffect, array);
			LguiUtil.Instance.SetLocalTextNew(GetText(11), data2.WeaponDescription);
			RefreshGetWayPanel(data2.GetWayData);
			RefreshLimitTimePanel(data2.LimitTimeTxt);
			RefreshEquipPanel(data2.IsEquip, data2.EquippedId);
		};
		Data = tipsWeaponData;
		ItemTipsModel.Instance.SetCurrentItemTipsData(tipsWeaponData);
		if (InAsyncLoading())
		{
			OperationMap["Refresh"] = action;
		}
		else
		{
			action();
		}
	}

	private ILayoutItem<TipsAttributeItem> CreateAttributeItem(object data, UUIItem uiItem, int index)
	{
		TipsAttributeItem value = new TipsAttributeItem(uiItem, (ITipsAttributeItemData)data);
		return new LayoutItem<TipsAttributeItem>
		{
			Key = index,
			Value = value
		};
	}

	private CSharpScript.Game.Module.RoleUi.StarItem InitStarItem()
	{
		return new CSharpScript.Game.Module.RoleUi.StarItem();
	}

	private void UpdateStar(int breachLevel, int maxLevel)
	{
		IStarItemData[] array = new IStarItemData[maxLevel];
		for (int i = 0; i < maxLevel; i++)
		{
			StarItemData starItemData = new StarItemData
			{
				StarOnActive = (i < breachLevel),
				StarOffActive = (i >= breachLevel),
				StarNextActive = false,
				StarLoopActive = false,
				PlayLoopSequence = false,
				PlayActivateSequence = false
			};
			array[i] = starItemData;
		}
		StarLayout.RefreshByData(array);
	}

	private void RefreshGetWayPanel(IGetWayItemData[] getWayData)
	{
		GetItem(12).SetUIActive(getWayData.Length != 0);
		if (getWayData != null)
		{
			TipsGetWayPanel.Refresh(getWayData);
		}
	}

	private void RefreshLimitTimePanel(string limitTimeTxt)
	{
		GetItem(13).SetUIActive(limitTimeTxt != null);
		if (!string.IsNullOrEmpty(limitTimeTxt))
		{
			GetText(14).ShowTextNew(limitTimeTxt);
		}
	}

	private void RefreshEquipPanel(bool isEquipped, int? equippedId = null)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		GetItem(15).SetUIActive(isEquipped);
		if (isEquipped && equippedId.HasValue)
		{
			RoleSkinData roleSkinDataByRoleId = RoleSkinModel.Instance.GetRoleSkinDataByRoleId(equippedId.Value);
			if (roleSkinDataByRoleId != null)
			{
				RoleSkin roleSkinConfig = roleSkinDataByRoleId.GetRoleSkinConfig();
				SetRoleSkinIcon(roleSkinConfig.RoleHeadIcon, GetTexture(16), roleSkinDataByRoleId.GetItemId());
				string localTextNew = ConfigMultiTextLang.GetLocalTextNew(roleSkinDataByRoleId.GetName(), (string)null);
				LguiUtil.Instance.SetLocalTextNew(GetText(17), "VisionEquipping", new _003C_003Ez__ReadOnlySingleElementList<object>(localTextNew));
			}
		}
	}

	public override void SetLockButtonShow(bool isShow)
	{
		Action action = () =>
		{
			GetItem(5).SetUIActive(isShow);
		};
		if (InAsyncLoading())
		{
			OperationMap["SetLockButtonShow"] = action;
		}
		else
		{
			action();
		}
	}
}
