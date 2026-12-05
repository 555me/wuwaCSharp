using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Common;
using CSharpScript.Game.Module.Item;
using CSharpScript.Game.Module.Manufacture.Compose.QuicklyPopup;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class WeaponBreachView : UiTabViewBase
{
	private enum EComponents
	{
		NewLevelLimitText,
		LevelText,
		StarHorizontalLayout,
		AttributeLayout,
		ConsumeItem,
		AttributeItem,
		WeaponNameText
	}

	protected GenericLayout<AttributeItem, CSharpScript.Game.Module.Common.AttributeData>? AttributeLayout;

	private CostItemGridComponent? CostItemGridComponent;

	protected GenericLayout<CSharpScript.Game.Module.RoleUi.StarItem, IStarItemData>? StarLayout;

	private EWeaponBreachState WeaponBreachState;

	private List<IWeaponAttributeParam>? AttributeParamList;

	private int WeaponIncId;

	private SkeletalObserverHandle? WeaponObserver;

	private SkeletalObserverHandle? WeaponScabbardObserver;

	private TsUiSceneRoleActor? TsUiSceneRoleActor;

	private List<ISelectedData>? CachedConsumeList;

	protected override void OnRegisterComponent()
	{
		int num = 7;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (3, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	protected override void AddEventListener()
	{
		EventSystem.Instance.Add<int, int>(EEventName.OnCommonItemCountAnyChange, OnCommonItemCountAnyChange);
	}

	protected override void RemoveEventListener()
	{
		EventSystem.Instance.Remove<int, int>(EEventName.OnCommonItemCountAnyChange, OnCommonItemCountAnyChange);
	}

	protected override void OnStart()
	{
		StarLayout = new GenericLayout<CSharpScript.Game.Module.RoleUi.StarItem, IStarItemData>((UUILayoutBase)(object)GetHorizontalLayout(2), InitStarItem);
		CostItemGridComponent = new CostItemGridComponent(GetItem(4), BreachClick, LevelUpLockTipClick, EUiViewName.WeaponRootView);
		CostItemGridComponent.SetMaxItemActive(active: false);
		CostItemGridComponent.SetButtonItemLocalText("RoleBreakup");
		UUIVerticalLayout? verticalLayout = GetVerticalLayout(3);
		Func<AttributeItem> gridProxyCreateFunction = InitAttributeItem;
		AActor owner = ((UActorComponent)GetItem(5)).GetOwner();
		AttributeLayout = new GenericLayout<AttributeItem, CSharpScript.Game.Module.Common.AttributeData>((UUILayoutBase)(object)verticalLayout, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null));
	}

	private void BreachClick(int _)
	{
		if (WeaponBreachState == EWeaponBreachState.NoEnoughMaterial || WeaponBreachState == EWeaponBreachState.NoEnoughMoney)
		{
			List<ISelectedData> selectedDataList = GetSelectedDataList();
			ComposePopupViewData param = new ComposePopupViewData
			{
				SelectedItemList = selectedDataList,
				ClickConfirm = BreachRequest,
				BelongView = EUiViewName.WeaponRootView
			};
			UiManager.Instance.OpenView(EUiViewName.SynthesisTipsInfoView, param, (bool isSuccess, int viewId) =>
			{
				if (isSuccess)
				{
					UiManager.Instance.GetViewByName(EUiViewName.WeaponRootView)?.AddChildViewById(viewId);
				}
			});
		}
		else
		{
			BreachRequest();
		}
	}

	private void BreachRequest()
	{
		WeaponObserver = UiSceneManager.Instance.GetWeaponObserver();
		WeaponScabbardObserver = UiSceneManager.Instance.GetWeaponScabbardObserver();
		TsUiSceneRoleActor = UiSceneManager.Instance.GetRoleSystemRoleActor();
		WeaponModel.Instance.GetWeaponDataByIncId(WeaponIncId)?.GetRoleId();
		WeaponController.Instance.SendPbWeaponBreachRequest(WeaponIncId, (int weaponBreach) =>
		{
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Expected Obj, but got Unknown
			UiModelBase model = WeaponObserver.Model;
			UiModelUtil.Instance.PlayEffectAtRootComponent(model, "WeaponBreachEffect");
			WeaponController.Instance.PlayWeaponRenderingMaterial("WeaponBreachMaterialController", WeaponObserver, WeaponScabbardObserver);
			int? weaponBreachDaDelayTime = RoleConfig.Instance.GetWeaponBreachDaDelayTime();
			TimerSystem.GameplayTimeInstance.Delay((TTimerAction)((float _) =>
			{
				SkeletalObserverHandle[] array = new SkeletalObserverHandle[2] { WeaponObserver, WeaponScabbardObserver };
				foreach (SkeletalObserverHandle skeletalObserverHandle in array)
				{
					if (skeletalObserverHandle?.Model != null)
					{
						UiModelUtil.Instance.SetWeaponLevelMaterialBreachLevel(skeletalObserverHandle.Model, weaponBreach);
						UiModelUtil.Instance.TryApplyWeaponLevelMaterial(skeletalObserverHandle.Model);
					}
				}
				TsUiSceneRoleActor?.Model?.CheckGetComponent<UiRoleWeaponComponent>()?.RefreshWeaponDa();
			}), (float)weaponBreachDaDelayTime.Value, (Stat)null, (string)null, true, 1f);
		});
	}

	private List<ISelectedData> GetSelectedDataList()
	{
		return CachedConsumeList ?? new List<ISelectedData>();
	}

	protected void LevelUpLockTipClick()
	{
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.RoleBreakUpTip);
		int curQuestId = QuestNewModel.Instance.GetCurWorldLevelBreakQuest();
		if (curQuestId < 0)
		{
			confirmBoxDataNew.InteractionMap.Add(1, value: false);
		}
		else
		{
			confirmBoxDataNew.FunctionMap.Add(2, () =>
			{
				UiManager.Instance.OpenView(EUiViewName.QuestView, curQuestId);
			});
			confirmBoxDataNew.InteractionMap.Add(1, value: true);
		}
		ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
	}

	protected override void OnBeforeShow()
	{
		WeaponIncId = (int)ExtraParams;
		UpdateView();
		RefreshName();
	}

	private void OnCommonItemCountAnyChange(int i, int i1)
	{
		UpdateView();
	}

	private void UpdateView()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ae: Unknown result type (might be due to invalid IL or missing references)
		WeaponInstance weaponDataByIncId = WeaponModel.Instance.GetWeaponDataByIncId(WeaponIncId);
		Nullable breachConfig = weaponDataByIncId.GetBreachConfig();
		WeaponConf value = weaponDataByIncId.GetWeaponConfig().Value;
		Nullable weaponBreach = WeaponConfig.Instance.GetWeaponBreach(value.BreachId, weaponDataByIncId.GetBreachLevel() + 1);
		UUIText? text = GetText(0);
		WeaponBreach value2 = weaponBreach.Value;
		int key = value2.LevelLimit;
		text.SetText(key.ToString(), true);
		int breachId = value.BreachId;
		int weaponBreachMaxLevel = WeaponModel.Instance.GetWeaponBreachMaxLevel(breachId);
		UpdateStar(weaponDataByIncId.GetBreachLevel(), weaponBreachMaxLevel);
		WeaponBreachState = WeaponModel.Instance.GetWeaponBreachState(WeaponIncId);
		if (WeaponBreachState == EWeaponBreachState.NoEnoughCondition)
		{
			value2 = breachConfig.Value;
			string conditionGroupHintText = LevelGeneralCommons.GetConditionGroupHintText(value2.ConditionId);
			CostItemGridComponent.SetButtonItemActive(active: false);
			CostItemGridComponent.SetLockItemActive(active: true);
			CostItemGridComponent.SetLockLocalText(conditionGroupHintText ?? "");
		}
		else
		{
			CostItemGridComponent.SetButtonItemActive(active: true);
			CostItemGridComponent.SetLockItemActive(active: false);
		}
		List<ISelectedData> list = new List<ISelectedData>();
		value2 = breachConfig.Value;
		Dictionary<int, int> dictionary = value2.Consume();
		if (dictionary != null)
		{
			foreach (KeyValuePair<int, int> item2 in dictionary)
			{
				item2.Deconstruct(out key, out var value3);
				int num = key;
				int count = value3;
				SelectedData item = new SelectedData
				{
					ItemId = num,
					IncId = 0,
					SelectedCount = InventoryModel.Instance.GetItemCountByConfigId(num),
					Count = count
				};
				list.Add(item);
			}
		}
		value2 = breachConfig.Value;
		int goldConsume = value2.GoldConsume;
		CachedConsumeList = new List<ISelectedData>();
		foreach (ISelectedData item3 in list)
		{
			CachedConsumeList.Add(new SelectedData
			{
				ItemId = item3.ItemId,
				IncId = item3.IncId,
				SelectedCount = item3.SelectedCount,
				Count = item3.Count
			});
		}
		if (goldConsume > 0)
		{
			CachedConsumeList.Add(new SelectedData
			{
				ItemId = 2,
				IncId = 0,
				Count = goldConsume,
				SelectedCount = InventoryModel.Instance.GetItemCountByConfigId(2)
			});
		}
		CostItemGridComponent.Update(list, 2, goldConsume);
		LguiUtil.Instance.SetLocalText(GetText(1), "RoleBreakUpLevel", new _003C_003Ez__ReadOnlySingleElementList<object>(weaponDataByIncId.GetBreachLevel() + 1));
		UpdateAttribute();
		RefreshCostItemButton();
	}

	private void RefreshCostItemButton()
	{
		if (WeaponBreachState == EWeaponBreachState.CanBreach)
		{
			CostItemGridComponent.SetButtonItemLocalText("RoleBreakup");
			CostItemGridComponent?.SetButtonItemInteractive(interactive: true);
		}
		else if (WeaponBreachState == EWeaponBreachState.NoEnoughMaterial || WeaponBreachState == EWeaponBreachState.NoEnoughMoney)
		{
			bool flag = ComposePopupModel.Instance.CheckOpenResult(GetSelectedDataList());
			if (flag)
			{
				CostItemGridComponent.SetButtonItemLocalTextNew("AutoSynthesis_MaterialReplenishBtn_Text");
			}
			else
			{
				CostItemGridComponent.SetButtonItemLocalTextNew("AutoSynthesis_MaterialMissingBtn_Text");
			}
			CostItemGridComponent?.SetButtonItemInteractive(flag);
		}
	}

	private void UpdateStar(int breachLevel, int maxLevel)
	{
		if (StarLayout == null)
		{
			StarLayout = new GenericLayout<CSharpScript.Game.Module.RoleUi.StarItem, IStarItemData>((UUILayoutBase)(object)GetHorizontalLayout(2), InitStarItem);
		}
		IStarItemData[] array = new IStarItemData[maxLevel];
		for (int i = 0; i < maxLevel; i++)
		{
			StarItemData starItemData = new StarItemData
			{
				StarOnActive = (i < breachLevel),
				StarOffActive = (i > breachLevel),
				StarNextActive = (i == breachLevel),
				StarLoopActive = (i == breachLevel),
				PlayLoopSequence = (i == breachLevel),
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

	private void UpdateAttribute()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		WeaponInstance weaponDataByIncId = WeaponModel.Instance.GetWeaponDataByIncId(WeaponIncId);
		WeaponConf value = weaponDataByIncId.GetWeaponConfig().Value;
		AttributeParamList = new List<IWeaponAttributeParam>(WeaponModel.Instance.GetWeaponAttributeParamList(value));
		int breachLevel = weaponDataByIncId.GetBreachLevel();
		int num = breachLevel + 1;
		int level = weaponDataByIncId.GetLevel();
		List<CSharpScript.Game.Module.Common.AttributeData> list = new List<CSharpScript.Game.Module.Common.AttributeData>();
		foreach (IWeaponAttributeParam attributeParam in AttributeParamList)
		{
			int curveId = attributeParam.CurveId;
			ConfigPropValue propId = attributeParam.PropId;
			float value2 = propId.Value;
			float curveValue = WeaponModel.Instance.GetCurveValue(curveId, value2, level, breachLevel);
			float num2 = 0f;
			if (num > breachLevel)
			{
				num2 = WeaponModel.Instance.GetCurveValue(curveId, value2, level, num);
			}
			CSharpScript.Game.Module.Common.AttributeData item = new CSharpScript.Game.Module.Common.AttributeData
			{
				Id = propId.Id,
				IsRatio = propId.IsRatio,
				CurValue = curveValue,
				BgActive = true,
				ShowNext = (num2 > curveValue),
				NextValue = num2
			};
			list.Add(item);
		}
		AttributeLayout.RefreshByData(list);
	}

	private void RefreshName()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		WeaponConf value = WeaponModel.Instance.GetWeaponDataByIncId(WeaponIncId).GetWeaponConfig().Value;
		string weaponName = value.WeaponName;
		QualityInfo value2 = ItemConfig.Instance.GetQualityConfig(value.QualityId).Value;
		FColor color = FColor.FromHex(value2.DropColor);
		((UUIItem)GetText(6)).SetColor(color);
		GetText(6).ShowTextNew(weaponName);
	}

	private AttributeItem InitAttributeItem()
	{
		return new AttributeItem();
	}

	protected override void OnBeforeDestroy()
	{
		CostItemGridComponent.Destroy();
	}
}
