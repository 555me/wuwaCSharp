using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Common;
using CSharpScript.Game.Module.Item;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class WeaponDetailTipsComponent : UiPanelBase
{
	private enum EComponent
	{
		WeaponSprite,
		WeaponNameText,
		LevelText,
		LockToggle,
		StarHorizontalLayout,
		AttributeLayout,
		ResonanceLevelText,
		SkillNameText,
		SkillDescText,
		BgDescText,
		EquipItem,
		ReplaceItem,
		CultureItem,
		WeaponSpriteBg,
		MaxItem,
		MaxLevelText
	}

	protected WeaponDataBase? WeaponData;

	protected ButtonItem? ReplaceButtonItem;

	protected ButtonItem? CultureButtonItem;

	protected bool CanShowEquip;

	private CommonEquippedItem? EquipItem;

	protected bool CanShowLock = true;

	protected GenericLayout<CSharpScript.Game.Module.RoleUi.StarItem, IStarItemData>? StarLayout;

	protected GenericLayout<AttributeItem, CSharpScript.Game.Module.Common.AttributeData>? AttributeLayout;

	protected override void OnRegisterComponent()
	{
		int num = 16;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUISprite));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (4, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (5, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (6, typeof(UUIText));
		num2++;
		span[num2] = (7, typeof(UUIText));
		num2++;
		span[num2] = (8, typeof(UUIText));
		num2++;
		span[num2] = (9, typeof(UUIText));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		num2++;
		span[num2] = (11, typeof(UUIItem));
		num2++;
		span[num2] = (12, typeof(UUIItem));
		num2++;
		span[num2] = (13, typeof(UUISprite));
		num2++;
		span[num2] = (14, typeof(UUIItem));
		num2++;
		span[num2] = (15, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (3, new Action<EToggleState>(LockToggleClick));
		BtnBindInfo = list2;
	}

	private void LockToggleClick(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		bool bLock = (int)state != 1;
		int weaponIncId = GetWeaponIncId();
		if (weaponIncId > 0)
		{
			InventoryController.Instance.ItemLockRequest(weaponIncId, bLock);
		}
	}

	protected override void OnStart()
	{
		ReplaceButtonItem = new ButtonItem(GetItem(11));
		CultureButtonItem = new ButtonItem(GetItem(12));
		StarLayout = new GenericLayout<CSharpScript.Game.Module.RoleUi.StarItem, IStarItemData>((UUILayoutBase)(object)GetHorizontalLayout(4), InitStarItem);
		AttributeLayout = new GenericLayout<AttributeItem, CSharpScript.Game.Module.Common.AttributeData>((UUILayoutBase)(object)GetVerticalLayout(5), InitAttributeItem);
		EquipItem = new CommonEquippedItem();
		EquipItem.CreateThenShowByActor(((UActorComponent)GetItem(10)).GetOwner());
	}

	public void SetCanShowEquip(bool canShowEquip = false)
	{
		CanShowEquip = canShowEquip;
		if (!CanShowEquip)
		{
			EquipItem?.SetIconRootItemState(state: false);
		}
	}

	public void SetCanShowLock(bool canShowLock)
	{
		CanShowLock = canShowLock;
	}

	private void UpdateAttribute(WeaponConf weaponConfig)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		WeaponAttributeParam[] array = new WeaponAttributeParam[2]
		{
			new WeaponAttributeParam
			{
				PropId = weaponConfig.FirstPropId.Value,
				CurveId = weaponConfig.FirstCurve
			},
			new WeaponAttributeParam
			{
				PropId = weaponConfig.SecondPropId.Value,
				CurveId = weaponConfig.SecondCurve
			}
		};
		int level = WeaponData.GetLevel();
		int breachLevel = WeaponData.GetBreachLevel();
		List<CSharpScript.Game.Module.Common.AttributeData> list = new List<CSharpScript.Game.Module.Common.AttributeData>();
		WeaponAttributeParam[] array2 = array;
		foreach (WeaponAttributeParam weaponAttributeParam in array2)
		{
			ConfigPropValue propId = weaponAttributeParam.PropId;
			float curveValue = WeaponModel.Instance.GetCurveValue(weaponAttributeParam.CurveId, propId.Value, level, breachLevel);
			CSharpScript.Game.Module.Common.AttributeData item = new CSharpScript.Game.Module.Common.AttributeData
			{
				Id = propId.Id,
				IsRatio = propId.IsRatio,
				CurValue = curveValue,
				BgActive = true
			};
			list.Add(item);
		}
		AttributeLayout.RefreshByData(list);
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

	private CSharpScript.Game.Module.RoleUi.StarItem InitStarItem()
	{
		return new CSharpScript.Game.Module.RoleUi.StarItem();
	}

	private AttributeItem InitAttributeItem()
	{
		return new AttributeItem();
	}

	private void UpdateWeaponIcon(int weaponType)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		foreach (Mapping weaponConf in MappingConfig.Instance.GetWeaponConfList())
		{
			Mapping current = weaponConf;
			if (weaponType == current.Value)
			{
				SetSpriteByPath(current.Icon, GetSprite(0), setSize: false);
				SetSpriteByPath(current.Icon, GetSprite(13), setSize: false);
				break;
			}
		}
	}

	public void UpdateComponent(WeaponDataBase weaponData)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f0: Unknown result type (might be due to invalid IL or missing references)
		WeaponData = weaponData;
		WeaponConf value = weaponData.GetWeaponConfig().Value;
		int level = weaponData.GetLevel();
		int breachLevel = weaponData.GetBreachLevel();
		string weaponName = value.WeaponName;
		int weaponBreachMaxLevel = WeaponModel.Instance.GetWeaponBreachMaxLevel(value.BreachId);
		Nullable breachConfig = weaponData.GetBreachConfig();
		int resonanceLevel = weaponData.GetResonanceLevel();
		LguiUtil instance = LguiUtil.Instance;
		UUIText? text = GetText(2);
		object[] array = new object[2] { level, null };
		WeaponBreach value2 = breachConfig.Value;
		array[1] = value2.LevelLimit;
		instance.SetLocalTextNew(text, "Level_Text_New", new _003C_003Ez__ReadOnlyArray<object>(array));
		LguiUtil instance2 = LguiUtil.Instance;
		UUIText? text2 = GetText(15);
		value2 = breachConfig.Value;
		instance2.SetLocalTextNew(text2, "Level_Text_New_Suffix", new _003C_003Ez__ReadOnlySingleElementList<object>(value2.LevelLimit.ToString()));
		UUIItem? item = GetItem(14);
		value2 = breachConfig.Value;
		item.SetUIActive(level >= value2.LevelLimit);
		QualityInfo value3 = ItemConfig.Instance.GetQualityConfig(value.QualityId).Value;
		FColor color = FColor.FromHex(value3.DropColor);
		((UUIItem)GetText(1)).SetColor(color);
		GetText(1).ShowTextNew(weaponName);
		UpdateWeaponIcon(value.WeaponType);
		UpdateAttribute(value);
		UpdateStar(breachLevel, weaponBreachMaxLevel);
		LguiUtil.Instance.SetLocalText(GetText(6), "WeaponResonanceItemLevelText", new _003C_003Ez__ReadOnlySingleElementList<object>(resonanceLevel));
		LguiUtil.Instance.SetLocalTextNew(GetText(9), value.BgDescription);
		Nullable weaponResonanceConfig = WeaponConfig.Instance.GetWeaponResonanceConfig(value.ResonId, resonanceLevel);
		if (weaponResonanceConfig.HasValue)
		{
			((UUIItem)GetText(7)).SetUIActive(true);
			((UUIItem)GetText(8)).SetUIActive(true);
			UUIText? text3 = GetText(7);
			WeaponConfig instance3 = WeaponConfig.Instance;
			WeaponReson value4 = weaponResonanceConfig.Value;
			text3.SetText(instance3.GetWeaponResonanceDesc(value4.Name), true);
			string[] weaponConfigDescParams = WeaponModel.Instance.GetWeaponConfigDescParams(value, resonanceLevel);
			LguiUtil.Instance.SetLocalTextNew(GetText(8), value.Desc, weaponConfigDescParams);
		}
		else
		{
			((UUIItem)GetText(7)).SetUIActive(false);
			((UUIItem)GetText(8)).SetUIActive(false);
		}
		if (weaponData is WeaponInstance weaponInstance)
		{
			SetLockToggleActive(value: true);
			SetReplaceCultureActive(value: true);
			int value5 = weaponInstance.GetIncId().Value;
			ReplaceButtonItem.SetData(value5);
			CultureButtonItem.SetData(value5);
			UpdateWeaponLock(weaponInstance.IsLock());
		}
		else
		{
			SetLockToggleActive(value: false);
			SetReplaceCultureActive(value: false);
		}
	}

	public void UpdateWeaponLock(bool isLock)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		EToggleState val = (EToggleState)(!isLock);
		GetExtendToggle(3).SetToggleState(val, false, false, false);
	}

	public void UpdateWeaponBreachRedDot(bool state)
	{
		CultureButtonItem.SetRedDotVisible(state);
	}

	public void SetReplaceFunction(TWeaponDetailsTipsFunctionWithNumber replaceFunction)
	{
		ReplaceButtonItem.SetFunction(replaceFunction.Invoke);
	}

	public void SetReplaceEnableClick(bool bEnableClick)
	{
		ReplaceButtonItem.SetEnableClick(bEnableClick);
	}

	public void SetCultureFunction(TWeaponDetailsTipsFunctionWithNumber cultureFunction)
	{
		CultureButtonItem.SetFunction(cultureFunction.Invoke);
	}

	public void UpdateEquip(int roleId)
	{
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		if (CanShowEquip && WeaponData is WeaponInstance weaponInstance)
		{
			int roleId2 = weaponInstance.GetRoleId();
			if (roleId2 == 0)
			{
				EquipItem.SetCurrentEquippedState(state: false);
				EquipItem.SetIconRootItemState(state: false);
				ReplaceButtonItem.SetEnableClick(state: true);
				return;
			}
			ReplaceButtonItem.SetEnableClick(roleId2 != roleId);
			EquipItem.SetCurrentEquippedState(state: true);
			EquipItem.SetIconRootItemState(state: true);
			RoleDataBase roleDataById = RoleModel.Instance.GetRoleDataById(roleId2);
			RoleSkinData roleSkinData = RoleSkinModel.Instance.GetRoleSkinData(roleDataById.GetRoleSkinId());
			CommonEquippedItem? equipItem = EquipItem;
			RoleSkin roleSkinConfig = roleSkinData.GetRoleSkinConfig();
			equipItem.SetEquipIcon(roleSkinConfig.RoleHeadIcon);
			EquipItem.SetEquipText("WeaponTipsRoleText", new TableTextArgNew(roleSkinData.GetName()));
		}
	}

	public int GetWeaponIncId()
	{
		if (WeaponData is WeaponInstance weaponInstance)
		{
			return weaponInstance.GetIncId().GetValueOrDefault();
		}
		return 0;
	}

	private void SetLockToggleActive(bool value)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		((ULGUIBehaviour)GetExtendToggle(3)).RootUIComp.Get().SetUIActive(value && CanShowLock);
	}

	private void SetReplaceCultureActive(bool value)
	{
		ReplaceButtonItem.SetActive(value);
		CultureButtonItem.SetActive(value);
	}

	public override UUIItem[]? GetGuideUiItemAndUiItemForShowEx(string[] configParams)
	{
		if (configParams.Length < 1)
		{
			Log.Instance.Error((ELogModule)50, (ELogAuthor)16, "武器详情界面聚焦引导的额外参数配置错误", new ReadOnlySpan<(string, object)>(("configParams", (object)configParams)));
			return null;
		}
		UUIItem guideUiItem = GetGuideUiItem(configParams[1]);
		if (guideUiItem == null)
		{
			Log.Instance.Error((ELogModule)50, (ELogAuthor)16, "武器详情界面聚焦引导的额外参数配置错误", new ReadOnlySpan<(string, object)>(("configParams", (object)configParams)));
			return null;
		}
		return new UUIItem[2] { guideUiItem, guideUiItem };
	}
}
