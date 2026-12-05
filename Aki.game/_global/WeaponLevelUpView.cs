using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Common;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.Item;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class WeaponLevelUpView : UiTabViewBase
{
	private enum EComponent
	{
		ExpItem,
		AttributeLayout,
		ConsumeItem,
		AttributeItem,
		WeaponNameText
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public WeaponLevelUpView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			WeaponLevelUpView weaponLevelUpView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					CommonMultipleConsumeFunction consumeFunction = new CommonMultipleConsumeFunction
					{
						StrengthFunction = weaponLevelUpView.LevelUpClick,
						MaterialItemFunction = weaponLevelUpView.MaterialItemFunction,
						ItemClickFunction = weaponLevelUpView.ItemClickFunction,
						ReduceItemFunction = weaponLevelUpView.OnClickItemReduce,
						AutoFunction = weaponLevelUpView.OnClickAutoFunction,
						DeleteSelectFunction = weaponLevelUpView.OnClickDeleteSelectFunction
					};
					weaponLevelUpView.ItemGridConsumeComponent = new ItemGridConsumeComponent(weaponLevelUpView.GetItem(2), consumeFunction);
					UniTask val = weaponLevelUpView.ItemGridConsumeComponent.Init();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__14>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val2.GetResult();
				weaponLevelUpView.ItemGridConsumeComponent.SetActive(visibility: true);
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult();
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	private ExpComponent? ExpComponent;

	private SelectableExpData? CurrentExpData;

	protected WeaponInstance? WeaponInstance;

	private List<IWeaponAttributeParam>? AttributeParamList;

	private ItemGridConsumeComponent? ItemGridConsumeComponent;

	private List<TItem>? ReceiveItemList = new List<TItem>();

	private List<ISelectedData>? SelectedList;

	private List<TCommonMultipleConsumeData>? ConsumeList;

	private int? CurrentAutoQualityIndex;

	private GenericLayout<AttributeItem, CSharpScript.Game.Module.Common.AttributeData>? AttributeLayout;

	private SkeletalObserverHandle? WeaponObserver;

	private SkeletalObserverHandle? WeaponScabbardObserver;

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__14))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__14 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__14>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		int incId = (int)ExtraParams;
		WeaponInstance = WeaponModel.Instance.GetWeaponDataByIncId(incId);
		InitExpComponent();
		InitAttributeItemList();
		InitConsumeComponent();
	}

	protected override void OnBeforeDestroy()
	{
		ExpComponent.Destroy();
		ItemGridConsumeComponent.Destroy();
		CheckAndCloseItemHintViewNew();
	}

	protected override void OnBeforeShow()
	{
		RefreshSelectedList();
		InitExp();
		RefreshName();
		UpdateAttribute();
		UpdateConsumeComponent();
	}

	private void RefreshSelectedList()
	{
		if (SelectedList == null || SelectedList.Count == 0)
		{
			return;
		}
		WeaponModel instance = WeaponModel.Instance;
		InventoryModel instance2 = InventoryModel.Instance;
		for (int num = SelectedList.Count - 1; num >= 0; num--)
		{
			ISelectedData selectedData = SelectedList[num];
			bool flag = true;
			if (selectedData.IncId > 0)
			{
				flag = instance.GetWeaponDataByIncId(selectedData.IncId) != null;
			}
			else
			{
				List<ItemDataBase> itemDataBaseByConfigId = instance2.GetItemDataBaseByConfigId(selectedData.ItemId);
				if (itemDataBaseByConfigId.Count > 0)
				{
					int num2 = 0;
					foreach (ItemDataBase item in itemDataBaseByConfigId)
					{
						num2 += item.GetCount();
					}
					if (selectedData.SelectedCount > num2)
					{
						selectedData.SelectedCount = num2;
					}
					flag = selectedData.SelectedCount > 0;
				}
				else
				{
					flag = false;
				}
			}
			if (!flag)
			{
				SelectedList.RemoveAt(num);
			}
		}
	}

	protected override void AddEventListener()
	{
		EventSystem.Instance.Add(EEventName.WeaponLevelUp, (Action)WeaponLevelUpEvent);
		EventSystem.Instance.Add<IReadOnlyList<TItem>>(EEventName.WeaponLevelUpReceiveItem, WeaponLevelUpReceiveItem);
		EventSystem.Instance.Add<int>(EEventName.OnPlayerCurrencyChange, OnPlayerCurrencyChange);
	}

	protected override void RemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.WeaponLevelUp, (Action)WeaponLevelUpEvent);
		EventSystem.Instance.Remove<IReadOnlyList<TItem>>(EEventName.WeaponLevelUpReceiveItem, WeaponLevelUpReceiveItem);
		EventSystem.Instance.Remove<int>(EEventName.OnPlayerCurrencyChange, OnPlayerCurrencyChange);
	}

	private void OnPlayerCurrencyChange(int i)
	{
		UpdateConsumeComponent();
	}

	protected override void OnHideUiTabViewBase(bool fromToggle)
	{
		if (fromToggle)
		{
			UiManager.Instance.CloseView(EUiViewName.CommonItemSelectViewRight);
		}
	}

	private void WeaponLevelUpEvent()
	{
		OnLevelUpSuccess();
		ExpComponent.PlayExpTween(CurrentExpData);
		SelectedList.Clear();
		ClearConsume();
		ItemGridConsumeComponent.UpdateComponent(2, 0, ConsumeList);
		ItemGridConsumeComponent.SetMaxState(WeaponInstance.IsLevelMax());
	}

	private void WeaponLevelUpReceiveItem(IReadOnlyList<TItem> itemList)
	{
		ReceiveItemList = new List<TItem>(itemList);
		ReceiveItemList.Sort((TItem a, TItem b) =>
		{
			CSharpScript.Game.Module.Inventory.ItemConfig itemConfigData = InventoryConfig.Instance.GetItemConfigData(a.ItemData.ItemId);
			return InventoryConfig.Instance.GetItemConfigData(b.ItemData.ItemId).QualityId - itemConfigData.QualityId;
		});
	}

	private void InitExpComponent()
	{
		ExpComponent = new ExpComponent(GetItem(0));
		ExpComponent.Init();
		ExpComponent.SetLevelFormatText("LevelNumber");
		ExpComponent.BindPlayCompleteCallBack(OnExpTweenComplete);
		CurrentExpData = new SelectableExpData();
		CurrentExpData.SetMaxExpFunction(GetCurLevelExp);
	}

	private void InitExp()
	{
		UpdateExpData();
		ExpComponent.UpdateInitState(CurrentExpData);
	}

	private void UpdateExpData()
	{
		int level = WeaponInstance.GetLevel();
		int currentMaxLevel = WeaponInstance.GetCurrentMaxLevel();
		int exp = WeaponInstance.GetExp();
		int maxLevel = WeaponInstance.GetMaxLevel();
		CurrentExpData.UpdateComponent(level, currentMaxLevel, exp, maxLevel);
	}

	private int GetCurLevelExp(int level)
	{
		return WeaponInstance.GetLevelExp(level);
	}

	private int GetItemExpFunction(ISelectedData selectedData)
	{
		return WeaponModel.Instance.GetWeaponItemExp(selectedData.IncId, selectedData.ItemId);
	}

	private void OnExpTweenComplete(bool _)
	{
		InitExp();
		UpdateAttribute();
	}

	private void OnLevelUpSuccess()
	{
		//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bc: Expected Obj, but got Unknown
		int currentLevel = CurrentExpData.GetCurrentLevel();
		int level = WeaponInstance.GetLevel();
		WeaponObserver = UiSceneManager.Instance.GetWeaponObserver();
		WeaponScabbardObserver = UiSceneManager.Instance.GetWeaponScabbardObserver();
		WeaponController.Instance.PlayWeaponRenderingMaterial("WeaponLevelUpMaterialController", WeaponObserver, WeaponScabbardObserver);
		UiModelBase model = WeaponObserver.Model;
		UiModelUtil.Instance.PlayEffectAtRootComponent(model, "WeaponLevelUpEffect");
		if (currentLevel == level)
		{
			return;
		}
		List<IAttributeInfo> levelUpAttributeDataList = GetLevelUpAttributeDataList(currentLevel, level);
		ILevelUpSuccessAttributeData data = null;
		if (WeaponInstance.CanGoBreach())
		{
			data = new LevelUpSuccessAttributeData
			{
				Title = "Text_WeaponLevelUpSuccessText_Text",
				LevelInfo = new LevelInfo
				{
					PreUpgradeLv = currentLevel,
					UpgradeLv = level,
					FormatStringId = "Text_LevelShow_Text",
					IsMaxLevel = true
				},
				AttributeInfo = levelUpAttributeDataList,
				ClickText = "Text_TurnToBreach_Text",
				ClickFunction = TurnToBreachView
			};
		}
		else
		{
			data = new LevelUpSuccessAttributeData
			{
				Title = "Text_WeaponLevelUpSuccessText_Text",
				LevelInfo = new LevelInfo
				{
					PreUpgradeLv = currentLevel,
					UpgradeLv = level,
					FormatStringId = "Text_LevelShow_Text",
					IsMaxLevel = (WeaponInstance.GetLevel() == WeaponInstance.GetMaxLevel())
				},
				AttributeInfo = levelUpAttributeDataList
			};
		}
		if (data != null)
		{
			int? weaponLevelUpSuccessDelayTime = RoleConfig.Instance.GetWeaponLevelUpSuccessDelayTime();
			UiLayer.Instance.SetShowMaskLayer("OpenLevelUpSuccessView", show: true);
			TimerSystem.GameplayTimeInstance.Delay((TTimerAction)((float _) =>
			{
				RoleLevelUpSuccessController.Instance.OpenSuccessAttributeView(data);
				UiLayer.Instance.SetShowMaskLayer("OpenLevelUpSuccessView", show: false);
				TryOpenItemHintView();
			}), (float)weaponLevelUpSuccessDelayTime.Value, (Stat)null, (string)null, true, 1f);
		}
	}

	private void InitAttributeItemList()
	{
		AttributeLayout = new GenericLayout<AttributeItem, CSharpScript.Game.Module.Common.AttributeData>((UUILayoutBase)(object)GetVerticalLayout(1), CreateAttributeItem);
	}

	private AttributeItem CreateAttributeItem()
	{
		return new AttributeItem();
	}

	private void UpdateAttribute()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		Nullable weaponConfig = WeaponInstance.GetWeaponConfig();
		AttributeParamList = new List<IWeaponAttributeParam>(WeaponModel.Instance.GetWeaponAttributeParamList(weaponConfig.Value));
		int breachLevel = WeaponInstance.GetBreachLevel();
		int currentLevel = CurrentExpData.GetCurrentLevel();
		int arrivedLevel = CurrentExpData.GetArrivedLevel();
		List<CSharpScript.Game.Module.Common.AttributeData> list = new List<CSharpScript.Game.Module.Common.AttributeData>();
		foreach (IWeaponAttributeParam attributeParam in AttributeParamList)
		{
			int curveId = attributeParam.CurveId;
			ConfigPropValue propId = attributeParam.PropId;
			float value = propId.Value;
			float curveValue = WeaponModel.Instance.GetCurveValue(curveId, value, currentLevel, breachLevel);
			float num = 0f;
			if (arrivedLevel > currentLevel)
			{
				num = WeaponModel.Instance.GetCurveValue(curveId, value, arrivedLevel, breachLevel);
			}
			CSharpScript.Game.Module.Common.AttributeData attributeData = new CSharpScript.Game.Module.Common.AttributeData();
			ConfigPropValue propId2 = attributeParam.PropId;
			attributeData.Id = propId2.Id;
			propId2 = attributeParam.PropId;
			attributeData.IsRatio = propId2.IsRatio;
			attributeData.CurValue = curveValue;
			attributeData.BgActive = true;
			attributeData.ShowNext = num > curveValue;
			attributeData.NextValue = num;
			CSharpScript.Game.Module.Common.AttributeData item = attributeData;
			list.Add(item);
		}
		AttributeLayout.RefreshByData(list);
	}

	private List<IAttributeInfo> GetLevelUpAttributeDataList(int currentLevel, int arrivedLevel)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		List<IAttributeInfo> list = new List<IAttributeInfo>();
		int breachLevel = WeaponInstance.GetBreachLevel();
		foreach (IWeaponAttributeParam attributeParam in AttributeParamList)
		{
			WeaponModel instance = WeaponModel.Instance;
			int curveId = attributeParam.CurveId;
			ConfigPropValue propId = attributeParam.PropId;
			float curveValue = instance.GetCurveValue(curveId, propId.Value, currentLevel, breachLevel);
			WeaponModel instance2 = WeaponModel.Instance;
			int curveId2 = attributeParam.CurveId;
			propId = attributeParam.PropId;
			float curveValue2 = instance2.GetCurveValue(curveId2, propId.Value, arrivedLevel, breachLevel);
			if (curveValue != curveValue2)
			{
				propId = attributeParam.PropId;
				int id = propId.Id;
				double baseValue = curveValue;
				double addValue = curveValue2;
				propId = attributeParam.PropId;
				AttrListScrollData attrData = new AttrListScrollData(id, baseValue, addValue, 0, propId.IsRatio, CommonComponentDefine.EAttributeType.NormalType);
				list.Add(RoleLevelUpSuccessController.ConvertsAttrListScrollDataToAttributeInfo(attrData));
			}
		}
		return list;
	}

	private void InitConsumeComponent()
	{
		ItemGridConsumeComponent.InitFilter(EItemGridConsumeLocalDropDown.WeaponLevelUp, ConditionFunction);
		ItemGridConsumeComponent.SetConsumeTexture(2);
		CurrentAutoQualityIndex = ItemGridConsumeComponent.GetCurrentDropDownSelectIndex();
		if (CurrentAutoQualityIndex.HasValue)
		{
			RefreshConditionText();
		}
		int maxCount = ItemGridConsumeComponent.GetMaxCount();
		ConsumeList = new List<TCommonMultipleConsumeData>(maxCount);
		for (int i = 0; i < maxCount; i++)
		{
			ConsumeList.Add(new TCommonMultipleConsumeData(new InventoryDefine.GetItemData(0, 0), 0));
		}
	}

	private void UpdateConsumeComponent()
	{
		RefreshItemAndExp();
		ItemGridConsumeComponent.SetMaxState(WeaponInstance.IsLevelMax());
	}

	private void LevelUpClick(int data)
	{
		if (SelectedList == null || SelectedList.Count <= 0)
		{
			ScrollingTipsController.Instance.ShowTipsById("WeaponSelectMaterialTipsText");
			return;
		}
		if (!ItemGridConsumeComponent.GetEnoughMoney())
		{
			ScrollingTipsController.Instance.ShowTipsById("WeaponNoEnoughMoneyText");
			return;
		}
		Action action = () =>
		{
			int? incId = WeaponInstance.GetIncId();
			WeaponController.Instance.SendPbWeaponLevelUpRequest(incId.Value, SelectedList.ToArray());
		};
		if (WeaponModel.Instance.LevelUpConfirmTipsNotShow)
		{
			action();
			return;
		}
		List<string> conditionTextList = GetConditionTextList();
		Dictionary<int, int> overExpMap = GetOverExpMap();
		bool flag = overExpMap.Count > 0;
		bool flag2 = conditionTextList.Count > 0;
		ConfirmBoxDataNew confirmBoxDataNew = null;
		if (flag & flag2)
		{
			confirmBoxDataNew = CreateLevelUpTipsWithAll(conditionTextList, overExpMap);
		}
		else if (flag)
		{
			confirmBoxDataNew = CreateLevelUpTipsWithOverflow(overExpMap);
		}
		else if (flag2)
		{
			confirmBoxDataNew = CreateLevelUpTipsWithCondition(conditionTextList);
		}
		if (confirmBoxDataNew != null)
		{
			confirmBoxDataNew.FunctionMap.Add(2, action);
			confirmBoxDataNew.HasToggle = true;
			confirmBoxDataNew.ToggleText = ConfigMultiTextLang.GetLocalTextNew("Text_WeaponLevelUpTips_Text", (string)null);
			confirmBoxDataNew.SetToggleFunction((bool isSelectOn) =>
			{
				WeaponModel.Instance.LevelUpConfirmTipsNotShow = isSelectOn;
			});
			ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
		}
		else
		{
			action();
		}
	}

	private List<string> GetConditionTextList()
	{
		bool flag = false;
		bool flag2 = false;
		bool flag3 = false;
		foreach (ISelectedData selected in SelectedList)
		{
			WeaponInstance weaponDataByIncId = WeaponModel.Instance.GetWeaponDataByIncId(selected.IncId);
			if (weaponDataByIncId != null)
			{
				if (!flag && WeaponModel.Instance.IsWeaponHighQuality(weaponDataByIncId))
				{
					flag = true;
				}
				if (!flag2 && WeaponModel.Instance.IsWeaponHighLevel(weaponDataByIncId))
				{
					flag2 = true;
				}
				if (!flag3 && WeaponModel.Instance.IsWeaponHighResonanceLevel(weaponDataByIncId))
				{
					flag3 = true;
				}
			}
		}
		List<string> list = new List<string>();
		if (flag)
		{
			string textById = TextConfig.Instance.GetTextById("WeaponHighQuality");
			list.Add(textById);
		}
		if (flag2)
		{
			string textById2 = TextConfig.Instance.GetTextById("WeaponHasLevelUp");
			list.Add(textById2);
		}
		if (flag3)
		{
			string textById3 = TextConfig.Instance.GetTextById("WeaponHasResonance");
			list.Add(textById3);
		}
		return list;
	}

	private Dictionary<int, int> GetOverExpMap()
	{
		int overExp = CurrentExpData.GetOverExp();
		if (overExp > 0)
		{
			return WeaponModel.Instance.GetCanChangeMaterialList(overExp);
		}
		return new Dictionary<int, int>();
	}

	private ConfirmBoxDataNew CreateLevelUpTipsWithCondition(List<string> words)
	{
		EConfirmBoxConfigId? eConfirmBoxConfigId = null;
		switch (words.Count)
		{
		case 1:
			eConfirmBoxConfigId = EConfirmBoxConfigId.WeaponLevelUpOneCondition;
			break;
		case 2:
			eConfirmBoxConfigId = EConfirmBoxConfigId.WeaponLevelUpTwoCondition;
			break;
		case 3:
			eConfirmBoxConfigId = EConfirmBoxConfigId.WeaponLevelUpThreeCondition;
			break;
		}
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(eConfirmBoxConfigId.Value);
		confirmBoxDataNew.SetTextArgs(words.ToArray());
		return confirmBoxDataNew;
	}

	private ConfirmBoxDataNew CreateLevelUpTipsWithOverflow(Dictionary<int, int> overItemMap)
	{
		return new ConfirmBoxDataNew(EConfirmBoxConfigId.WeaponOverflowExpTip)
		{
			ItemIdMap = overItemMap
		};
	}

	private ConfirmBoxDataNew CreateLevelUpTipsWithAll(List<string> words, Dictionary<int, int> overItemMap)
	{
		EConfirmBoxConfigId? eConfirmBoxConfigId = null;
		switch (words.Count)
		{
		case 1:
			eConfirmBoxConfigId = EConfirmBoxConfigId.WeaponLevelUpTipsOverflow1;
			break;
		case 2:
			eConfirmBoxConfigId = EConfirmBoxConfigId.WeaponLevelUpTipsOverflow2;
			break;
		case 3:
			eConfirmBoxConfigId = EConfirmBoxConfigId.WeaponLevelUpTipsOverflow3;
			break;
		}
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(eConfirmBoxConfigId.Value);
		confirmBoxDataNew.SetTextArgs(words.ToArray());
		confirmBoxDataNew.ItemIdMap = overItemMap;
		return confirmBoxDataNew;
	}

	private void MaterialItemFunction(int? incId, int? itemId)
	{
		CommonItemSelectViewOpenViewData<ItemDataBase> commonItemSelectViewOpenViewData = new CommonItemSelectViewOpenViewData<ItemDataBase>();
		List<ItemDataBase> weaponExpItemList = WeaponModel.Instance.GetWeaponExpItemList(WeaponInstance.GetIncId());
		CommonIntensifyPropExpData commonIntensifyPropExpData = new CommonIntensifyPropExpData();
		commonIntensifyPropExpData.CurrentExp = CurrentExpData.GetCurrentExp();
		commonIntensifyPropExpData.CurrentLevel = CurrentExpData.GetCurrentLevel();
		commonIntensifyPropExpData.CurrentMaxLevel = CurrentExpData.GetCurrentMaxLevel();
		commonIntensifyPropExpData.MaxExpFunction = GetCurLevelExp;
		commonIntensifyPropExpData.GetItemExpFunction = GetItemExpFunction;
		List<ISelectedData> selectedList = SelectedList;
		SelectableComponentData selectableComponentData = new SelectableComponentData();
		selectableComponentData.IsSingleSelected = false;
		selectableComponentData.OnChangeSelectedFunction = OnChangeSelectedFunction;
		selectableComponentData.MaxSelectedGridNum = ItemGridConsumeComponent.GetMaxCount();
		commonItemSelectViewOpenViewData.ItemDataBaseList = weaponExpItemList;
		commonItemSelectViewOpenViewData.SelectedDataList = selectedList ?? new List<ISelectedData>();
		commonItemSelectViewOpenViewData.ExpData = commonIntensifyPropExpData;
		commonItemSelectViewOpenViewData.SelectableComponentData = selectableComponentData;
		commonItemSelectViewOpenViewData.UseWayId = EFilterSortGroupId.UseWayWeaponStrength;
		UiManager.Instance.OpenView(EUiViewName.CommonItemSelectViewRight, commonItemSelectViewOpenViewData);
	}

	private void OnChangeSelectedFunction(List<ISelectedData> currentSelectedData, SelectableExpData expData)
	{
		SelectedList = currentSelectedData;
		CurrentExpData = expData;
		RefreshItemAndExp();
	}

	private void ItemClickFunction()
	{
		MaterialItemFunction(0, 0);
	}

	private void OnClickDeleteSelectFunction()
	{
		SelectedList = new List<ISelectedData>();
		RefreshItemAndExp();
	}

	private void OnClickAutoFunction(int qualityId)
	{
		List<ItemDataBase> weaponExpItemListUseToAuto = WeaponModel.Instance.GetWeaponExpItemListUseToAuto(WeaponInstance.GetIncId());
		List<ISelectedData> list = new List<ISelectedData>();
		int qualityIdByIndex = GetQualityIdByIndex(CurrentAutoQualityIndex.Value);
		foreach (ItemDataBase item2 in weaponExpItemListUseToAuto)
		{
			if (item2.GetQuality() <= qualityIdByIndex)
			{
				SelectedData item = new SelectedData
				{
					IncId = item2.GetUniqueId(),
					ItemId = item2.GetConfigId(),
					Count = item2.GetCount(),
					SelectedCount = 0
				};
				list.Add(item);
			}
		}
		if (list.Count == 0)
		{
			ScrollingTipsController.Instance.ShowTipsById("RoleNoMaterial");
			return;
		}
		int expDistanceToMax = CurrentExpData.GetExpDistanceToMax();
		int maxCount = ItemGridConsumeComponent.GetMaxCount();
		List<ISelectedData> selectedList = WeaponModel.Instance.AutoAddExpItem(expDistanceToMax, maxCount, list.ToArray(), GetItemExpFunction);
		SelectedList = selectedList;
		SelectedList.Sort((ISelectedData a, ISelectedData b) =>
		{
			bool flag = a.IncId > 0;
			bool flag2 = b.IncId > 0;
			return (flag != flag2) ? (flag ? 1 : (-1)) : 0;
		});
		RefreshItemAndExp();
	}

	private void OnClickItemReduce(int? incId, int? itemId)
	{
		for (int num = SelectedList.Count - 1; num >= 0; num--)
		{
			if (SelectedList[num].ItemId == itemId && SelectedList[num].IncId == incId)
			{
				SelectedList[num].SelectedCount--;
				if (SelectedList[num].SelectedCount == 0)
				{
					SelectedList.RemoveAt(num);
				}
			}
		}
		RefreshItemAndExp();
	}

	private void ConditionFunction(int index)
	{
		CurrentAutoQualityIndex = index;
		RefreshConditionText();
	}

	private void RefreshConditionText()
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		int qualityIdByIndex = GetQualityIdByIndex(CurrentAutoQualityIndex.Value);
		ItemGridConsumeComponent? itemGridConsumeComponent = ItemGridConsumeComponent;
		QualityInfo value = CommonConfig.Instance.GetItemQualityById(qualityIdByIndex).Value;
		itemGridConsumeComponent.RefreshConditionText(value.ConsumeFilterText);
	}

	private int GetQualityIdByIndex(int index)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		List<QualityInfo> itemQualityList = CommonConfig.Instance.GetItemQualityList();
		int index2 = MathUtils.Instance.Clamp(index, 0, itemQualityList.Count - 1);
		QualityInfo val = itemQualityList[index2];
		return val.Id;
	}

	private void RefreshItemAndExp()
	{
		int num = 0;
		ClearConsume();
		if (SelectedList != null)
		{
			for (int i = 0; i < SelectedList.Count; i++)
			{
				ISelectedData selectedData = SelectedList[i];
				TCommonMultipleConsumeData value = ConsumeList[i];
				value.ItemData = new InventoryDefine.GetItemData(selectedData.ItemId, selectedData.IncId);
				value.Count = selectedData.SelectedCount;
				ConsumeList[i] = value;
				num += GetItemExpFunction(selectedData) * selectedData.SelectedCount;
			}
		}
		int weaponExpItemListCost = WeaponModel.Instance.GetWeaponExpItemListCost(ConsumeList.ToArray());
		ItemGridConsumeComponent.UpdateComponent(2, weaponExpItemListCost, ConsumeList);
		CurrentExpData.UpdateExp(num);
		ExpComponent.Update(CurrentExpData);
		UpdateAttribute();
	}

	private void RefreshName()
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		WeaponConf value = WeaponInstance.GetWeaponConfig().Value;
		string weaponName = value.WeaponName;
		QualityInfo value2 = CSharpScript.Game.Module.Item.ItemConfig.Instance.GetQualityConfig(value.QualityId).Value;
		FColor color = FColor.FromHex(value2.DropColor);
		((UUIItem)GetText(4)).SetColor(color);
		GetText(4).ShowTextNew(weaponName);
	}

	private void ClearConsume()
	{
		for (int i = 0; i < ConsumeList.Count; i++)
		{
			TCommonMultipleConsumeData value = ConsumeList[i];
			value.ItemData = new InventoryDefine.GetItemData(0, 0);
			value.Count = 0;
			ConsumeList[i] = value;
		}
	}

	private void TurnToBreachView()
	{
		UiInteractLogReport.ReportSpaceKeyInteract(EUiInteractSpaceKeyType.WeaponLevelUp);
		CheckAndCloseItemHintViewNew();
		EventSystem.Instance.Emit(EEventName.WeaponCanGoBreach);
	}

	private void CheckAndCloseItemHintViewNew()
	{
		if (UiManager.Instance.IsViewOpen(EUiViewName.ItemHintViewNew))
		{
			UiManager.Instance.CloseView(EUiViewName.ItemHintViewNew);
		}
	}

	private void TryOpenItemHintView()
	{
		if (ReceiveItemList.Count > 0)
		{
			ItemHintViewNewData itemHintViewNewData = new ItemHintViewNewData();
			itemHintViewNewData.CheckPriorNext = () => ReceiveItemList.Count > 0;
			itemHintViewNewData.ShiftPriorItem = () =>
			{
				TItem tItem = ReceiveItemList[0];
				ReceiveItemList.RemoveAt(0);
				ItemRewardInfo itemRewardInfo = new ItemRewardInfo
				{
					ItemId = tItem.ItemData.ItemId,
					ItemCount = tItem.Count
				};
				CSharpScript.Game.Module.Inventory.ItemConfig itemConfigData = InventoryConfig.Instance.GetItemConfigData(tItem.ItemData.ItemId);
				itemRewardInfo.Quality = itemConfigData.QualityId;
				return itemRewardInfo;
			};
			itemHintViewNewData.TitleTextId = "Text_ItemReturnTitle_Text";
			UiManager.Instance.OpenView(EUiViewName.ItemHintViewNew, itemHintViewNewData);
		}
	}
}
