using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class ActivitySubViewNewPlayerSupportActivityV2 : ActivitySubViewBase
{
	private class EComponentType
	{
		public const int TxtTitle = 0;

		public const int TxtRestTime = 1;

		public const int BtnRole = 2;

		public const int BtnGift = 3;

		public const int BtnLuckDraw = 4;

		public const int BtnEntrance2 = 5;

		public const int BtnTrial = 6;

		public const int TrialRoleStarLayout = 7;

		public const int Star = 8;

		public const int TexBg = 9;

		public const int TexRole = 10;

		public const int RoverDecoration = 11;

		public const int TxtBtnTrialName = 12;

		public const int TrialBtnRedDot = 13;
	}

	private static class ECompositeEntranceNested
	{
		public const int PnlIconNor = 1;

		public const int IconLock = 2;

		public const int TxtDescription = 3;

		public const int RedDot = 4;
	}

	private const string NewPlayerSupportV2MaleSilhouetteResourceId = "T_PrivilegeRoleRoverMale";

	private const string NewPlayerSupportV2FemaleSilhouetteResourceId = "T_PrivilegeRoleRoverFemale";

	private ActivityNewPlayerSupportActivityV2Data? ActivityData;

	private string RemainTimeText = string.Empty;

	protected override void OnSetData()
	{
		ActivityData = ActivityBaseData as ActivityNewPlayerSupportActivityV2Data;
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
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (3, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (4, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (5, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (6, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUITexture));
		num2++;
		span[num2] = (10, typeof(UUITexture));
		num2++;
		span[num2] = (11, typeof(UUIItem));
		num2++;
		span[num2] = (12, typeof(UUIText));
		num2++;
		span[num2] = (13, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 5;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (2, new Action(OnClickRole));
		num++;
		span2[num] = (3, new Action(OnClickAdventureView));
		num++;
		span2[num] = (4, new Action(OnClickShopEntrance));
		num++;
		span2[num] = (5, new Action(OnClickGachaEntrance));
		num++;
		span2[num] = (6, new Action(OnClickTrial));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		RemainTimeText = ConfigMultiTextLang.GetLocalTextNew("ActivityRemainingTime", (string)null) ?? string.Empty;
		UUIText? text = GetText(0);
		if (text != null)
		{
			text.SetText(ActivityData?.GetTitle() ?? string.Empty, true);
		}
		UUIItem? item = GetItem(13);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		RefreshViewState();
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<int>(EEventName.RefreshCommonActivityRedDot, OnRefreshRedDot);
		EventSystem.Instance.Add<EFunctionType, bool>(EEventName.OnFunctionOpenUpdate, OnFunctionOpenChanged);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove<int>(EEventName.RefreshCommonActivityRedDot, OnRefreshRedDot);
		EventSystem.Instance.Remove<EFunctionType, bool>(EEventName.OnFunctionOpenUpdate, OnFunctionOpenChanged);
	}

	protected override void OnTimer(float gap)
	{
		RefreshRemainTime();
	}

	protected override void OnRefreshView()
	{
		RefreshViewState();
	}

	private void RefreshViewState()
	{
		RefreshRemainTime();
		RefreshTrialRoleDisplay();
		RefreshGachaEntrance2Visual();
		RefreshRoleEntranceCompositeVisual();
		RefreshEntranceRedDot();
	}

	private void RefreshRemainTime()
	{
		if (ActivityData == null)
		{
			return;
		}
		UUIText text = GetText(1);
		if (text != null)
		{
			long displayRemainEndTime = ActivityData.GetDisplayRemainEndTime();
			if (displayRemainEndTime <= 0 || !ActivityData.CheckIfInShowTime())
			{
				((UUIItem)text).SetUIActive(false);
				return;
			}
			string remainTimeText = ActivityModel.Instance.GetRemainTimeText(displayRemainEndTime, RemainTimeText);
			((UUIItem)text).SetUIActive(true);
			text.SetText(remainTimeText ?? string.Empty, true);
		}
	}

	private void OnRefreshRedDot(int activityId)
	{
		if (activityId == ActivityData?.Id)
		{
			RefreshViewState();
		}
	}

	private void OnFunctionOpenChanged(EFunctionType functionType, bool isOpen)
	{
		if (functionType == EFunctionType.DailyActivity)
		{
			RefreshViewState();
		}
	}

	private void OnClickRole()
	{
		ActivityNewPlayerSupportActivityV2Controller.ReportEntranceClick(ENewPlayerSupportEntrance.Liveness);
		if (!IsExperienceBonusLivenessEntranceUnlocked())
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("NewPlayer_Experience_002");
			return;
		}
		ActivityData?.MarkLivenessEntranceClicked();
		AdventureGuideViewOpenData param = new AdventureGuideViewOpenData
		{
			OpenTabViewName = EUiTabViewName.DailyActivityTabView,
			SkipAdventureManualRequest = true
		};
		UiManager.Instance.OpenView(EUiViewName.AdventureGuideView, param);
	}

	private void OnClickAdventureView()
	{
		ActivityNewPlayerSupportActivityV2Controller.ReportEntranceClick(ENewPlayerSupportEntrance.GiftPack);
		ActivityData?.MarkGiftPackEntranceClicked();
		GetController()?.OpenAdventureV2View();
	}

	private void OnClickShopEntrance()
	{
		ActivityNewPlayerSupportActivityV2Controller.ReportEntranceClick(ENewPlayerSupportEntrance.WeekCard);
		ActivityData?.MarkWeekCardEntranceClicked();
		PayShopController.Instance.OpenPayShopViewWithTabResolver(ActivityNewPlayerSupportActivityV2Controller.ResolveWeekCardShopJumpParam);
	}

	private void OnClickGachaEntrance()
	{
		ActivityNewPlayerSupportActivityV2Controller.ReportEntranceClick(ENewPlayerSupportEntrance.Gacha);
		ActivityData?.MarkGachaEntranceClicked();
		int? num = ActivityData?.GetGachaOpenTabIdOrDefault();
		GachaController.Instance.OpenGachaView(num.GetValueOrDefault());
	}

	private void OnClickTrial()
	{
		GetController()?.OpenTrialRoleView();
	}

	private ActivityNewPlayerSupportActivityV2Controller? GetController()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (ActivityData == null || (int)ActivityData.Type == 0)
		{
			return null;
		}
		return ActivityManager.GetActivityController(ActivityData.Type) as ActivityNewPlayerSupportActivityV2Controller;
	}

	private void RefreshTrialRoleDisplay()
	{
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		int valueOrDefault = (ActivityData?.CurUseTrialRoleData?.RealRoleId).GetValueOrDefault();
		bool flag = valueOrDefault > 0;
		bool isRover = flag && RoleModel.Instance.IsMainRole(valueOrDefault);
		Nullable roleConfig = (flag ? RoleConfig.Instance.GetRoleConfig(valueOrDefault) : ((Nullable)null));
		(string, string)? tuple = ActivityData?.GetCurrentTrialRoleDisplayResourceIds();
		RefreshRoleRelatedPanels(flag);
		object obj = ResolveTexturePath(tuple?.Item2);
		RoleInfo valueOrDefault2;
		if (obj == null)
		{
			if (!roleConfig.HasValue)
			{
				obj = null;
			}
			else
			{
				valueOrDefault2 = roleConfig.GetValueOrDefault();
				obj = valueOrDefault2.Card;
			}
			if (obj == null)
			{
				obj = string.Empty;
			}
		}
		string bgPath = (string)obj;
		object obj2;
		if (!flag)
		{
			obj2 = GetSilhouetteTexturePathByGender();
		}
		else
		{
			obj2 = ResolveTexturePath(tuple?.Item1);
			if (obj2 == null)
			{
				if (!roleConfig.HasValue)
				{
					obj2 = null;
				}
				else
				{
					valueOrDefault2 = roleConfig.GetValueOrDefault();
					obj2 = valueOrDefault2.FormationRoleCard;
				}
				if (obj2 == null)
				{
					obj2 = string.Empty;
				}
			}
		}
		string rolePath = (string)obj2;
		RefreshBgTexture(flag, isRover, bgPath);
		RefreshRoleTexture(flag, rolePath);
		RefreshTrialButtonText(flag, roleConfig);
	}

	private void RefreshTrialButtonText(bool hasRole, Nullable roleConfig)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		UUIText text = GetText(12);
		if (text != null)
		{
			text.SetGameRichText(true);
			text.SetRichText(true);
			if (hasRole && roleConfig.HasValue)
			{
				RoleInfo value = roleConfig.Value;
				string text2 = ConfigMultiTextLang.GetLocalTextNew(value.Name, (string)null) ?? string.Empty;
				LguiUtil.Instance.SetLocalTextNew(text, "NewPlayer_Trial_002", new string[1] { text2 });
			}
			else
			{
				LguiUtil.Instance.SetLocalTextNew(text, "NewPlayer_Trial_001");
			}
		}
	}

	private void RefreshRoleRelatedPanels(bool hasRole)
	{
		UUIItem? item = GetItem(7);
		if (item != null)
		{
			item.SetUIActive(hasRole);
		}
		UUIItem? item2 = GetItem(8);
		if (item2 != null)
		{
			item2.SetUIActive(hasRole);
		}
		UUIItem? item3 = GetItem(11);
		if (item3 != null)
		{
			item3.SetUIActive(!hasRole);
		}
	}

	private void RefreshBgTexture(bool hasRole, bool isRover, string bgPath)
	{
		UUITexture texture = GetTexture(9);
		if (texture != null)
		{
			bool flag = hasRole && !isRover && !string.IsNullOrEmpty(bgPath);
			((UUIItem)texture).SetUIActive(flag);
			if (flag)
			{
				SetTextureByPath(bgPath, texture);
			}
		}
	}

	private void RefreshRoleTexture(bool hasRole, string rolePath)
	{
		UUITexture texture = GetTexture(10);
		if (texture != null)
		{
			bool flag = !string.IsNullOrEmpty(rolePath);
			((UUIItem)texture).SetUIActive(flag);
			if (flag)
			{
				SetTextureByPath(rolePath, texture);
			}
		}
	}

	private string GetSilhouetteTexturePathByGender()
	{
		string resourceIdOrPath = ((PlayerInfoModel.Instance.GetPlayerGender() == EPlayerGender.Male) ? "T_PrivilegeRoleRoverMale" : "T_PrivilegeRoleRoverFemale");
		return ResolveTexturePath(resourceIdOrPath) ?? string.Empty;
	}

	private string? ResolveTexturePath(string? resourceIdOrPath)
	{
		if (string.IsNullOrWhiteSpace(resourceIdOrPath))
		{
			return null;
		}
		string resourcePath = UiResourceConfig.Instance.GetResourcePath(resourceIdOrPath.Trim());
		if (!string.IsNullOrWhiteSpace(resourcePath))
		{
			return resourcePath;
		}
		return null;
	}

	private void RefreshEntranceRedDot()
	{
		UUIItem? item = GetItem(13);
		if (item != null)
		{
			item.SetUIActive(ActivityData?.GetTrialRoleEntranceRedDotState() ?? false);
		}
		SetEntranceButtonRedDotVisible(2, ActivityData?.GetLivenessEntranceRedDotState() ?? false);
		SetEntranceButtonRedDotVisible(3, ActivityData?.GetGiftPackEntranceRedDotState() ?? false);
		SetEntranceButtonRedDotVisible(4, ActivityData?.GetWeekCardEntranceRedDotState() ?? false);
		SetEntranceButtonRedDotVisible(5, ActivityData?.GetGachaEntranceRedDotState() ?? false);
	}

	private void RefreshGachaEntrance2Visual()
	{
		UUIItem? val = TryGetNestedUiItem(5, 1);
		UUIItem val2 = TryGetNestedUiItem(5, 2);
		if (val != null)
		{
			val.SetUIActive(true);
		}
		if (val2 != null)
		{
			val2.SetUIActive(false);
		}
	}

	private void RefreshRoleEntranceCompositeVisual()
	{
		bool flag = IsExperienceBonusLivenessEntranceUnlocked();
		UUIItem val = TryGetNestedUiItem(2, 1);
		UUIItem val2 = TryGetNestedUiItem(2, 2);
		UUIText val3 = TryGetNestedText(2, 3);
		if (val != null || val2 != null)
		{
			if (val != null)
			{
				val.SetUIActive(flag);
			}
			if (val2 != null)
			{
				val2.SetUIActive(!flag);
			}
		}
		if (val3 != null)
		{
			if (flag)
			{
				LguiUtil.Instance.SetLocalTextNew(val3, "NewPlayer_Experience_004");
			}
			else
			{
				LguiUtil.Instance.SetLocalTextNew(val3, "NewPlayer_Experience_003");
			}
		}
		ApplyExperienceBonusRoleButtonLockExtension(!flag);
	}

	private static bool IsExperienceBonusLivenessEntranceUnlocked()
	{
		return FunctionModel.Instance.IsOpen(10023005);
	}

	private void ApplyExperienceBonusRoleButtonLockExtension(bool showLockVisual)
	{
		UUIButtonComponent button = GetButton(2);
		if (button != null)
		{
			((UUISelectableComponent)button).SetSelfInteractive(true);
			((ULGUIBehaviour)button).SetEnable(true);
		}
	}

	private ULGUIComponentsRegistry? GetNestedRegistryForButton(int buttonType)
	{
		UUIButtonComponent? button = GetButton(buttonType);
		AActor obj = ((button != null) ? ((UActorComponent)button).GetOwner() : null);
		AUIBaseActor val = (AUIBaseActor)(object)((obj is AUIBaseActor) ? obj : null);
		if (val == null || !((UnrealObject)val).IsValid())
		{
			return null;
		}
		ULGUIComponentsRegistry val2 = LguiUtil.Instance.GetComponentsRegistry((AActor?)(object)val);
		AUIBaseActor val3 = val;
		if (val2 == null || !((UnrealObject)val2).IsValid())
		{
			val3 = LguiUtil.Instance.GetChildActorByHierarchyIndex(val);
			val2 = ((val3 != null) ? LguiUtil.Instance.GetComponentsRegistry((AActor?)(object)val3) : null);
			if (val2 == null || !((UnrealObject)val2).IsValid())
			{
				val3 = ((val3 != null) ? LguiUtil.Instance.GetChildActorByHierarchyIndex(val3) : null);
				val2 = ((val3 != null) ? LguiUtil.Instance.GetComponentsRegistry((AActor?)(object)val3) : null);
			}
		}
		if (val2 == null || !((UnrealObject)val2).IsValid())
		{
			return null;
		}
		return val2;
	}

	private UUIItem? TryGetNestedUiItem(int buttonType, int index)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		ULGUIComponentsRegistry nestedRegistryForButton = GetNestedRegistryForButton(buttonType);
		if (nestedRegistryForButton == null || index >= nestedRegistryForButton.Components.Num())
		{
			return null;
		}
		AActor val = nestedRegistryForButton.Components.Get(index);
		UActorComponent obj = ((val != null) ? val.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIItem.StaticClass())) : null);
		return (UUIItem?)(object)((obj is UUIItem) ? obj : null);
	}

	private UUIText? TryGetNestedText(int buttonType, int index)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		ULGUIComponentsRegistry nestedRegistryForButton = GetNestedRegistryForButton(buttonType);
		if (nestedRegistryForButton == null || index >= nestedRegistryForButton.Components.Num())
		{
			return null;
		}
		AActor val = nestedRegistryForButton.Components.Get(index);
		UActorComponent obj = ((val != null) ? val.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIText.StaticClass())) : null);
		return (UUIText?)(object)((obj is UUIText) ? obj : null);
	}

	private void SetEntranceButtonRedDotVisible(int componentType, bool visible)
	{
		UUIItem? val = TryGetNestedUiItem(componentType, 4);
		if (val != null)
		{
			val.SetUIActive(visible);
		}
	}

	public override UUIItem[]? GetGuideUiItemAndUiItemForShowEx(string[] configParams)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		if (configParams[0] == "TrialRoleBtn")
		{
			UUIButtonComponent? button = GetButton(6);
			UUIItem val = ((button != null) ? ((ULGUIBehaviour)button).RootUIComp.Get() : null);
			if (val == null)
			{
				return null;
			}
			return new UUIItem[2] { val, val };
		}
		return null;
	}
}
