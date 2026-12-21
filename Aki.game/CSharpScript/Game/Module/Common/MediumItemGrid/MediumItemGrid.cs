using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.Kurotato;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Module.RoleUi.RoleDevelop;
using CSharpScript.Game.Module.Skin;
using UnrealEngine;

namespace CSharpScript.Game.Module.Common.MediumItemGrid;

public class MediumItemGrid : ItemGridBase
{
	private class EChildType
	{
		public const int QualitySprite = 0;

		public const int ItemTexture = 1;

		public const int BottomText = 2;

		public const int BgSprite = 3;

		public const int TopAdditionItem = 4;

		public const int BottomAdditionItem = 5;

		public const int ExtendToggle = 6;

		public const int UnderTextAdditionItem = 7;

		public const int SkinQualitySprite = 8;

		public const int AniLoop = 9;

		public const int ItemSprite = 10;

		public const int PhantomStackFlag = 11;
	}

	private const int TRIAL_ROLE_ID = 10000;

	private int TextureItemConfigId;

	private int QualityItemConfigId;

	private string CurrentBgResourceId = "";

	private Action<MediumItemGridButtonCallback>? OnClickedReduceButtonCallback;

	private Action<MediumItemGridButtonCallback>? OnClickedEmptySlotButtonCallback;

	private Action<bool, MediumItemGrid, object>? OnReduceButtonLongActiveCallback;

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
		span[num2] = (3, typeof(UUISprite));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUISprite));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUISprite));
		num2++;
		span[num2] = (11, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override UUIItem? OnSetUnderTextAdditionItem()
	{
		return GetItem(7);
	}

	protected override UUIItem? OnSetBottomAdditionItem()
	{
		return GetItem(5);
	}

	protected override UUIItem? OnSetTopAdditionItem()
	{
		return GetItem(4);
	}

	protected override void UnBindComponentEvents()
	{
		UnBindReduceButtonCallback();
		UnBindEmptySlotButtonCallback();
		UnBindReduceLongPress();
	}

	public void Apply<T>(T parameters) where T : IMediumItemGridBase
	{
		ClearVisibleComponent();
		ClearComponentList();
		ResetPhantomStackBg();
		SetStackFlagVisible(bVisible: false);
		if (parameters.Type == EMediumItemGridType.Empty)
		{
			ApplyEmptyMediumItemGrid(parameters as EmptyItemGrid);
		}
		if (parameters.Type == EMediumItemGridType.OnlyEmpty)
		{
			ApplyOnlyEmptyMediumItemGrid(parameters as OnlyEmptyItemGrid);
		}
		if (parameters.Type == EMediumItemGridType.Prop)
		{
			ApplyPropMediumItemGrid(parameters as PropMediumItemGrid);
		}
		if (parameters.Type == EMediumItemGridType.Phantom)
		{
			ApplyPhantomMediumItemGrid(parameters as PhantomMediumItemGrid);
		}
		if (parameters.Type == EMediumItemGridType.Character)
		{
			ApplyCharacterMediumItemGrid(parameters as CharacterMediumItemGrid);
		}
		if (parameters.Type == EMediumItemGridType.ForecastCharacter)
		{
			ApplyForecastCharacterMediumItemGrid(parameters as ForecastCharacterMediumItemGrid);
		}
		if (parameters.Type == EMediumItemGridType.Kurotato)
		{
			ApplyKurotatoWeaponMediumItemGrid(parameters as KurotatoMediumItemGrid);
		}
		RefreshComponentVisible();
		RefreshComponentHierarchyIndex();
	}

	private void ApplyEmptyMediumItemGrid(EmptyItemGrid parameters)
	{
		Data = parameters.Data;
		SetEmptySlotVisible(isVisible: true);
		SetTexture(null);
		SetQuality(null);
		SetBgVisible(bVisible: false);
		SetBottomTextVisible(bVisible: false);
		SetExtendToggleEnable(bEnable: true);
		ApplyEmptyDisplay(parameters);
	}

	private void ApplyOnlyEmptyMediumItemGrid(OnlyEmptyItemGrid parameters)
	{
		Data = parameters.Data;
		SetTexture(null);
		SetQuality(null);
		SetBgVisible(bVisible: false);
		SetBottomTextVisible(bVisible: false);
		SetExtendToggleEnable(bEnable: true);
		SetBottomTextVisible(bVisible: false);
		SetOnlyEmptyVisible(isVisible: true, parameters);
	}

	private void ApplyPropMediumItemGrid(PropMediumItemGrid parameters)
	{
		int? starLevel = parameters.StarLevel;
		bool? isNewVisible = parameters.IsNewVisible;
		EMediumItemGridBuffType? buffIconType = parameters.BuffIconType;
		bool? isRedDotVisible = parameters.IsRedDotVisible;
		bool? isLockVisible = parameters.IsLockVisible;
		bool? isDeprecate = parameters.IsDeprecate;
		int? level = parameters.Level;
		bool? isLevelInfinite = parameters.IsLevelInfinite;
		bool? isLevelTextUseChangeColor = parameters.IsLevelTextUseChangeColor;
		float? coolDown = parameters.CoolDown;
		float? totalCoolDown = parameters.TotalCoolDown;
		bool? isProhibit = parameters.IsProhibit;
		bool? isProhibitB = parameters.IsProhibitB;
		LongPressButton reduceButtonInfo = parameters.ReduceButtonInfo;
		bool? isGreenSelected = parameters.IsGreenSelected;
		bool? isWarning = parameters.IsWarning;
		bool? isCheckTick = parameters.IsCheckTick;
		bool? isTimeFlagVisible = parameters.IsTimeFlagVisible;
		long endTime = parameters.EndTime;
		bool? isReceivedFlagVisible = parameters.IsReceivedFlagVisible;
		RoleHeadInfo roleHeadInfo = parameters.RoleHeadInfo;
		int? sortIndex = parameters.SortIndex;
		bool? isDisable = parameters.IsDisable;
		bool? isMainVisionVisible = parameters.IsMainVisionVisible;
		int? visionFetterGroupId = parameters.VisionFetterGroupId;
		VisionRoleHeadInfo visionRoleHeadInfo = parameters.VisionRoleHeadInfo;
		DangoRoleHeadInfo dangoRoleHeadInfo = parameters.DangoRoleHeadInfo;
		MediumItemGridComposeTag composeIconTag = parameters.ComposeIconTag;
		bool? changeAble = parameters.ChangeAble;
		bool? isUpGrade = parameters.IsUpGrade;
		string[] tagPathList = parameters.TagPathList;
		string subIconPath = parameters.SubIconPath;
		string rightTopValue = parameters.RightTopValue;
		bool value = InventoryConfig.Instance.GetItemDataTypeByConfigId(parameters.ItemConfigId) == InventoryDefine.EItemDataType.PhantomItem;
		bool? isBranchUpgrade = parameters.IsBranchUpgrade;
		bool? isRecommendVisible = parameters.IsRecommendVisible;
		MediumWarningPanelInfo warningPanelInfo = parameters.WarningPanelInfo;
		SetStartLevel(starLevel);
		SetBuffSprite(buffIconType);
		SetLevelAndLock(level, isLockVisible, isLevelTextUseChangeColor, value, isDeprecate, isLevelInfinite);
		SetRecommendVisible(isRecommendVisible);
		SetItemPrice(parameters.ItemPrice);
		SetCoolDown(coolDown, totalCoolDown);
		SetIsProhibit(isProhibit);
		SetIsProhibitB(isProhibitB);
		SetReduceButton(reduceButtonInfo);
		SetGreenSelected(isGreenSelected);
		SetWarningIcon(isWarning);
		SetCheckTickVisible(isCheckTick);
		SetTimeFlagVisible(isTimeFlagVisible);
		SetEndTimeCountDown(endTime);
		SetReceivedFlagVisible(isReceivedFlagVisible);
		SetRoleHead(roleHeadInfo);
		SetSortIndex(sortIndex);
		SetIsDisable(isDisable);
		SetRogueFinish(parameters.IsRogueFinish);
		SetIsMainVision(isMainVisionVisible);
		SetBanVisible(parameters.IsBanVisible);
		if (parameters.IsNewOverRedDot != true)
		{
			SetRedDotVisible(isRedDotVisible);
			SetNewVisible(isRedDotVisible != true && isNewVisible == true);
		}
		else
		{
			SetNewVisible(isNewVisible == true);
			SetRedDotVisible(isNewVisible != true && isRedDotVisible == true);
		}
		SetVisionFetterGroup(visionFetterGroupId);
		SetVisionRoleHead(visionRoleHeadInfo);
		SetComposeIcon(composeIconTag);
		SetComposeChangeAble(changeAble);
		SetDangoRoleHead(dangoRoleHeadInfo);
		SetUpGradeVisible(isUpGrade);
		SetTagsInfo(tagPathList);
		SetSubIconPath(subIconPath);
		SetRightTopValueInfo(rightTopValue);
		SetIsBranchUpgrade(isBranchUpgrade);
		SetWarningPanelInfo(warningPanelInfo);
		SetRoundCount(parameters.RoundCount);
		ApplyPropBaseDisplay(parameters);
		SetPhantomStackDisplay(parameters.StackDisplayInfo);
	}

	private void ApplyPhantomMediumItemGrid(PhantomMediumItemGrid parameters)
	{
		int? starLevel = parameters.StarLevel;
		bool? isMainVisionVisible = parameters.IsMainVisionVisible;
		RoleHeadInfo roleHeadInfo = parameters.RoleHeadInfo;
		bool? isNewVisible = parameters.IsNewVisible;
		bool? isLockVisible = parameters.IsLockVisible;
		bool? isDeprecate = parameters.IsDeprecate;
		bool? isPhantomLock = parameters.IsPhantomLock;
		DevelopRewardInfo developRewardInfo = parameters.DevelopRewardInfo;
		bool? isRedDotVisible = parameters.IsRedDotVisible;
		int? level = parameters.Level;
		bool? isLevelTextUseChangeColor = parameters.IsLevelTextUseChangeColor;
		int? fetterGroupId = parameters.FetterGroupId;
		VisionRoleHeadInfo visionRoleHeadInfo = parameters.VisionRoleHeadInfo;
		EMediumItemGridPhantomSpecialSkill? specialSkill = parameters.SpecialSkill;
		int? sortNum = parameters.SortNum;
		bool? isDisable = parameters.IsDisable;
		MediumWarningPanelInfo warningPanelInfo = parameters.WarningPanelInfo;
		SetStartLevel(starLevel);
		SetRedDotVisible(isRedDotVisible);
		SetIsMainVision(isMainVisionVisible);
		SetRoleHead(roleHeadInfo);
		SetLevelAndLock(level, isLockVisible, isLevelTextUseChangeColor, true, isDeprecate);
		SetRoleTowerEnemyLevel(parameters.RoleTowerEnemyLevel);
		SetRoleTowerElement(parameters.RoleTowerElementId);
		SetIsPhantomLock(isPhantomLock);
		SetDevelopRewardInfo(developRewardInfo);
		SetNewVisible(isNewVisible == true);
		SetVisionFetterGroup(fetterGroupId);
		SetVisionRoleHead(visionRoleHeadInfo);
		SetPhantomIsSpecialSkill(specialSkill);
		SetPhantomSortNum(sortNum);
		SetIsDisable(isDisable);
		SetWarningPanelInfo(warningPanelInfo);
		ApplyPhantomBaseDisplay(parameters);
		SetPhantomStackDisplay(parameters.StackDisplayInfo);
	}

	private void ApplyCharacterMediumItemGrid(CharacterMediumItemGrid parameters)
	{
		SetFrameEffectVisible(parameters.FrameEffect);
		SetElement(parameters.ElementId);
		SetSortIndex(parameters.Index, parameters.HighlightIndex == true);
		SetTeamIcon(parameters.IsInTeam);
		SetRecommendVisible(parameters.IsRecommendVisible);
		SetUnRecommendVisible(parameters.IsUnRecommendVisible);
		SetIsDisable(parameters.IsDisable);
		MediumRoleRightBottomTag roleRightBottomTagVisible = null;
		if (parameters.IsRecommendBottomVisible == true || parameters.IsTrialBottomVisible == true)
		{
			roleRightBottomTagVisible = new MediumRoleRightBottomTag
			{
				IsTrialRole = (parameters.IsTrialBottomVisible == true),
				IsRecommendRole = (parameters.IsRecommendBottomVisible == true)
			};
		}
		SetRoleRightBottomTagVisible(roleRightBottomTagVisible);
		if (parameters.UseRoleItemAddtion)
		{
			bool flag = parameters.IsTrialRoleVisible == true || parameters.ShowCostData != null;
			SetRoleItemAddtion(flag ? new RoleItemAddtionData
			{
				IsTrial = (parameters.IsTrialRoleVisible == true),
				CostData = parameters.ShowCostData
			} : null);
		}
		else
		{
			MediumTrialRoleRightBottomTag trialRoleRightBottomTagVisible = null;
			if (parameters.IsTrialRoleVisible == true)
			{
				trialRoleRightBottomTagVisible = new MediumTrialRoleRightBottomTag
				{
					IsTrialRole = (parameters.IsTrialRoleVisible == true),
					TrialRoleId = parameters.ItemConfigId.GetValueOrDefault()
				};
			}
			SetTrialRoleRightBottomTagVisible(trialRoleRightBottomTagVisible);
		}
		SetLevelAndLock(parameters.Level, parameters.IsShowLock, parameters.IsLevelTextUseChangeColor);
		SetNewVisible(parameters.IsNewVisible == true);
		if (!parameters.UseRoleItemAddtion)
		{
			SetRoleCost(parameters.ShowCostData);
		}
		SetHalfAreaInfo(parameters.HalfAreaInfo);
		SetWeeklyRogueTag(parameters.IsShowWeeklyRogueTag);
		SetLevelAndStar(parameters.LvAndStar);
		SetRoleDevTag(parameters.RoleDevTag);
		SetRoleDevelopTagMark(parameters.IsRoleDevelopTagMark);
		SetAddLevel(parameters.AddLevel);
		SetRoleSkillBranch(parameters.SkillBranchIndex, parameters.ItemConfigId, parameters.IsTrialRoleVisible);
		SetArchiveIcon(parameters.IsShowArchive);
		SetLeftUpperIcon(parameters.LeftUpperIconPath);
		ApplyCharacterBaseDisplay(parameters);
	}

	private void ApplyForecastCharacterMediumItemGrid(ForecastCharacterMediumItemGrid parameters)
	{
		ApplyForecastCharacterBaseDisplay(parameters);
	}

	private void ApplyKurotatoWeaponMediumItemGrid(KurotatoMediumItemGrid param)
	{
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		UUITexture texture = GetTexture(1);
		if (texture != null)
		{
			((UUIItem)texture).SetUIActive(true);
		}
		if (param.CardType == EKurotatoCardType.Weapon)
		{
			KurotatoWeaponGroup value = KurotatoConfig.Instance.GetWeaponGroupConfigByWeaponId(param.Id).Value;
			string icon = value.Icon;
			SetTextureByPath(icon, texture);
			SetBottomTextId(param.BottomTextId, param.BottomTextParameter);
			SetBottomText(param.BottomText);
			SetSkinQuality(null);
		}
		else
		{
			KurotatoItem value2 = KurotatoConfig.Instance.GetItemConfigByItemId(param.Id).Value;
			string icon2 = value2.Icon;
			SetTextureByPath(icon2, texture);
			SetBottomTextId(param.BottomTextId, param.BottomTextParameter);
			SetBottomText(param.BottomText);
			SetSkinQuality(null);
			SetRightTopValueInfo(param.RightTopValue);
		}
		SetNewVisible(param.IsNewVisible);
		SetIsDisable(param.IsDisable);
		SetLevelAndLock(null, param.IsDisable);
		SetKurotatoItemQuality(param);
		SetBottomTextVisible(bVisible: true);
		SetBgVisible(bVisible: true);
		SetExtendToggleEnable(bEnable: true);
	}

	private void SetKurotatoItemQuality(KurotatoMediumItemGrid param)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		int id = param.Id;
		UUISprite sprite = GetSprite(0);
		if (QualityItemConfigId == id)
		{
			((UUIItem)sprite).SetUIActive(true);
			return;
		}
		Nullable qualityByQuality = KurotatoConfig.Instance.GetQualityByQuality(param.QualityId.Value);
		KurotatoQuality value = qualityByQuality.Value;
		SetSpriteByPath(value.MediumItemGridQualitySpritePath, sprite, setSize: true);
		((UUIItem)sprite).SetUIActive(true);
		QualityItemConfigId = id;
	}

	public void SetWeeklyRogueTag(bool? isShowWeeklyRogueTag)
	{
		RefreshComponent(typeof(MediumItemGridWeeklyRogueTagComponent), isShowWeeklyRogueTag == true, isShowWeeklyRogueTag);
	}

	public void SetRogueFinish(bool? isRogueFinish)
	{
		RefreshComponent(typeof(MediumItemGridRogueFinishComponent), isRogueFinish == true, isRogueFinish);
	}

	public void SetGreenSelected(bool? isShowSelect)
	{
		RefreshComponent(typeof(MediumItemGridVisionGreenSelectComponent), isShowSelect == true, isShowSelect);
	}

	public void SetWarningIcon(bool? isShowSelect)
	{
		RefreshComponent(typeof(MediumItemGridVisionWarningComponent), isShowSelect, isShowSelect);
	}

	public void SetDangoRoleHead(DangoRoleHeadInfo? roleHeadInfo)
	{
		ItemGridComponent itemGridComponent = RefreshComponent(typeof(MediumItemGridDangoRoleHeadComponent), roleHeadInfo != null && roleHeadInfo.DangoConfigId > 0, roleHeadInfo);
		if (itemGridComponent != null)
		{
			SetComponentVisible(itemGridComponent, roleHeadInfo != null && roleHeadInfo.DangoConfigId > 0);
		}
	}

	public void SetDangoPluginIcon(IDangoPluginIconInfo? dangoPluginIconInfo)
	{
		RefreshComponent(typeof(MediumItemGridDangoPluginIconComponent), true, dangoPluginIconInfo);
	}

	public void SetBuffSprite(EMediumItemGridBuffType? buffIconType)
	{
		RefreshComponent(typeof(MediumItemGridBuffIconComponent), buffIconType.HasValue && buffIconType != EMediumItemGridBuffType.None, buffIconType);
	}

	public void SetIsPhantomLock(bool? isPhantomLock)
	{
		RefreshComponent(typeof(MediumItemGridPhantomLockComponent), isPhantomLock == true, isPhantomLock);
	}

	public void SetLevelAndLock(int? level, bool? isLockVisible, bool? isLevelUseChangeColor = null, bool? isUseVision = null, bool? isDeprecate = null, bool? isLevelInfinite = null)
	{
		MediumLevelAndLock mediumLevelAndLock = new MediumLevelAndLock
		{
			Level = level,
			IsLevelInfinite = isLevelInfinite,
			IsLockVisible = isLockVisible,
			IsLevelUseChangeColor = isLevelUseChangeColor,
			IsUseVision = isUseVision,
			IsDeprecate = isDeprecate
		};
		RefreshComponent(typeof(MediumItemGridLevelAndLockComponent), level.HasValue || isLockVisible == true || isLevelInfinite == true, mediumLevelAndLock);
	}

	public void SetLevelAndStar(IMediumLevelAndStar? data)
	{
		RefreshComponent(typeof(MediumItemGridLvAndStarComponent), (data != null && data.Level.HasValue) || (data?.Star.HasValue ?? false), data);
	}

	public void SetItemPrice(IMediumItemPrice? data)
	{
		RefreshComponent(typeof(MediumItemGridItemPriceComponent), data != null, data);
	}

	public void SetFrameEffectVisible(bool? bVisible)
	{
		RefreshComponent(typeof(MediumItemGridFrameEffectComponent), bVisible == true, bVisible);
	}

	public void SetRedDotVisible(bool? isRedDotVisible)
	{
		RefreshComponent(typeof(MediumItemGridRedDotComponent), isRedDotVisible == true, isRedDotVisible);
	}

	public void SetNewVisible(bool? isNewVisible)
	{
		RefreshComponent(typeof(MediumItemGridNewFlagComponent), isNewVisible == true, isNewVisible);
	}

	public void SetStartLevel(int? startLevel)
	{
	}

	public void SetRoleHead(RoleHeadInfo? roleHeadInfo)
	{
		RefreshComponent(typeof(MediumItemGridRoleHeadComponent), roleHeadInfo != null && roleHeadInfo.RoleConfigId > 0, roleHeadInfo);
	}

	public void SetVisionRoleHead(VisionRoleHeadInfo? roleHeadInfo)
	{
		bool flag = roleHeadInfo != null && roleHeadInfo.RoleConfigId > 0;
		bool flag2 = flag && RoleModel.Instance.IsMainRole(roleHeadInfo.RoleConfigId.Value);
		RefreshComponent(typeof(MediumItemGridVisionRoleHeadComponent), flag && !flag2, flag2 ? null : roleHeadInfo);
		RefreshComponent(typeof(MediumItemGridVisionMainRoleHeadComponent), flag & flag2, flag2 ? roleHeadInfo : null);
	}

	public void SetPhantomIsSpecialSkill(EMediumItemGridPhantomSpecialSkill? specialSkill)
	{
		bool value = specialSkill.HasValue && specialSkill != EMediumItemGridPhantomSpecialSkill.Hide;
		RefreshComponent(typeof(MediumItemGridPhantomSpecialSkillComponent), value, specialSkill);
	}

	public void SetPhantomSortNum(int? sortNum)
	{
		bool value = sortNum.HasValue && sortNum > 0;
		RefreshComponent(typeof(MediumItemGridPhantomSortNumComponent), value, sortNum);
	}

	public void SetPhantomStackDisplay(PhantomStackDisplay? stackDisplay)
	{
		if (stackDisplay == null)
		{
			ResetPhantomStackBg();
			SetStackFlagVisible(bVisible: false);
			return;
		}
		bool flag = !stackDisplay.CanStack && !stackDisplay.AlwaysShowSelected;
		SetBgByResourceId(flag ? "SP_QualityFrmAEcho" : "SP_QualityFrmA");
		SetStackFlagVisible(!flag);
		if (!flag)
		{
			string stackBottomText = PhantomStackUtil.GetStackBottomText(stackDisplay.StackCount, stackDisplay.SelectedCount, stackDisplay.AlwaysShowSelected);
			SetBottomTextVisible(bVisible: true);
			SetBottomText(stackBottomText);
		}
	}

	private void ResetPhantomStackBg()
	{
		if (CurrentBgResourceId == "SP_QualityFrmAEcho")
		{
			SetBgByResourceId("SP_QualityFrmA");
		}
	}

	private void SetBgByResourceId(string resourceId)
	{
		if (CurrentBgResourceId == resourceId)
		{
			return;
		}
		UUISprite sprite = GetSprite(3);
		if (sprite != null)
		{
			string resourcePath = UiResourceConfig.Instance.GetResourcePath(resourceId);
			if (!StringUtils.IsEmpty(resourcePath))
			{
				SetSpriteByPath(resourcePath, sprite, setSize: false);
				CurrentBgResourceId = resourceId;
			}
		}
	}

	private void SetStackFlagVisible(bool bVisible)
	{
		UUIItem? item = GetItem(11);
		if (item != null)
		{
			item.SetUIActive(bVisible);
		}
	}

	public void SetComposeIcon(MediumItemGridComposeTag? composeTag)
	{
		RefreshComponent(typeof(global::MediumItemGridComposeTag), composeTag != null, composeTag);
	}

	public void SetComposeChangeAble(bool? isChangeAble)
	{
		RefreshComponent(typeof(MediumItemGridChangeAbleComponent), isChangeAble == true, isChangeAble);
	}

	public void SetVisionSlotState(EMediumItemGridVisionSlotState[]? visionSlotStateList)
	{
		RefreshComponent(typeof(MediumItemGridVisionSlotComponent), visionSlotStateList != null && visionSlotStateList.Length != 0, visionSlotStateList);
	}

	public void SetDevelopRewardInfo(DevelopRewardInfo? developRewardInfo)
	{
		RefreshComponent(typeof(MediumItemGridDevelopRewardComponent), developRewardInfo != null, developRewardInfo);
	}

	public void SetIsMainVision(bool? isMainVisionVisible)
	{
		RefreshComponent(typeof(MediumItemGridMainVisionComponent), isMainVisionVisible == true, isMainVisionVisible);
	}

	public void SetCoolDown(float? coolDown, float? totalCdTime)
	{
		MediumItemGridCoolDownComponentParams mediumItemGridCoolDownComponentParams = new MediumItemGridCoolDownComponentParams
		{
			CoolDown = coolDown,
			TotalCdTime = totalCdTime
		};
		RefreshComponent(typeof(MediumItemGridCoolDownComponent), coolDown.HasValue && coolDown > 0f, mediumItemGridCoolDownComponentParams);
	}

	public void SetIsProhibit(bool? isProhibit)
	{
		RefreshComponent(typeof(MediumItemGridProhibitComponent), isProhibit == true, isProhibit);
	}

	public void SetIsProhibitB(bool? isProhibitB)
	{
		RefreshComponent(typeof(MediumItemGridProhibitBComponent), isProhibitB, isProhibitB);
	}

	public void SetBanVisible(bool? isBanVisible)
	{
		RefreshComponent(typeof(MediumItemGridBanComponent), isBanVisible == true, isBanVisible);
	}

	public void SetReduceButton(LongPressButton? reduceButtonInfo)
	{
		bool? flag = reduceButtonInfo?.IsVisible;
		if (RefreshComponent(typeof(MediumItemGridReduceButtonComponent), flag == true, reduceButtonInfo) is MediumItemGridReduceButtonComponent mediumItemGridReduceButtonComponent)
		{
			if (flag == true)
			{
				mediumItemGridReduceButtonComponent.BindReduceButtonCallback(OnClickedReduceButton);
				mediumItemGridReduceButtonComponent.BindLongPressCallback(OnReduceButtonLongPressActive);
			}
			else
			{
				mediumItemGridReduceButtonComponent.UnBindReduceButtonCallback();
				mediumItemGridReduceButtonComponent.UnBindLongPressCallback();
			}
		}
	}

	public void SetRoundCount(int? round)
	{
		RefreshComponent(typeof(MediumItemGridRoundCountComponent), round.HasValue, round);
	}

	public void SetWarningPanelInfo(MediumWarningPanelInfo? info = null)
	{
		RefreshComponent(typeof(MediumItemGridWarningPanelComponent), info != null, info);
	}

	public void SetSortIndex(int? sortIndex, bool highlight = false)
	{
		if (highlight)
		{
			RefreshComponent(typeof(MediumItemGridSortHighlightIndexComponent), sortIndex.HasValue, sortIndex);
		}
		else
		{
			RefreshComponent(typeof(MediumItemGridSortIndexComponent), sortIndex.HasValue, sortIndex);
		}
	}

	public void SetTeamIcon(bool? isInTeam)
	{
		RefreshComponent(typeof(MediumItemGridTeamIconComponent), isInTeam.HasValue, isInTeam);
	}

	public void BindReduceLongPress(Action<bool, MediumItemGrid, object> callback)
	{
		OnReduceButtonLongActiveCallback = callback;
	}

	public void UnBindReduceLongPress()
	{
		OnReduceButtonLongActiveCallback = null;
	}

	private void OnReduceButtonLongPressActive(bool isShortPress)
	{
		if (OnReduceButtonLongActiveCallback != null)
		{
			OnReduceButtonLongActiveCallback(isShortPress, this, Data);
		}
	}

	private void OnClickedReduceButton()
	{
		if (OnClickedReduceButtonCallback != null)
		{
			MediumItemGridButtonCallback obj = new MediumItemGridButtonCallback
			{
				MediumItemGrid = this,
				Data = Data
			};
			OnClickedReduceButtonCallback(obj);
		}
	}

	public void SetCheckTickVisible(bool? isCheckTick)
	{
		MediumItemGridCheckTickComponentParams mediumItemGridCheckTickComponentParams = new MediumItemGridCheckTickComponentParams
		{
			IsCheckTick = isCheckTick
		};
		RefreshComponent(typeof(MediumItemGridCheckTickComponent), isCheckTick == true, mediumItemGridCheckTickComponentParams);
	}

	public void SetCheckTickPerformance(bool? isCheckTick, string? hexColor, float? alpha, string? tickHexColor)
	{
		MediumItemGridCheckTickComponentParams mediumItemGridCheckTickComponentParams = new MediumItemGridCheckTickComponentParams
		{
			IsCheckTick = isCheckTick,
			HexColor = hexColor,
			Alpha = alpha,
			TickHexColor = tickHexColor
		};
		RefreshComponent(typeof(MediumItemGridCheckTickComponent), isCheckTick == true, mediumItemGridCheckTickComponentParams);
	}

	public void SetTimeFlagVisible(bool? isTimeFlagVisible)
	{
		RefreshComponent(typeof(MediumItemGridTimeFlagComponent), isTimeFlagVisible == true, isTimeFlagVisible);
	}

	public void SetEndTimeCountDown(long endTime)
	{
		RefreshComponent(typeof(MediumItemGridCountDownComponent), endTime > 0, endTime);
	}

	public void SetReceivedFlagVisible(bool? isReceivedFlagVisible)
	{
		RefreshComponent(typeof(MediumItemGridReceivedComponent), isReceivedFlagVisible == true, isReceivedFlagVisible);
	}

	public void SetEmptySlotVisible(bool isVisible)
	{
		if (RefreshComponent(typeof(MediumItemGridEmptySlotComponent), isVisible, isVisible) is MediumItemGridEmptySlotComponent mediumItemGridEmptySlotComponent)
		{
			if (isVisible)
			{
				mediumItemGridEmptySlotComponent.BindEmptySlotButtonCallback(OnClickedEmptySlotButton);
			}
			else
			{
				mediumItemGridEmptySlotComponent.UnBindEmptySlotButtonCallback();
			}
		}
	}

	public void SetOnlyEmptyVisible(bool isVisible, OnlyEmptyItemGrid? parameters)
	{
		if (RefreshComponent(typeof(MediumItemGridEmptyComponent), isVisible, isVisible) is MediumItemGridEmptyComponent mediumItemGridEmptyComponent)
		{
			mediumItemGridEmptyComponent.OnClickedCallback = parameters?.OnClickedCallback;
			mediumItemGridEmptyComponent.SetClickable(parameters?.IsClickable.GetValueOrDefault() ?? false);
		}
	}

	private void SetBgVisible(bool bVisible)
	{
		UUISprite? sprite = GetSprite(3);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(bVisible);
		}
	}

	private void OnClickedEmptySlotButton()
	{
		if (OnClickedEmptySlotButtonCallback != null)
		{
			MediumItemGridButtonCallback obj = new MediumItemGridButtonCallback
			{
				MediumItemGrid = this,
				Data = Data
			};
			OnClickedEmptySlotButtonCallback(obj);
		}
	}

	public void SetElement(int? elementId)
	{
		RefreshComponent(typeof(MediumItemGridElementComponent), elementId.HasValue, elementId);
	}

	public void SetRecommendVisible(bool? isRecommendVisible)
	{
		RefreshComponent(typeof(MediumItemGridRecommendComponent), isRecommendVisible == true, isRecommendVisible);
	}

	public void SetUnRecommendVisible(bool? isUnRecommendVisible)
	{
		RefreshComponent(typeof(MediumItemGridUnRecommendComponent), isUnRecommendVisible == true, isUnRecommendVisible);
	}

	public void SetIsDisable(bool? isRoleDisable)
	{
		RefreshComponent(typeof(MediumItemGridDisableComponent), isRoleDisable == true, isRoleDisable);
	}

	public void SetVisionFetterGroup(int? fetterGroupId)
	{
		RefreshComponent(typeof(MediumItemGridVisionFetterComponent), fetterGroupId.HasValue && fetterGroupId > 0, fetterGroupId);
	}

	public bool IsDisable()
	{
		return GetItemGridComponent(typeof(MediumItemGridDisableComponent))?.GetActive() ?? false;
	}

	public void SetTrialRoleVisible(bool? isTrialRoleVisible)
	{
		RefreshComponent(typeof(MediumItemGridTimeFlagComponent), isTrialRoleVisible == true, isTrialRoleVisible);
	}

	public void SetRoleRightBottomTagVisible(MediumRoleRightBottomTag? roleRightBottomTag)
	{
		RefreshComponent(typeof(MediumItemGridRoleRightBottomTag), roleRightBottomTag != null, roleRightBottomTag);
	}

	public void SetTrialRoleRightBottomTagVisible(MediumTrialRoleRightBottomTag? trialRoleRightBottomTag)
	{
		RefreshComponent(typeof(MediumItemGridTrialRoleRightBottomTag), trialRoleRightBottomTag != null, trialRoleRightBottomTag);
	}

	public void SetIconSprite(string? iconSpritePath)
	{
		UUISprite sprite = GetSprite(10);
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

	public void SetSkinIcon(int? itemConfigId)
	{
		if (itemConfigId.HasValue)
		{
			RefreshComponent(typeof(MediumItemGridSkinComponent), true, itemConfigId);
		}
	}

	private void SetIconTexture(string? iconPath)
	{
		UUITexture texture = GetTexture(1);
		if (texture != null)
		{
			if (string.IsNullOrEmpty(iconPath))
			{
				((UUIItem)texture).SetUIActive(false);
				return;
			}
			((UUIItem)texture).SetUIActive(true);
			SetTextureByPath(iconPath, texture);
		}
	}

	public void ApplyEmptyDisplay(EmptyItemGrid parameters)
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

	public void ApplyPropBaseDisplay(PropMediumItemGrid parameters)
	{
		int? itemConfigId = parameters.ItemConfigId;
		string bottomTextId = parameters.BottomTextId;
		string bottomText = parameters.BottomText;
		object[] bottomTextParameter = parameters.BottomTextParameter;
		string spriteIconPath = parameters.SpriteIconPath;
		Data = parameters.Data;
		UUITexture texture = GetTexture(1);
		InventoryDefine.EItemDataType? eItemDataType = InventoryConfig.Instance?.GetItemDataTypeByConfigId(parameters.ItemConfigId);
		if (parameters.IsIconHide == true)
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
			SetDangoItemTexture(itemConfigId);
		}
		else if (eItemDataType == InventoryDefine.EItemDataType.MotorStickerItem)
		{
			SetMotorStickerTexture(itemConfigId.Value);
		}
		else
		{
			SetTexture(itemConfigId);
		}
		if (eItemDataType == InventoryDefine.EItemDataType.WeaponSkinItem || eItemDataType == InventoryDefine.EItemDataType.OrnamentItem)
		{
			SetSkinIcon(itemConfigId);
		}
		SetIconSprite(spriteIconPath);
		SetItemQuality(parameters);
		bool flag = !StringUtils.IsEmpty(bottomTextId) || !StringUtils.IsEmpty(bottomText);
		SetBottomTextVisible(flag);
		if (flag)
		{
			SetBottomTextId(bottomTextId, bottomTextParameter);
			SetBottomText(bottomText);
		}
		SetExtendToggleEnable(bEnable: true);
		SetBgVisible(bVisible: true);
	}

	public void ApplyPhantomBaseDisplay(PhantomMediumItemGrid parameters)
	{
		int? itemConfigId = parameters.ItemConfigId;
		string bottomTextId = parameters.BottomTextId;
		string bottomText = parameters.BottomText;
		object[] bottomTextParameter = parameters.BottomTextParameter;
		int? monsterId = parameters.MonsterId;
		Data = parameters.Data;
		if (monsterId.HasValue)
		{
			SetMonsterTexture(monsterId);
		}
		else
		{
			SetTexture(itemConfigId);
		}
		SetNormalItemQualityInternal(parameters.IsQualityHidden, parameters.QualityId, parameters.ItemConfigId, parameters.QualityIcon, parameters.QualityType);
		bool flag = !StringUtils.IsEmpty(bottomTextId) || !StringUtils.IsEmpty(bottomText);
		SetBottomTextVisible(flag);
		if (flag)
		{
			SetBottomTextId(bottomTextId, bottomTextParameter);
			SetBottomText(bottomText);
		}
		SetExtendToggleEnable(bEnable: true);
		SetBgVisible(bVisible: true);
	}

	public void ApplyCharacterBaseDisplay(CharacterMediumItemGrid parameters)
	{
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		int? num = parameters.ItemConfigId;
		string bottomTextId = parameters.BottomTextId;
		string bottomText = parameters.BottomText;
		object[] bottomTextParameter = parameters.BottomTextParameter;
		int skinId = parameters.SkinId;
		Data = parameters.Data;
		UUITexture texture = GetTexture(1);
		if (num > 10000)
		{
			TrialRoleInfo value = RoleConfig.Instance.GetTrialRoleConfig(num.Value).Value;
			num = value.ParentId;
		}
		RoleSkin value2 = SkinConfig.Instance.GetRoleSkinConfig(skinId).Value;
		string roleHeadIconLarge = value2.RoleHeadIconLarge;
		SetRoleSkinIcon(roleHeadIconLarge, texture, skinId);
		if (texture != null)
		{
			((UUIItem)texture).SetUIActive(true);
		}
		SetNormalItemQualityInternal(parameters.IsQualityHidden, parameters.QualityId, num, parameters.QualityIcon, parameters.QualityType);
		bool flag = !StringUtils.IsEmpty(bottomTextId) || !StringUtils.IsEmpty(bottomText);
		SetBottomTextVisible(flag);
		if (flag)
		{
			SetBottomTextId(bottomTextId, bottomTextParameter);
			SetBottomText(bottomText);
		}
		SetExtendToggleEnable(bEnable: true);
		SetBgVisible(bVisible: true);
	}

	public void ApplyForecastCharacterBaseDisplay(ForecastCharacterMediumItemGrid parameters)
	{
		Data = parameters.Data;
		RoleDisplayModelBase roleDisplayModelBase = parameters.Data as RoleDisplayModelBase;
		SetIconTexture(parameters.IconPath);
		SetElement(roleDisplayModelBase?.ElementId);
		SetBottomText(parameters.BottomText);
		bool flag = !StringUtils.IsEmpty(parameters.BottomTextId) || !StringUtils.IsEmpty(parameters.BottomText);
		SetBottomTextVisible(flag);
		if (flag)
		{
			SetBottomTextId(parameters.BottomTextId, parameters.BottomTextParameter);
			SetBottomText(parameters.BottomText);
		}
		SetRoleDevTag(parameters.RoleDevTag);
		SetExtendToggleEnable(bEnable: true);
		SetBgVisible(bVisible: true);
	}

	private void SetTexture(int? itemConfigId)
	{
		UUITexture texture = GetTexture(1);
		if (texture == null)
		{
			Log.Instance.Error((ELogModule)106, (ELogAuthor)64, $"{GetType().Name}:GetTexture with {1} return null UUITexture!", default(ReadOnlySpan<(string, object)>));
		}
		else if (!itemConfigId.HasValue)
		{
			((UUIItem)texture).SetUIActive(false);
		}
		else if (TextureItemConfigId == itemConfigId)
		{
			((UUIItem)texture).SetUIActive(true);
		}
		else
		{
			TextureItemConfigId = itemConfigId.Value;
			SetItemIcon(texture, itemConfigId.Value);
			((UUIItem)texture).SetUIActive(true);
		}
	}

	private void SetDangoItemTexture(int? itemId)
	{
		DangoPluginIconInfo dangoPluginIcon = new DangoPluginIconInfo
		{
			PluginItemId = itemId.GetValueOrDefault()
		};
		SetDangoPluginIcon(dangoPluginIcon);
		UUITexture? texture = GetTexture(1);
		if (texture != null)
		{
			((UUIItem)texture).SetUIActive(false);
		}
	}

	private void SetMonsterTexture(int? monsterId)
	{
		UUITexture texture = GetTexture(1);
		if (!monsterId.HasValue)
		{
			if (texture != null)
			{
				((UUIItem)texture).SetUIActive(false);
			}
			return;
		}
		string monsterIcon = MonsterInfoConfig.Instance.GetMonsterIcon(monsterId.Value);
		SetTextureByPath(monsterIcon, texture);
		if (texture != null)
		{
			((UUIItem)texture).SetUIActive(true);
		}
	}

	private void SetQuality(int? itemConfigId)
	{
		UUISprite sprite = GetSprite(0);
		if (!itemConfigId.HasValue)
		{
			if (sprite != null)
			{
				((UUIItem)sprite).SetUIActive(false);
			}
			return;
		}
		if (QualityItemConfigId == itemConfigId)
		{
			if (sprite != null)
			{
				((UUIItem)sprite).SetUIActive(true);
			}
			return;
		}
		SetItemQualityIcon(sprite, itemConfigId.Value, null, (EQualityIconType)3);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(true);
		}
		QualityItemConfigId = itemConfigId.Value;
	}

	private void SetDangoAbyssItemQuality(int? itemConfigId)
	{
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		UUISprite sprite = GetSprite(0);
		if (!itemConfigId.HasValue)
		{
			if (sprite != null)
			{
				((UUIItem)sprite).SetUIActive(false);
			}
			return;
		}
		if (QualityItemConfigId == itemConfigId)
		{
			if (sprite != null)
			{
				((UUIItem)sprite).SetUIActive(true);
			}
			return;
		}
		AbyssQuality value = DangoAbyssConfig.Instance.GetAbyssQualityByPluginItemId(itemConfigId.Value).Value;
		SetSpriteByPath(value.MediumItemGridQualitySpritePath, sprite, setSize: true);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(true);
		}
		QualityItemConfigId = itemConfigId.Value;
	}

	private void SetQualityByResourceId(string? resourceId)
	{
		UUISprite sprite = GetSprite(0);
		if (string.IsNullOrEmpty(resourceId))
		{
			if (sprite != null)
			{
				((UUIItem)sprite).SetUIActive(false);
			}
			return;
		}
		string resourcePath = UiResourceConfig.Instance.GetResourcePath(resourceId);
		if (StringUtils.IsEmpty(resourcePath))
		{
			if (sprite != null)
			{
				((UUIItem)sprite).SetUIActive(false);
			}
			return;
		}
		SetSpriteByPath(resourcePath, sprite, setSize: true);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(true);
		}
	}

	private void SetQualityByPath(string? path)
	{
		UUISprite sprite = GetSprite(0);
		bool flag = !string.IsNullOrEmpty(path);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(flag);
		}
		if (flag)
		{
			SetSpriteByPath(path, sprite, setSize: false);
		}
	}

	public void SetSkinQuality(int? itemConfigId)
	{
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		UUISprite sprite = GetSprite(8);
		if (!itemConfigId.HasValue)
		{
			if (sprite != null)
			{
				((UUIItem)sprite).SetUIActive(false);
			}
			return;
		}
		if (QualityItemConfigId == itemConfigId)
		{
			if (sprite != null)
			{
				((UUIItem)sprite).SetUIActive(true);
			}
			return;
		}
		UUISprite? sprite2 = GetSprite(0);
		if (sprite2 != null)
		{
			((UUIItem)sprite2).SetUIActive(false);
		}
		QualityItemConfigId = itemConfigId.Value;
		ItemConfig itemConfigData = InventoryConfig.Instance.GetItemConfigData(itemConfigId.Value);
		QualityInfo value = CommonConfig.Instance.GetItemQualityById(itemConfigData.QualityId).Value;
		SetSpriteByPath(value.SkinQualityItemA, sprite, setSize: false);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(true);
		}
	}

	private void SetPinballItemQuality(MediumItemGridBase parameters)
	{
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		if (parameters == null || !parameters.ItemConfigId.HasValue)
		{
			UUISprite? sprite = GetSprite(0);
			if (sprite != null)
			{
				((UUIItem)sprite).SetUIActive(false);
			}
			return;
		}
		ItemConfig itemConfig = InventoryConfig.Instance?.GetItemConfigData(parameters.ItemConfigId.Value);
		if (itemConfig == null)
		{
			UUISprite? sprite2 = GetSprite(0);
			if (sprite2 != null)
			{
				((UUIItem)sprite2).SetUIActive(false);
			}
		}
		else
		{
			SetNormalItemQualityInternal(parameters.IsQualityHidden, parameters.QualityId ?? itemConfig.QualityId, parameters.ItemConfigId, parameters.QualityIcon, (EQualityIconType)(((Nullable)parameters.QualityType) ?? 4));
		}
	}

	private void SetItemQuality(MediumItemGridBase parameters)
	{
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		int? itemConfigId = parameters.ItemConfigId;
		bool? isQualityHidden = parameters.IsQualityHidden;
		int? qualityId = parameters.QualityId;
		string qualityIcon = parameters.QualityIcon;
		Nullable qualityType = parameters.QualityType;
		UUISprite sprite = GetSprite(0);
		if (isQualityHidden == true)
		{
			if (sprite != null)
			{
				((UUIItem)sprite).SetUIActive(false);
			}
			return;
		}
		if (!string.IsNullOrEmpty(qualityIcon))
		{
			SetQualityByPath(qualityIcon);
			QualityItemConfigId = itemConfigId.GetValueOrDefault();
			return;
		}
		if (qualityId.HasValue && qualityId > 0)
		{
			SetQualityIconById(sprite, qualityId.Value, null, (EQualityIconType)(((Nullable)qualityType) ?? 3));
			if (sprite != null)
			{
				((UUIItem)sprite).SetUIActive(true);
			}
			QualityItemConfigId = itemConfigId.GetValueOrDefault();
			return;
		}
		switch (InventoryConfig.Instance?.GetItemDataTypeByConfigId(parameters.ItemConfigId))
		{
		case InventoryDefine.EItemDataType.DangoAbyssItem:
			SetDangoAbyssItemQuality(parameters.ItemConfigId);
			break;
		case InventoryDefine.EItemDataType.WeaponSkinItem:
			SetSkinQuality(parameters.ItemConfigId);
			break;
		case InventoryDefine.EItemDataType.PinballRoleItem:
		case InventoryDefine.EItemDataType.PinballWeaponItem:
			SetPinballItemQuality(parameters);
			break;
		default:
			SetSkinQuality(null);
			SetQuality(itemConfigId);
			break;
		}
	}

	private void SetNormalItemQualityInternal(bool? isQualityHidden, int? qualityId, int? itemConfigId, string? qualityIcon, Nullable qualityType)
	{
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		UUISprite sprite = GetSprite(0);
		if (isQualityHidden == true)
		{
			if (sprite != null)
			{
				((UUIItem)sprite).SetUIActive(false);
			}
		}
		else if (!string.IsNullOrEmpty(qualityIcon))
		{
			SetQualityByPath(qualityIcon);
			QualityItemConfigId = itemConfigId.GetValueOrDefault();
		}
		else if (qualityId.HasValue && qualityId > 0)
		{
			SetQualityIconById(sprite, qualityId.Value, null, (EQualityIconType)(((Nullable)qualityType) ?? 3));
			if (sprite != null)
			{
				((UUIItem)sprite).SetUIActive(true);
			}
			QualityItemConfigId = itemConfigId.GetValueOrDefault();
		}
		else
		{
			SetQuality(itemConfigId);
		}
	}

	private void SetMotorStickerTexture(int itemId)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		UUITexture texture = GetTexture(1);
		MotorDiyConfig instance = MotorDiyConfig.Instance;
		object obj;
		if (instance == null)
		{
			obj = null;
		}
		else
		{
			Nullable motorStickerConfig = instance.GetMotorStickerConfig(itemId);
			if (!motorStickerConfig.HasValue)
			{
				obj = null;
			}
			else
			{
				MotorSticker valueOrDefault = motorStickerConfig.GetValueOrDefault();
				obj = valueOrDefault.IconMiddle;
			}
		}
		string text = (string)obj;
		if (string.IsNullOrEmpty(text))
		{
			if (texture != null)
			{
				((UUIItem)texture).SetUIActive(false);
			}
			return;
		}
		SetTextureByPath(text, texture);
		if (texture != null)
		{
			((UUIItem)texture).SetUIActive(true);
		}
	}

	public void SetCurTagIcon(bool? isShow)
	{
		RefreshComponent(typeof(MediumItemGridCurTagComponent), isShow, isShow);
	}

	public void SetBottomTextVisible(bool bVisible)
	{
		UUIText text = GetText(2);
		if ((text == null || ((UUIItem)text).IsUIActiveSelf() != bVisible) && text != null)
		{
			((UUIItem)text).SetUIActive(bVisible);
		}
	}

	public void SetBottomTextId(string? textId, params object[]? textParameter)
	{
		UUIText text = GetText(2);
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
		UUIText text2 = GetText(2);
		if (!StringUtils.IsEmpty(text) && text2 != null)
		{
			text2.SetText(text, true);
		}
	}

	public void BindReduceButtonCallback(Action<MediumItemGridButtonCallback> onClickedReduceButton, object? data = null)
	{
		OnClickedReduceButtonCallback = onClickedReduceButton;
	}

	public void UnBindReduceButtonCallback()
	{
		OnClickedReduceButtonCallback = null;
	}

	public void BindEmptySlotButtonCallback(Action<MediumItemGridButtonCallback> onClickedEmptySlotButton)
	{
		OnClickedEmptySlotButtonCallback = onClickedEmptySlotButton;
	}

	public void UnBindEmptySlotButtonCallback()
	{
		OnClickedEmptySlotButtonCallback = null;
	}

	public override UUIExtendToggle? GetItemGridExtendToggle()
	{
		return GetExtendToggle(6);
	}

	private void SetRoleCost(MediumItemGridCostComponentData? costData)
	{
		RefreshComponent(typeof(MediumItemGridCostComponent), costData != null, costData);
	}

	private void SetRoleItemAddtion(RoleItemAddtionData? data)
	{
		RefreshComponent(typeof(MediumItemGridRoleItemAddtionComponent), data != null, data);
	}

	private void SetRoleTowerEnemyLevel(int? level)
	{
		RefreshComponent(typeof(MediumItemGridRoleTowerEnemyLevelComponent), level.HasValue, level);
	}

	private void SetRoleTowerElement(int? elementId)
	{
		RefreshComponent(typeof(MediumItemGridRoleTowerElementComponent), elementId.HasValue, elementId);
	}

	public void SetBottomTextColor(string hexColor)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		UUIText? text = GetText(2);
		if (text != null)
		{
			((UUIItem)text).SetColor(FColor.FromHex(hexColor));
		}
	}

	public void SetHalfAreaInfo(HaveAreaInfo? info)
	{
		bool value = info != null;
		RefreshComponent(typeof(MediumItemGridHalfAreaComponent), value, info);
	}

	public void SetUpGradeVisible(bool? visible)
	{
		RefreshComponent(typeof(MediumItemGridUpgradeComponent), visible == true, visible);
	}

	public void SetTagsInfo(string[]? tags)
	{
		bool value = tags != null && tags.Length != 0;
		RefreshComponent(typeof(MediumItemGridTagsComponent), value, tags);
	}

	public void SetRightTopValueInfo(string? value)
	{
		bool value2 = !string.IsNullOrEmpty(value);
		RefreshComponent(typeof(MediumItemGridRightTopValueComponent), value2, value);
	}

	public void SetIsBranchUpgrade(bool? isShow)
	{
		RefreshComponent(typeof(MediumItemGridBranchUpgradeComponent), isShow == true, isShow);
	}

	public void SetSubIconPath(string? path)
	{
		RefreshComponent(typeof(MediumItemGridSubIconComponent), !string.IsNullOrEmpty(path), path);
	}

	public void SetRoleDevTag(ERoleDevelopHotRoleTag? tagType)
	{
		RefreshComponent(typeof(MediumItemGridRoleDevTagComponent), tagType.HasValue, tagType);
	}

	public void SetRoleDevelopTagMark(bool? isRoleDevelopTagMarkVisible)
	{
		RefreshComponent(typeof(MediumItemGridRoleDevelopTagMarkComponent), isRoleDevelopTagMarkVisible == true, isRoleDevelopTagMarkVisible);
	}

	public void SetRoleSkillBranch(int? index, int? itemConfigId = null, bool? isTrialRoleVisible = null)
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		int? num = index;
		if (num.HasValue && itemConfigId.HasValue && isTrialRoleVisible != true)
		{
			int num2 = itemConfigId.Value;
			if (num2 > 10000)
			{
				TrialRoleInfo value = RoleConfig.Instance.GetTrialRoleConfig(num2).Value;
				num2 = value.ParentId;
			}
			if (!RoleModel.Instance.IsHasRole(num2))
			{
				num = null;
			}
		}
		RefreshComponent(typeof(MediumItemGridRoleSkillBranchComponent), num.HasValue, num);
	}

	public void SetAddLevel(int? addLevel)
	{
		RefreshComponent(typeof(MediumItemGridAddLevelComponent), addLevel.HasValue, addLevel);
	}

	public void SetArchiveIcon(bool? isShow)
	{
		RefreshComponent(typeof(MediumItemGridArchiveComponent), isShow == true, isShow);
	}

	public void SetLeftUpperIcon(string? iconPath)
	{
		if (iconPath != null)
		{
			RefreshComponent(typeof(MediumItemGridLeftUpperIconComponent), true, iconPath);
		}
	}

	public void SetWarningTips(bool? isShow)
	{
		RefreshComponent(typeof(MediumItemGridWarningTipsComponent), isShow == true, isShow);
	}

	public void SetUpgradeArrow(bool? isShow)
	{
		RefreshComponent(typeof(MediumItemGridUpgradeArrowComponent), isShow == true, isShow);
	}

	public void SetTemplateIcon(bool? isShow)
	{
		RefreshComponent(typeof(MediumItemGridTemplateIconComponent), isShow == true, isShow);
	}
}
