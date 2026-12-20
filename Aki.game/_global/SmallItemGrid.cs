using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Common.SmallItemGrid;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.Kurotato;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Module.RoleUi.RoleDevelop;
using CSharpScript.Game.Module.Skin;
using Cysharp.Threading.Tasks;
using UnrealEngine;

public class SmallItemGrid : ItemGridBase
{
	private class EChildType
	{
		public const int QualitySprite = 0;

		public const int ItemTexture = 1;

		public const int BottomTextItem = 2;

		public const int BottomText = 3;

		public const int BottomTextBgSprite = 4;

		public const int BottomAdditionItem = 5;

		public const int TopAdditionItem = 6;

		public const int ExtendToggle = 7;

		public const int SkinQualitySprite = 8;

		public const int UnderTextAdditionItem = 9;

		public const int AniLoop = 10;

		public const int ItemSprite = 11;
	}

	private int QualityItemConfigId;

	private Action<SmallItemGridButtonCallback>? OnClickedEmptySlotButtonCallback;

	private const int TRIAL_ROLE_ID = 10000;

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
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUISprite));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (8, typeof(UUISprite));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		num2++;
		span[num2] = (11, typeof(UUISprite));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		UUISprite? sprite = GetSprite(8);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(false);
		}
	}

	protected override UUIItem OnSetUnderTextAdditionItem()
	{
		return GetItem(9);
	}

	protected override UUIItem OnSetBottomAdditionItem()
	{
		return GetItem(5);
	}

	protected override UUIItem OnSetTopAdditionItem()
	{
		return GetItem(6);
	}

	public override UUIExtendToggle GetItemGridExtendToggle()
	{
		return GetExtendToggle(7);
	}

	public void Apply<T>(T parameters) where T : IMediumItemGridBase
	{
		ClearVisibleComponent();
		ClearComponentList();
		ESmallItemGridType type = parameters.Type;
		bool flag = (uint)(type - 2) <= 2u;
		if (!flag || !(parameters is SmallItemGridBase smallItemGridBase) || smallItemGridBase.IsDoubleRewardVisible != true)
		{
			SetDoubleRewardVisible(bVisible: false);
		}
		if (parameters.Type == ESmallItemGridType.Empty)
		{
			ApplyEmptySmallItemGrid(parameters as EmptySmallItemGrid);
		}
		if (parameters.Type == ESmallItemGridType.Prop)
		{
			ApplyPropSmallItemGrid(parameters as PropSmallItemGrid);
		}
		if (parameters.Type == ESmallItemGridType.Phantom)
		{
			ApplyPhantomSmallItemGrid(parameters as PhantomSmallItemGrid);
		}
		if (parameters.Type == ESmallItemGridType.Character)
		{
			ApplyCharacterSmallItemGrid(parameters as CharacterSmallItemGrid);
		}
		if (parameters.Type == ESmallItemGridType.ForecastCharacter)
		{
			ApplyForecastCharacterSmallItemGrid(parameters as ForecastCharacterSmallItemGrid);
		}
		if (parameters.Type == ESmallItemGridType.CharacterOrnament)
		{
			ApplyCharacterOrnamentSmallItemGrid(parameters as CharacterOrnamentSmallItemGrid);
		}
		if (parameters.Type == ESmallItemGridType.Kurotato)
		{
			ApplyKurotatoWeaponSmallItemGrid(parameters as KurotatoSmallItemGrid);
		}
		if (parameters.Type == ESmallItemGridType.Weapon)
		{
			ApplyWeaponSmallItemGrid(parameters as WeaponSmallItemGrid);
		}
		if (parameters.Type == ESmallItemGridType.VehicleIntegration)
		{
			ApplyVehicleIntegrationSmallItemGrid(parameters as VehicleIntegrationSmallItemGrid);
		}
		RefreshComponentVisible();
		RefreshComponentHierarchyIndex();
	}

	public void ApplyEmptySmallItemGrid(EmptySmallItemGrid? parameters)
	{
		SetEmptySlotVisible(isVisible: true);
		SetTexture(null);
		SetSkinItemQuality(null);
		SetBottomTextVisible(bVisible: false);
		SetQuality();
		SetExtendToggleEnable(bEnable: false);
		SetElement(null);
		SetDirectionalFusionComponent(null);
	}

	public void ApplyEmptyWithoutAddSmallItemGrid(EmptySmallItemGrid? parameters)
	{
		ClearVisibleComponent();
		ClearComponentList();
		SetDoubleRewardVisible(bVisible: false);
		SetTexture(null);
		SetSkinItemQuality(null);
		SetBottomTextVisible(bVisible: false);
		SetQuality();
		SetExtendToggleEnable(bEnable: false);
		SetElement(null);
		RefreshComponentVisible();
		RefreshComponentHierarchyIndex();
	}

	public void ApplyPropSmallItemGrid(PropSmallItemGrid? parameters)
	{
		if (parameters != null)
		{
			bool valueOrDefault = parameters.IsLockVisible == true;
			bool valueOrDefault2 = parameters.IsReceivableVisible == true;
			bool valueOrDefault3 = parameters.IsLockVisibleBlack == true;
			bool valueOrDefault4 = parameters.IsStarReceivableVisible == true;
			bool valueOrDefault5 = parameters.IsReceivedVisible == true;
			bool? isNewVisible = parameters.IsNewVisible;
			bool? isNotFoundVisible = parameters.IsNotFoundVisible;
			float? coolDown = parameters.CoolDownTime;
			bool? isDisable = parameters.IsDisable;
			bool? isBirthdayEffectVisible = parameters.IsBirthdayEffectVisible;
			bool? isOrnamentConflictVisible = parameters.IsOrnamentConflictVisible;
			bool valueOrDefault6 = parameters.IsDoubleRewardVisible == true;
			SetIsDisable(isDisable);
			SetLockVisible(valueOrDefault);
			SetLockBlackVisible(valueOrDefault3);
			SetReceivableVisible(valueOrDefault2);
			SetReceivedVisible(valueOrDefault5);
			SetNewFlagVisible(isNewVisible);
			SetTimeFlagVisible(parameters.IsTimeFlagVisible);
			SetNotFoundVisible(isNotFoundVisible);
			SetCoolDown(coolDown);
			SetRedDotVisible(parameters.IsRedDotVisible);
			SetBirthdayEffect(isBirthdayEffectVisible);
			ApplyPropBaseDisplay(parameters);
			SetElement(parameters.ElementId);
			SetRoleDevelopStateTag(parameters.RoleDevelopStateTagType);
			SetStarReceivableVisible(valueOrDefault4);
			SetOrnamentConflictVisible(isOrnamentConflictVisible);
			SetDoubleRewardVisible(valueOrDefault6);
		}
	}

	public void ApplyPhantomSmallItemGrid(PhantomSmallItemGrid parameters)
	{
		if (parameters != null)
		{
			bool valueOrDefault = parameters.IsLockVisible == true;
			bool valueOrDefault2 = parameters.IsLockVisibleBlack == true;
			bool valueOrDefault3 = parameters.IsReceivableVisible == true;
			bool valueOrDefault4 = parameters.IsReceivedVisible == true;
			bool? isNewVisible = parameters.IsNewVisible;
			bool? isNotFoundVisible = parameters.IsNotFoundVisible;
			bool valueOrDefault5 = parameters.IsSelectedFlag == true;
			int? visionRoleHeadInfo = parameters.VisionRoleHeadInfo;
			int? fetterGroupId = parameters.FetterGroupId;
			SetLockVisible(valueOrDefault);
			SetLockAndDepracte(parameters.IsPhantomLock, parameters.IsPhantomDeprecate);
			SetLockBlackVisible(valueOrDefault2);
			SetReceivableVisible(valueOrDefault3);
			SetReceivedVisible(valueOrDefault4);
			SetNewFlagVisible(isNewVisible);
			SetNotFoundVisible(isNotFoundVisible);
			SetSelectedFlagVisible(valueOrDefault5);
			SetVisionRoleHead(visionRoleHeadInfo);
			SetVisionFetterGroup(fetterGroupId);
			SetRedDotVisible(parameters.IsRedDotVisible);
			ApplyPhantomBaseDisplay(parameters);
			SetDoubleRewardVisible(parameters.IsDoubleRewardVisible == true);
			SetMultiPlayerVisible(parameters.MultiPlayer);
		}
	}

	public void ApplyCharacterSmallItemGrid(CharacterSmallItemGrid? parameters)
	{
		if (parameters != null)
		{
			bool valueOrDefault = parameters.IsLockVisible == true;
			bool valueOrDefault2 = parameters.IsReceivableVisible == true;
			bool valueOrDefault3 = parameters.IsReceivedVisible == true;
			bool valueOrDefault4 = parameters.IsSelectedFlag == true;
			bool valueOrDefault5 = parameters.IsCookUp == true;
			bool valueOrDefault6 = parameters.IsBlack == true;
			SetIsBlack(valueOrDefault6);
			SetLockVisible(valueOrDefault);
			SetReceivableVisible(valueOrDefault2);
			SetReceivedVisible(valueOrDefault3);
			SetSelectedFlagVisible(valueOrDefault4);
			SetCookUpVisible(valueOrDefault5);
			SetElement(parameters.ElementId);
			SetRedDotVisible(parameters.IsRedDotVisible);
			ApplyCharacterBaseDisplay(parameters);
			SetDoubleRewardVisible(parameters.IsDoubleRewardVisible == true);
		}
	}

	public void ApplyForecastCharacterSmallItemGrid(ForecastCharacterSmallItemGrid? parameters)
	{
		if (parameters != null)
		{
			ApplyForecastCharacterBaseDisplay(parameters);
		}
	}

	public void ApplyWeaponSmallItemGrid(WeaponSmallItemGrid? parameters)
	{
		if (parameters != null)
		{
			SetIsDisable(parameters.IsDisable);
			RefreshWeaponLevelText(parameters.Level);
			SetWeaponResonanceLevel(parameters.ResonanceLevel);
			SetWeaponFlagVisible(parameters.IsWeaponFlagVisible);
			ApplyWeaponBaseDisplay(parameters);
		}
	}

	public void ApplyVehicleIntegrationSmallItemGrid(VehicleIntegrationSmallItemGrid? parameters)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		if (parameters != null)
		{
			VehicleIntegration value = ConfigVehicleIntegrationById.GetConfig(parameters.VehicleId.Value, true).Value;
			ExploreTools value2 = ConfigExploreToolsByPhantomSkillId.GetConfig(value.Id, true).Value;
			string icon = value2.Icon;
			UUITexture? texture = GetTexture(1);
			if (texture != null)
			{
				((UUIItem)texture).SetUIActive(false);
			}
			SetIconSprite(icon);
			SetNewFlagVisible(parameters.IsNewVisible);
		}
	}

	private void ApplyWeaponBaseDisplay(WeaponSmallItemGrid? parameters)
	{
		if (parameters != null)
		{
			Data = parameters.Data;
			SetTexture(parameters.ItemConfigId);
			SetItemQuality(parameters);
			SetExtendToggleEnable(bEnable: true);
		}
	}

	private void RefreshWeaponLevelText(int? level)
	{
		bool flag = level.HasValue && level.GetValueOrDefault() > 0;
		SetBottomTextVisible(flag);
		if (flag)
		{
			SetBottomTextId("Text_LevelShow_Text", new object[1] { level.Value });
		}
	}

	public void ApplyKurotatoWeaponSmallItemGrid(KurotatoSmallItemGrid param)
	{
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		SetRedDotVisible(param.IsRedDotVisible);
		SetReceivedVisible(param.IsReceivedVisible == true);
		if (param.CardType == EKurotatoCardType.Weapon)
		{
			Nullable config = ConfigKurotatoWeaponById.GetConfig(param.Id, true);
			if (config.HasValue)
			{
				KurotatoWeapon value = config.Value;
				Nullable config2 = ConfigKurotatoWeaponGroupById.GetConfig(value.GroupId, true);
				if (config2.HasValue)
				{
					KurotatoWeaponGroup value2 = config2.Value;
					if (!string.IsNullOrEmpty(value2.Icon))
					{
						value2 = config2.Value;
						SetTextureByIconPath(value2.Icon);
					}
				}
			}
			SetSkinQuality();
		}
		else
		{
			Nullable config3 = ConfigKurotatoItemById.GetConfig(param.Id, true);
			if (config3.HasValue)
			{
				KurotatoItem value3 = config3.Value;
				if (!string.IsNullOrEmpty(value3.Icon))
				{
					value3 = config3.Value;
					SetTextureByIconPath(value3.Icon);
				}
			}
			SetSkinQuality();
		}
		SetKurotatoItemQuality(param);
		RefreshBottomText(param);
		SetRightTopValueInfo(param.RightTopValue);
		SetExtendToggleEnable(bEnable: true);
	}

	private void SetKurotatoItemQuality(KurotatoSmallItemGrid param)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		int id = param.Id;
		UUISprite sprite = GetSprite(0);
		if (QualityItemConfigId == id)
		{
			((UUIItem)sprite).SetUIActive(true);
			return;
		}
		KurotatoQuality value = ConfigKurotatoQualityById.GetConfig(param.QualityId.Value, true).Value;
		string mediumItemGridQualitySpritePath = value.MediumItemGridQualitySpritePath;
		SetSpriteByPath(mediumItemGridQualitySpritePath, sprite, setSize: true);
		((UUIItem)sprite).SetUIActive(true);
		QualityItemConfigId = id;
	}

	public void ApplyCharacterOrnamentSmallItemGrid(CharacterOrnamentSmallItemGrid? parameters)
	{
		if (parameters != null)
		{
			bool valueOrDefault = parameters.IsLockVisibleBlack == true;
			bool valueOrDefault2 = parameters.IsReceivableVisible == true;
			bool valueOrDefault3 = parameters.IsReceivedVisible == true;
			bool valueOrDefault4 = parameters.IsSelectedFlag == true;
			bool valueOrDefault5 = parameters.IsOrnamentConflictVisible == true;
			SetLockBlackVisible(valueOrDefault);
			SetReceivableVisible(valueOrDefault2);
			SetReceivedVisible(valueOrDefault3);
			SetSelectedFlagVisible(valueOrDefault4);
			SetOrnamentConflictVisible(valueOrDefault5);
			SetRedDotVisible(parameters.IsRedDotVisible);
			ApplyCharacterOrnamentBaseDisplay(parameters);
		}
	}

	private void ApplyPropBaseDisplay(PropSmallItemGrid? parameters)
	{
		if (parameters == null)
		{
			return;
		}
		int? itemConfigId = parameters.ItemConfigId;
		Data = parameters.Data;
		UUITexture texture = GetTexture(1);
		InventoryDefine.EItemDataType? eItemDataType = InventoryConfig.Instance.GetItemDataTypeByConfigId(parameters.ItemConfigId.GetValueOrDefault());
		if (parameters.IsIconHide.HasValue && itemConfigId.GetValueOrDefault() > 0)
		{
			if (texture != null)
			{
				((UUIItem)texture).SetUIActive(false);
			}
		}
		else if (!string.IsNullOrEmpty(parameters.IconPath))
		{
			SetTextureByPath(parameters.IconPath, texture);
			if (texture != null)
			{
				((UUIItem)texture).SetUIActive(true);
			}
		}
		else if (eItemDataType == InventoryDefine.EItemDataType.DangoAbyssItem)
		{
			SetDangoItemTexture(itemConfigId.Value);
		}
		else if (eItemDataType == InventoryDefine.EItemDataType.HonamiStoryItem)
		{
			SetHonamiStoryItemTexture(itemConfigId.Value);
		}
		else if (eItemDataType == InventoryDefine.EItemDataType.MotorStickerItem)
		{
			SetMotorStickerTexture(itemConfigId.Value);
		}
		else
		{
			SetTexture(itemConfigId);
		}
		SetItemQuality(parameters);
		SetIconSprite(parameters.SpriteIconPath);
		RefreshBottomText(parameters);
		RefreshTopRightText(parameters);
		SetExtendToggleEnable(bEnable: true);
		RefreshSkin(parameters, itemConfigId);
		SmallItemGridMechaComponentParams mechaIconParams = GetMechaIconParams(itemConfigId.GetValueOrDefault(), eItemDataType);
		if (mechaIconParams != null)
		{
			RefreshComponent(typeof(SmallItemGridMechaComponent), true, mechaIconParams);
		}
	}

	private SmallItemGridMechaComponentParams? GetMechaIconParams(int itemId, InventoryDefine.EItemDataType? itemType)
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		MechaPart value2;
		switch (itemType)
		{
		case InventoryDefine.EItemDataType.MechaPartItem:
		{
			Nullable config3 = ConfigMechaPartById.GetConfig(itemId, true);
			if (!config3.HasValue)
			{
				return null;
			}
			SmallItemGridMechaComponentParams smallItemGridMechaComponentParams2 = new SmallItemGridMechaComponentParams();
			value2 = config3.Value;
			smallItemGridMechaComponentParams2.PartType = (EMechaPartType)value2.PartTypeId;
			smallItemGridMechaComponentParams2.ZoneId = 0;
			return smallItemGridMechaComponentParams2;
		}
		case InventoryDefine.EItemDataType.MechaDyeColorItem:
		{
			Nullable config4 = ConfigMechaDyeColorById.GetConfig(itemId, true);
			if (!config4.HasValue)
			{
				return null;
			}
			SmallItemGridMechaComponentParams smallItemGridMechaComponentParams3 = new SmallItemGridMechaComponentParams();
			MechaDyeColor value3 = config4.Value;
			smallItemGridMechaComponentParams3.PartType = (EMechaPartType)value3.PartTypeId;
			value3 = config4.Value;
			smallItemGridMechaComponentParams3.ZoneId = value3.ZoneId;
			return smallItemGridMechaComponentParams3;
		}
		case InventoryDefine.EItemDataType.MechaChromaItem:
		{
			Nullable config = ConfigMechaChromaById.GetConfig(itemId, true);
			if (!config.HasValue)
			{
				break;
			}
			MechaChroma value = config.Value;
			if (value.LimitPartIdsLength > 0)
			{
				value = config.Value;
				Nullable config2 = ConfigMechaPartById.GetConfig(value.LimitPartIds(0), true);
				if (config2.HasValue)
				{
					SmallItemGridMechaComponentParams smallItemGridMechaComponentParams = new SmallItemGridMechaComponentParams();
					value2 = config2.Value;
					smallItemGridMechaComponentParams.PartType = (EMechaPartType)value2.PartTypeId;
					smallItemGridMechaComponentParams.ZoneId = 0;
					return smallItemGridMechaComponentParams;
				}
			}
			break;
		}
		}
		return null;
	}

	public void SetElement(int? elementId)
	{
		RefreshComponent(typeof(SmallItemGridElementComponent), elementId.HasValue, elementId);
	}

	public void SetDirectionalFusionComponent(int? phantomFetterId)
	{
		RefreshComponent(typeof(SmallItemGridDirectionalFusionComponent), phantomFetterId.HasValue, phantomFetterId);
	}

	private void ApplyPhantomBaseDisplay(PhantomSmallItemGrid parameters)
	{
		if (parameters == null)
		{
			return;
		}
		int? itemConfigId = parameters.ItemConfigId;
		int? monsterId = parameters.MonsterId;
		int? phantomId = parameters.PhantomId;
		string qualityIconResourceId = parameters.QualityIconResourceId;
		bool? isQualityHidden = parameters.IsQualityHidden;
		bool? iconHidden = parameters.IconHidden;
		Data = parameters.Data;
		if (iconHidden == true)
		{
			UUITexture? texture = GetTexture(1);
			if (texture != null)
			{
				((UUIItem)texture).SetUIActive(false);
			}
		}
		else if (monsterId.HasValue)
		{
			SetMonsterTexture(monsterId.Value);
		}
		else if (phantomId.HasValue)
		{
			SetPhantomTexture(phantomId.Value);
		}
		else
		{
			SetTexture(itemConfigId);
		}
		UUISprite sprite = GetSprite(0);
		if (isQualityHidden == true)
		{
			((UUIItem)sprite).SetUIActive(false);
		}
		else if (qualityIconResourceId != null)
		{
			SetQualityByResourceId(qualityIconResourceId);
			QualityItemConfigId = parameters.ItemConfigId.GetValueOrDefault();
		}
		else
		{
			SetQuality(itemConfigId);
		}
		RefreshBottomText(parameters);
		RefreshTopRightText(parameters);
		SetExtendToggleEnable(bEnable: true);
	}

	private void ApplyCharacterBaseDisplay(SmallItemGridBase? parameters)
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		if (parameters != null)
		{
			int num = parameters.ItemConfigId.Value;
			Data = parameters.Data;
			UUITexture texture = GetTexture(1);
			if (num > 10000)
			{
				TrialRoleInfo value = RoleConfig.Instance.GetTrialRoleConfig(num).Value;
				num = value.ParentId;
			}
			int? skinId = parameters.SkinId;
			if (skinId.HasValue)
			{
				RoleSkin value2 = SkinConfig.Instance.GetRoleSkinConfig(skinId.Value).Value;
				string roleHeadIconLarge = value2.RoleHeadIconLarge;
				SetRoleSkinIcon(roleHeadIconLarge, texture, skinId.Value);
			}
			else
			{
				RoleInfo value3 = RoleConfig.Instance.GetRoleConfig(num).Value;
				string roleHeadIconBig = value3.RoleHeadIconBig;
				SetRoleIcon(roleHeadIconBig, texture, num);
			}
			((UUIItem)texture).SetUIActive(true);
			SetNormalItemQualityInternal(parameters.IsQualityHidden, parameters.QualityId, num, parameters.QualityIcon, parameters.QualityType);
			RefreshBottomText(parameters);
			RefreshTopRightText(parameters);
			SetExtendToggleEnable(bEnable: true);
		}
	}

	private void ApplyForecastCharacterBaseDisplay(ForecastCharacterSmallItemGrid? parameters)
	{
		if (parameters != null)
		{
			Data = parameters.Data;
			IRoleDevProsProjectConfig? roleDevProsProjectConfig = RoleDevConfig.Instance.GetRoleDevProsProjectConfig(parameters.RoleId.Value);
			int elementId = roleDevProsProjectConfig.ElementId;
			string roleHeadIcon = roleDevProsProjectConfig.RoleHeadIcon;
			SetTextureByIconPath(roleHeadIcon);
			SetBottomTextId("Text_LevelShow_Text", new object[1] { 1 });
			SetElement(elementId);
			SetExtendToggleEnable(bEnable: true);
		}
	}

	private void ApplyCharacterOrnamentBaseDisplay(CharacterOrnamentSmallItemGrid? parameters)
	{
		if (parameters != null)
		{
			Data = parameters.Data;
			int value = parameters.ItemConfigId.Value;
			SetTexture(value);
			SetItemQuality(parameters);
			RefreshBottomText(parameters);
			RefreshTopRightText(parameters);
			SetExtendToggleEnable(bEnable: true);
			RefreshSkin(parameters, value);
		}
	}

	public void SetLockVisible(bool bVisible)
	{
		RefreshComponent(typeof(SmallItemGridLockComponent), bVisible, bVisible);
	}

	public void SetArrowVisible(bool bVisible)
	{
		RefreshComponent(typeof(SmallItemGridArrowComponent), bVisible, bVisible);
	}

	public void SetLockAndDepracte(bool? isLock, bool? isDeprecate)
	{
		ISmallItemGridLockAndDeprecate smallItemGridLockAndDeprecate = new SmallItemGridLockAndDeprecate
		{
			IsLock = isLock,
			IsDeprecate = isDeprecate
		};
		bool value = isLock == true || isDeprecate == true;
		RefreshComponent(typeof(SmallItemGridLockAndDeprecateComponent), value, smallItemGridLockAndDeprecate);
	}

	public void SetLockBlackVisible(bool bVisible)
	{
		RefreshComponent(typeof(SmallItemGridLockBlackComponent), bVisible, bVisible);
	}

	public void SetLockBlackBigVisible(bool bVisible)
	{
		RefreshComponent(typeof(SmallItemGridLockBlackBigComponent), bVisible, bVisible);
	}

	public void SetCurrentEquipmentVisible(bool bVisible)
	{
		RefreshComponent(typeof(SmallItemGridCurrentEquipmentComponent), bVisible, bVisible);
	}

	public void SetReceivableVisible(bool bVisible)
	{
		RefreshComponent(typeof(SmallItemGridReceivableComponent), bVisible, bVisible);
	}

	public void SetStarReceivableVisible(bool bVisible)
	{
		RefreshComponent(typeof(SmallItemGridStarReceivableComponent), bVisible, bVisible);
	}

	public void SetPreviewVisible(bool bVisible)
	{
		RefreshComponent(typeof(SmallItemGridPreviewComponent), bVisible, bVisible);
	}

	public void SetReceivedVisible(bool bVisible)
	{
		RefreshComponent(typeof(SmallItemGridReceivedComponent), bVisible, bVisible);
	}

	public void SetReceivedColor(string hexColor)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		if (RefreshComponent(typeof(SmallItemGridReceivedComponent), false, true) is SmallItemGridReceivedComponent smallItemGridReceivedComponent)
		{
			UniTaskExtensions.ContinueWith<ItemGridComponent>(smallItemGridReceivedComponent.GetAsync(), (Action<ItemGridComponent>)((ItemGridComponent component) =>
			{
				(component as SmallItemGridReceivedComponent)?.SetSpriteColor(hexColor);
			}));
		}
	}

	public void SetSelectedFlagVisible(bool bVisible)
	{
		RefreshComponent(typeof(SmallItemGridSelectedFlagComponent), bVisible, bVisible);
	}

	public void SetSelectVisible(bool bVisible)
	{
		RefreshComponent(typeof(SmallItemGridSelectComponent), bVisible, bVisible);
	}

	private void SetCookUpVisible(bool bVisible)
	{
		RefreshComponent(typeof(SmallItemGridCookUpComponent), bVisible, bVisible);
	}

	public void SetFirstRewardVisible(bool bVisible)
	{
		RefreshComponent(typeof(SmallItemGridFirstRewardComponent), bVisible, bVisible);
	}

	public void SetExchangeRewardVisible(bool bVisible)
	{
		RefreshComponent(typeof(SmallItemGridExchangeRewardComponent), bVisible, bVisible);
	}

	public void SetDoubleRewardVisible(bool bVisible)
	{
		RefreshComponent(typeof(SmallItemGridDoubleRewardComponent), bVisible, bVisible);
	}

	protected void SetTextureByIconPath(string iconPath)
	{
		UUITexture texture = GetTexture(1);
		if (texture != null)
		{
			((UUIItem)texture).SetUIActive(true);
		}
		SetTextureByPath(iconPath, texture);
	}

	private void SetTexture(int? itemConfigId)
	{
		UUITexture texture = GetTexture(1);
		if (!itemConfigId.HasValue)
		{
			((UUIItem)texture).SetUIActive(false);
			return;
		}
		SetItemIcon(texture, itemConfigId.Value);
		((UUIItem)texture).SetUIActive(true);
	}

	private void SetMotorStickerTexture(int itemId)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		UUITexture texture = GetTexture(1);
		Nullable motorStickerConfig = MotorDiyConfig.Instance.GetMotorStickerConfig(itemId);
		object obj;
		if (!motorStickerConfig.HasValue)
		{
			obj = null;
		}
		else
		{
			MotorSticker valueOrDefault = motorStickerConfig.GetValueOrDefault();
			obj = valueOrDefault.Icon;
		}
		string text = (string)obj;
		if (string.IsNullOrEmpty(text))
		{
			((UUIItem)texture).SetUIActive(false);
			return;
		}
		SetTextureByPath(text, texture);
		((UUIItem)texture).SetUIActive(true);
	}

	private void SetDangoItemTexture(int itemId)
	{
		IDangoPluginIconInfo dangoPluginIcon = new DangoPluginIconInfo
		{
			PluginItemId = itemId
		};
		SetDangoPluginIcon(dangoPluginIcon);
		UUITexture? texture = GetTexture(1);
		if (texture != null)
		{
			((UUIItem)texture).SetUIActive(false);
		}
	}

	private void SetHonamiStoryItemTexture(int itemId)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		UUITexture texture = GetTexture(1);
		Nullable honamiStoryItem = HonamiStoryConfig.Instance.GetHonamiStoryItem(itemId);
		if (!honamiStoryItem.HasValue || !honamiStoryItem.HasValue)
		{
			((UUIItem)texture).SetUIActive(false);
			return;
		}
		HonamiStoryItem value = honamiStoryItem.Value;
		SetTextureByPath(value.IconMiddle, texture);
		((UUIItem)texture).SetUIActive(true);
	}

	private void SetMonsterTexture(int monsterId)
	{
		UUITexture texture = GetTexture(1);
		string monsterIcon = MonsterInfoConfig.Instance.GetMonsterIcon(monsterId);
		SetTextureByPath(monsterIcon, texture);
		((UUIItem)texture).SetUIActive(true);
	}

	private void SetPhantomTexture(int phantomId)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		UUITexture texture = GetTexture(1);
		Nullable phantomItemById = PhantomBattleConfig.Instance.GetPhantomItemById(phantomId);
		PhantomItem value = phantomItemById.Value;
		SetTextureByPath(value.IconMiddle, texture);
		((UUIItem)texture).SetUIActive(true);
	}

	public void RefreshSkin(SmallItemGridBase parameters, int? itemId)
	{
		ISmallItemGridSkinComponentParams smallItemGridSkinComponentParams = new SmallItemGridSkinComponentParams
		{
			SkinId = itemId,
			BottomText = parameters.BottomText
		};
		bool flag = false;
		if (itemId.HasValue)
		{
			InventoryDefine.EItemDataType itemDataTypeByConfigId = InventoryConfig.Instance.GetItemDataTypeByConfigId(itemId.Value);
			flag = itemDataTypeByConfigId == InventoryDefine.EItemDataType.WeaponSkinItem || itemDataTypeByConfigId == InventoryDefine.EItemDataType.RoleSkinItem || itemDataTypeByConfigId == InventoryDefine.EItemDataType.FlySkinItem || itemDataTypeByConfigId == InventoryDefine.EItemDataType.CalabashSkinItem || itemDataTypeByConfigId == InventoryDefine.EItemDataType.OrnamentItem;
		}
		if (flag)
		{
			SetBottomTextVisible(bVisible: false);
		}
		RefreshComponent(typeof(SmallItemGridSkinComponent), flag, flag ? smallItemGridSkinComponentParams : null);
	}

	public void SetIconSprite(string? iconSpritePath)
	{
		UUISprite sprite = GetSprite(11);
		if (string.IsNullOrEmpty(iconSpritePath))
		{
			if (sprite != null)
			{
				((UUIItem)sprite).SetUIActive(false);
			}
			return;
		}
		SetSpriteByPath(iconSpritePath, sprite, setSize: false);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(true);
		}
	}

	public void RefreshSkinByDefault(int qualityId, InventoryDefine.EItemDataType itemType)
	{
		ISmallItemGridSkinComponentParams smallItemGridSkinComponentParams = new SmallItemGridSkinComponentParams
		{
			QualityId = qualityId
		};
		if (itemType == InventoryDefine.EItemDataType.WeaponSkinItem || itemType == InventoryDefine.EItemDataType.RoleSkinItem || itemType == InventoryDefine.EItemDataType.FlySkinItem || itemType == InventoryDefine.EItemDataType.CalabashSkinItem || itemType == InventoryDefine.EItemDataType.OrnamentItem)
		{
			SetBottomTextVisible(bVisible: false);
		}
		RefreshComponent(typeof(SmallItemGridSkinComponent), true, smallItemGridSkinComponentParams);
	}

	public void SetItemQuality(SmallItemGridBase parameters)
	{
		if (!parameters.ItemConfigId.HasValue)
		{
			SetSkinQuality();
			SetNormalItemQuality(parameters);
			return;
		}
		switch (InventoryConfig.Instance.GetItemDataTypeByConfigId(parameters.ItemConfigId.Value))
		{
		case InventoryDefine.EItemDataType.WeaponSkinItem:
		case InventoryDefine.EItemDataType.RoleSkinItem:
		case InventoryDefine.EItemDataType.FlySkinItem:
		case InventoryDefine.EItemDataType.CalabashSkinItem:
			SetSkinQualityByParameters(parameters);
			break;
		case InventoryDefine.EItemDataType.DangoAbyssItem:
			SetDangoAbyssItemQuality(parameters);
			break;
		case InventoryDefine.EItemDataType.HonamiStoryItem:
			SetHonamiStoryItemQuality(parameters);
			break;
		case InventoryDefine.EItemDataType.PinballRoleItem:
		case InventoryDefine.EItemDataType.PinballWeaponItem:
			SetPinballItemQuality(parameters);
			break;
		default:
			SetSkinQuality();
			SetNormalItemQuality(parameters);
			break;
		}
	}

	public void SetSkinQualityByParameters(SmallItemGridBase parameters)
	{
		SetQuality();
		SetSkinItemQuality(parameters);
	}

	public void SetQuality(int? itemConfigId = null)
	{
		UUISprite sprite = GetSprite(0);
		if (!itemConfigId.HasValue)
		{
			((UUIItem)sprite).SetUIActive(false);
			return;
		}
		if (QualityItemConfigId == itemConfigId)
		{
			((UUIItem)sprite).SetUIActive(true);
			return;
		}
		QualityItemConfigId = itemConfigId.Value;
		SetItemQualityIcon(sprite, itemConfigId.Value, null, (EQualityIconType)0);
		((UUIItem)sprite).SetUIActive(true);
	}

	public void SetSkinQuality(int? itemConfigId = null)
	{
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		UUISprite sprite = GetSprite(8);
		if (!itemConfigId.HasValue)
		{
			((UUIItem)sprite).SetUIActive(false);
			return;
		}
		if (QualityItemConfigId == itemConfigId)
		{
			((UUIItem)sprite).SetUIActive(true);
			return;
		}
		QualityItemConfigId = itemConfigId.Value;
		ItemConfig itemConfigData = InventoryConfig.Instance.GetItemConfigData(itemConfigId.Value);
		Nullable itemQualityById = CommonConfig.Instance.GetItemQualityById(itemConfigData.QualityId);
		QualityInfo value = itemQualityById.Value;
		SetSpriteByPath(value.SkinQuality, sprite, setSize: false);
		((UUIItem)sprite).SetUIActive(true);
	}

	private void SetNormalItemQuality(SmallItemGridBase? parameters)
	{
		UUISprite sprite = GetSprite(0);
		if (parameters == null)
		{
			((UUIItem)sprite).SetUIActive(false);
		}
		else
		{
			SetNormalItemQualityInternal(parameters.IsQualityHidden, parameters.QualityId, parameters.ItemConfigId, parameters.QualityIcon, parameters.QualityType);
		}
	}

	private void SetPinballItemQuality(SmallItemGridBase? parameters)
	{
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		if (parameters == null || !parameters.ItemConfigId.HasValue)
		{
			((UUIItem)GetSprite(0)).SetUIActive(false);
			return;
		}
		ItemConfig itemConfigData = InventoryConfig.Instance.GetItemConfigData(parameters.ItemConfigId.Value);
		if (itemConfigData == null)
		{
			((UUIItem)GetSprite(0)).SetUIActive(false);
		}
		else
		{
			SetNormalItemQualityInternal(parameters.IsQualityHidden, parameters.QualityId ?? itemConfigData.QualityId, parameters.ItemConfigId, parameters.QualityIcon, (EQualityIconType)(((Nullable)parameters.QualityType) ?? 4));
		}
	}

	private void SetNormalItemQualityInternal(bool? isQualityHidden, int? qualityId, int? itemConfigId, string? qualityIcon, Nullable qualityType)
	{
		UUISprite sprite = GetSprite(0);
		if (isQualityHidden == true)
		{
			((UUIItem)sprite).SetUIActive(false);
		}
		else if (!string.IsNullOrEmpty(qualityIcon))
		{
			SetQualityIconById(qualityIcon);
			QualityItemConfigId = (itemConfigId.HasValue ? itemConfigId.Value : 0);
		}
		else if (qualityId > 0)
		{
			SetQualityIconById(sprite, qualityId.Value, null, qualityType);
			((UUIItem)sprite).SetUIActive(true);
			QualityItemConfigId = (itemConfigId.HasValue ? itemConfigId.Value : 0);
		}
		else if (qualityId == 0)
		{
			string defaultQualitySpritePath = SmallItemGridModel.Instance.DefaultQualitySpritePath;
			SetSpriteByPath(defaultQualitySpritePath, sprite, setSize: false);
			((UUIItem)sprite).SetUIActive(true);
			QualityItemConfigId = (itemConfigId.HasValue ? itemConfigId.Value : 0);
		}
		else
		{
			SetQuality(itemConfigId);
		}
	}

	private void SetSkinItemQuality(SmallItemGridBase? parameters)
	{
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		UUISprite sprite = GetSprite(8);
		if (parameters == null)
		{
			((UUIItem)sprite).SetUIActive(false);
		}
		else if (parameters.IsQualityHidden == true)
		{
			((UUIItem)sprite).SetUIActive(false);
		}
		else if (parameters.QualityId > 0)
		{
			Nullable itemQualityById = CommonConfig.Instance.GetItemQualityById(parameters.QualityId.Value);
			QualityInfo value = itemQualityById.Value;
			SetSpriteByPath(value.SkinQuality, sprite, setSize: false);
			((UUIItem)sprite).SetUIActive(true);
			QualityItemConfigId = (parameters.ItemConfigId.HasValue ? parameters.ItemConfigId.Value : 0);
		}
		else if (parameters.QualityId == 0)
		{
			string defaultQualitySpritePath = SmallItemGridModel.Instance.DefaultQualitySpritePath;
			SetSpriteByPath(defaultQualitySpritePath, sprite, setSize: false);
			((UUIItem)sprite).SetUIActive(true);
			QualityItemConfigId = (parameters.ItemConfigId.HasValue ? parameters.ItemConfigId.Value : 0);
		}
		else
		{
			SetSkinQuality(parameters.ItemConfigId);
		}
	}

	private void SetDangoAbyssItemQuality(SmallItemGridBase? parameters)
	{
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Invalid comparison between Unknown and I4
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		UUISprite sprite = GetSprite(0);
		if (parameters == null || !parameters.ItemConfigId.HasValue)
		{
			((UUIItem)sprite).SetUIActive(false);
			return;
		}
		if (parameters.IsQualityHidden == true)
		{
			((UUIItem)sprite).SetUIActive(false);
			return;
		}
		if (QualityItemConfigId == parameters.ItemConfigId)
		{
			((UUIItem)sprite).SetUIActive(true);
			return;
		}
		QualityItemConfigId = parameters.ItemConfigId.Value;
		Nullable abyssQualityByPluginItemId = DangoAbyssConfig.Instance.GetAbyssQualityByPluginItemId(parameters.ItemConfigId.Value);
		EQualityIconType valueOrDefault = parameters.QualityType.GetValueOrDefault();
		string path = null;
		AbyssQuality value;
		if ((int)valueOrDefault == 0)
		{
			value = abyssQualityByPluginItemId.Value;
			path = value.BackgroundSprite ?? SmallItemGridModel.Instance.DefaultQualitySpritePath;
		}
		else if ((int)valueOrDefault == 3)
		{
			value = abyssQualityByPluginItemId.Value;
			path = value.MediumItemGridQualitySpritePath ?? SmallItemGridModel.Instance.DefaultQualitySpritePath;
		}
		SetSpriteByPath(path, sprite, setSize: false);
		((UUIItem)sprite).SetUIActive(true);
	}

	private void SetHonamiStoryItemQuality(SmallItemGridBase? parameters)
	{
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Invalid comparison between Unknown and I4
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		UUISprite sprite = GetSprite(0);
		if (parameters == null || !parameters.ItemConfigId.HasValue)
		{
			((UUIItem)sprite).SetUIActive(false);
			return;
		}
		if (parameters.IsQualityHidden == true)
		{
			((UUIItem)sprite).SetUIActive(false);
			return;
		}
		if (QualityItemConfigId == parameters.ItemConfigId)
		{
			((UUIItem)sprite).SetUIActive(true);
			return;
		}
		QualityItemConfigId = parameters.ItemConfigId.Value;
		Nullable honamiStoryItem = HonamiStoryConfig.Instance.GetHonamiStoryItem(parameters.ItemConfigId.Value);
		HonamiStoryConfig instance = HonamiStoryConfig.Instance;
		HonamiStoryItem value = honamiStoryItem.Value;
		Nullable honamiStoryQuality = instance.GetHonamiStoryQuality(value.QualityId);
		EQualityIconType valueOrDefault = parameters.QualityType.GetValueOrDefault();
		string path = null;
		HonamiStoryItemQuality value2;
		if ((int)valueOrDefault == 0)
		{
			value2 = honamiStoryQuality.Value;
			path = value2.BackgroundSprite ?? SmallItemGridModel.Instance.DefaultQualitySpritePath;
		}
		else if ((int)valueOrDefault == 3)
		{
			value2 = honamiStoryQuality.Value;
			path = value2.MediumItemGridQualitySpritePath ?? SmallItemGridModel.Instance.DefaultQualitySpritePath;
		}
		SetSpriteByPath(path, sprite, setSize: false);
		((UUIItem)sprite).SetUIActive(true);
	}

	public void SetItemQualityByPath(string qualityIconPath)
	{
		UUISprite sprite = GetSprite(0);
		if (sprite == null)
		{
			((UUIItem)sprite).SetUIActive(false);
			return;
		}
		SetSpriteByPath(qualityIconPath, sprite, setSize: true);
		((UUIItem)sprite).SetUIActive(true);
	}

	private void SetQualityByPath(string? path)
	{
		UUISprite sprite = GetSprite(0);
		if (path == null)
		{
			if (sprite != null)
			{
				((UUIItem)sprite).SetUIActive(false);
			}
			return;
		}
		if (StringUtils.IsEmpty(path))
		{
			if (sprite != null)
			{
				((UUIItem)sprite).SetUIActive(false);
			}
			return;
		}
		SetSpriteByPath(path, sprite, setSize: true);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(true);
		}
	}

	public void SetOrnamentConflictVisible(bool? bVisible)
	{
		RefreshComponent(typeof(SmallItemGridOrnamentConflictComponent), bVisible, bVisible);
	}

	private void SetQualityByResourceId(string resourceId)
	{
		UUISprite sprite = GetSprite(0);
		if (sprite != null)
		{
			string resourcePath = UiResourceConfig.Instance.GetResourcePath(resourceId);
			if (StringUtils.IsEmpty(resourcePath))
			{
				((UUIItem)sprite).SetUIActive(false);
				return;
			}
			SetSpriteByPath(resourcePath, sprite, setSize: true);
			((UUIItem)sprite).SetUIActive(true);
		}
	}

	private void RefreshBottomText(SmallItemGridBase parameters)
	{
		if (parameters != null)
		{
			string bottomTextId = parameters.BottomTextId;
			string bottomText = parameters.BottomText;
			object[] bottomTextParameter = parameters.BottomTextParameter;
			bool flag = !StringUtils.IsEmpty(bottomTextId) || !StringUtils.IsEmpty(bottomText);
			SetBottomTextVisible(flag);
			if (flag)
			{
				SetBottomTextId(bottomTextId, bottomTextParameter);
				SetBottomText(bottomText);
			}
		}
	}

	public void SetBottomTextId(string? textId, object[]? textParameter)
	{
		UUIText text = GetText(3);
		if (!StringUtils.IsEmpty(textId))
		{
			if (textParameter != null)
			{
				LguiUtil.Instance.SetLocalTextNew(text, textId, textParameter);
			}
			else
			{
				LguiUtil.Instance.SetLocalTextNew(text, textId);
			}
		}
	}

	public void SetBottomText(string? text)
	{
		UUIText text2 = GetText(3);
		if (!StringUtils.IsEmpty(text))
		{
			text2.SetText(text, true);
		}
	}

	public void SetBottomTextColor(string hexColor)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		((UUIItem)GetText(3)).SetColor(FColor.FromHex(hexColor));
	}

	public void SetBottomTextVisible(bool bVisible)
	{
		UUISprite sprite = GetSprite(4);
		UUIText text = GetText(3);
		if (((UUIItem)sprite).IsUIActiveSelf() != bVisible)
		{
			((UUIItem)sprite).SetUIActive(bVisible);
		}
		if (((UUIItem)text).IsUIActiveSelf() != bVisible)
		{
			((UUIItem)text).SetUIActive(bVisible);
		}
	}

	public void RefreshTopRightText(SmallItemGridBase parameters)
	{
		ISmallItemTopRightTagComponentParams smallItemTopRightTagComponentParams = new SmallItemTopRightTagComponentParams
		{
			TopRightTextBgColor = parameters.TopRightTextBgColor,
			TopRightTextColor = parameters.TopRightTextColor,
			TopRightTextId = parameters.TopRightTextId,
			TopRightText = parameters.TopRightText,
			TopRightTextParameter = parameters.TopRightTextParameter
		};
		bool value = !StringUtils.IsEmpty(parameters.TopRightTextId) || !StringUtils.IsEmpty(parameters.TopRightText);
		RefreshComponent(typeof(SmallItemTopRightTagComponent), value, smallItemTopRightTagComponentParams);
	}

	public void SetRightTopValueInfo(string? value)
	{
		bool value2 = !string.IsNullOrEmpty(value);
		RefreshComponent(typeof(SmallItemGridRightTopValueComponent), value2, value);
	}

	public void SetCoolDown(float? coolDown, float? totalCdTime = null)
	{
		ISmallItemGridCoolDownComponentParams smallItemGridCoolDownComponentParams = new SmallItemGridCoolDownComponentParams
		{
			CoolDown = coolDown,
			TotalCdTime = totalCdTime
		};
		RefreshComponent(typeof(SmallItemGridCoolDownComponent), coolDown.HasValue && coolDown > 0f, smallItemGridCoolDownComponentParams);
	}

	public void SetIsDisable(bool? isDisable)
	{
		RefreshComponent(typeof(SmallItemGridDisableComponent), isDisable == true, isDisable);
	}

	public void SetDisableComponentColor(string hexColor, bool isDisable = true)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		if (RefreshComponent(typeof(SmallItemGridDisableComponent), false, isDisable) is SmallItemGridDisableComponent smallItemGridDisableComponent)
		{
			UniTaskExtensions.ContinueWith<ItemGridComponent>(smallItemGridDisableComponent.GetAsync(), (Action<ItemGridComponent>)((ItemGridComponent component) =>
			{
				(component as SmallItemGridDisableComponent)?.SetSpriteColor(hexColor);
			}));
		}
	}

	public void SetIsBlack(bool isBlack)
	{
		RefreshComponent(typeof(SmallItemGridBlackComponent), isBlack, isBlack);
	}

	public void SetNewFlagVisible(bool? isVisible)
	{
		RefreshComponent(typeof(SmallItemGridNewFlagComponent), isVisible == true, isVisible);
	}

	public void SetTimeFlagVisible(bool? bVisible)
	{
		RefreshComponent(typeof(SmallItemGridTimeFlagComponent), bVisible, bVisible);
	}

	private void SetNotFoundVisible(bool? isVisible)
	{
		RefreshComponent(typeof(SmallItemGridNotFoundComponent), isVisible == true, isVisible);
	}

	public void SetRedDotVisible(bool? isVisible)
	{
		RefreshComponent(typeof(SmallItemGridRedDotComponent), isVisible == true, isVisible);
	}

	public void SetRedDotNumCount(int? count)
	{
		bool flag = count.HasValue && count.Value > 0;
		RefreshComponent(typeof(SmallItemGridRedDotNumComponent), flag, flag ? ((object)count.Value) : null);
	}

	public void SetRoleDevelopStateTag(ERoleDevelopStateTagType? roleDevelopStateTagType)
	{
		RefreshComponent(typeof(SmallItemGridRoleDevelopStateTagComponent), roleDevelopStateTagType.HasValue, roleDevelopStateTagType);
	}

	public void SetWeaponResonanceLevel(int? resonanceLevel)
	{
		RefreshComponent(typeof(SmallItemGridWeaponResonanceLevelComponent), resonanceLevel.HasValue, resonanceLevel);
	}

	public void SetWeaponFlagVisible(bool? bVisible)
	{
		RefreshComponent(typeof(SmallItemGridWeaponFlagComponent), bVisible == true, bVisible);
	}

	public void SetDangoPluginIcon(IDangoPluginIconInfo? dangoPluginIconInfo)
	{
		RefreshComponent(typeof(SmallItemGridDangoPluginIconComponent), true, dangoPluginIconInfo);
	}

	public void SetBirthdayEffect(bool? bVisible)
	{
		RefreshComponent(typeof(SmallItemGridBirthdayEffectComponent), true, bVisible);
	}

	public void SetEmptySlotVisible(bool isVisible)
	{
		if (RefreshComponent(typeof(SmallItemGridEmptySlotComponent), isVisible, isVisible) is SmallItemGridEmptySlotComponent smallItemGridEmptySlotComponent)
		{
			if (isVisible)
			{
				smallItemGridEmptySlotComponent.BindEmptySlotButtonCallback(OnClickedEmptySlotButton);
			}
			else
			{
				smallItemGridEmptySlotComponent.UnBindEmptySlotButtonCallback();
			}
		}
	}

	protected void OnClickedEmptySlotButton()
	{
		if (OnClickedEmptySlotButtonCallback != null)
		{
			SmallItemGridButtonCallback obj = new SmallItemGridButtonCallback
			{
				SmallItemGrid = this,
				Data = Data
			};
			OnClickedEmptySlotButtonCallback(obj);
		}
	}

	private void SetVisionRoleHead(int? visionHeadInfo)
	{
		RefreshComponent(typeof(SmallItemGridVisionRoleHeadComponent), visionHeadInfo.HasValue, visionHeadInfo);
	}

	public void SetRoleHead(int? roleHeadInfo)
	{
		RefreshComponent(typeof(SmallItemGridRoleHeadComponent), roleHeadInfo.HasValue, roleHeadInfo);
	}

	public void SetVisionFetterGroup(int? fetterGroupId)
	{
		RefreshComponent(typeof(SmallItemGridVisionFetterComponent), fetterGroupId.HasValue && fetterGroupId > 0, fetterGroupId);
	}

	public void BindEmptySlotButtonCallback(Action<SmallItemGridButtonCallback>? callback)
	{
		OnClickedEmptySlotButtonCallback = callback;
	}

	public override void SetSelected(bool bSelected, bool bForce = false)
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		UUIExtendToggle extendToggle = GetExtendToggle(7);
		if (bSelected)
		{
			if (bForce)
			{
				extendToggle.SetToggleStateForce((EToggleState)1, false, false, false);
			}
			else
			{
				extendToggle.SetToggleState((EToggleState)1, false, false, false);
			}
		}
		else if (bForce)
		{
			extendToggle.SetToggleStateForce((EToggleState)0, false, false, false);
		}
		else
		{
			extendToggle.SetToggleState((EToggleState)0, false, false, false);
		}
		IsSelected = bSelected;
		IsForceSelected = bForce;
	}

	public void SetIconByPath(string iconPath)
	{
		SetTextureByIconPath(iconPath);
	}

	public void SetLeftTopIconVisible(string? path)
	{
		RefreshComponent(typeof(SmallItemGridLeftTopIconComponent), path != null, path);
	}

	public void SetMultiPlayerVisible(SmallItemMultiPlayer? @params)
	{
		RefreshComponent(typeof(SmallItemGridMultiPlayerComponent), @params != null && @params.Players.Count > 0, @params);
	}

	private void SetQualityIconById(string qualityIcon)
	{
		UUISprite sprite = GetSprite(0);
		if (string.IsNullOrEmpty(qualityIcon))
		{
			((UUIItem)sprite).SetUIActive(false);
			return;
		}
		SetSpriteByPath(qualityIcon, sprite, setSize: true);
		((UUIItem)sprite).SetUIActive(true);
	}
}
