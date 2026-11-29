using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.Reward;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class CalabashLevelUpTabView : UiTabViewBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnCreateAsync_003Ed__16 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CalabashLevelUpTabView _003C_003E4__this;

		private Awaiter<UCurveFloat> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			CalabashLevelUpTabView calabashLevelUpTabView = _003C_003E4__this;
			try
			{
				Awaiter<UCurveFloat> val;
				if (num != 0)
				{
					val = new LoadAsyncPromise<UCurveFloat>(UiResourceConfig.Instance.GetResourcePath("CalabashCurve"), (EResourceLoadPriority)100).Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<UCurveFloat>, _003COnCreateAsync_003Ed__16>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				UCurveFloat result = val.GetResult();
				calabashLevelUpTabView.ItemCurve = result;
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

	private NoCircleAttachView<CalabashGridData, CalabashGrid>? NoCircleExhibitionView;

	private CalabashGridData[]? CalabashGridDataList;

	private GenericLayout<CalabashAttributeItem, CalabashAttributeData>? AttributeLayout;

	private readonly List<CalabashAttributeData> AttributeDataList = new List<CalabashAttributeData>();

	private readonly List<CalabashAttributeData> AttributeDataListPool = new List<CalabashAttributeData>();

	private GenericLayout<CalabashLevelUpRewardItemGrid, CalabashRewardItemData>? RewardLayout;

	private int AchieveStrengthItemNum;

	private readonly List<CalabashRewardItemData> RewardDataList = new List<CalabashRewardItemData>();

	private UCurveFloat? ItemCurve;

	private int CurrentSelectedLevel;

	private ECalabashAttributeDataType CurrentSelectDetailType = ECalabashAttributeDataType.Default;

	private bool NeedInitExhibition = true;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIButtonComponent)),
			(3, typeof(UUIText)),
			(4, typeof(UUIVerticalLayout)),
			(5, typeof(UUIHorizontalLayout)),
			(6, typeof(UUIButtonComponent)),
			(7, typeof(UUIItem)),
			(8, typeof(UUIItem)),
			(9, typeof(UUIText)),
			(10, typeof(UUIText)),
			(11, typeof(UUIText)),
			(12, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(6, new Action(OnRewardBtnClick)),
			(2, new Action(OnHelpBtnClick))
		};
	}

	private void OnHelpBtnClick()
	{
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.CalabashExpTipId);
		ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
	}

	protected override void AddEventListener()
	{
		EventSystem.Instance.Add(EEventName.GetCalabashReward, (Action)RefreshCalabash);
		EventSystem.Instance.Add<EUiViewName, int>(EEventName.CloseView, OnRewardViewClose);
	}

	protected override void RemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.GetCalabashReward, (Action)RefreshCalabash);
		EventSystem.Instance.Remove<EUiViewName, int>(EEventName.CloseView, OnRewardViewClose);
	}

	[AsyncStateMachine(typeof(_003COnCreateAsync_003Ed__16))]
	protected override UniTask OnCreateAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnCreateAsync_003Ed__16 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnCreateAsync_003Ed__16>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		CurrentSelectDetailType = ECalabashAttributeDataType.Default;
		NoCircleExhibitionView = new NoCircleAttachView<CalabashGridData, CalabashGrid>(((UActorComponent)GetItem(0)).GetOwner());
		UUIItem item = GetItem(1);
		item.SetUIActive(false);
		NoCircleExhibitionView.CreateItems(((UActorComponent)item).GetOwner(), 0f, InitGrid);
		RewardLayout = new GenericLayout<CalabashLevelUpRewardItemGrid, CalabashRewardItemData>((UUILayoutBase)(object)GetHorizontalLayout(5), CreateRewardItem);
		AttributeLayout = new GenericLayout<CalabashAttributeItem, CalabashAttributeData>((UUILayoutBase)(object)GetVerticalLayout(4), CreateAttributeItem);
	}

	private CalabashGrid InitGrid(AActor actor, int index, int showNum)
	{
		CalabashGrid calabashGrid = new CalabashGrid();
		calabashGrid.CreateThenShowByActor(actor);
		calabashGrid.ButtonFunction = MoveCalabashGrid;
		calabashGrid.CheckToggleCanClick = CheckToggleCanClick;
		calabashGrid.ItemCurve = ItemCurve;
		return calabashGrid;
	}

	private bool CheckToggleCanClick()
	{
		return !NoCircleExhibitionView.MovingState();
	}

	private CalabashLevelUpRewardItemGrid CreateRewardItem()
	{
		return new CalabashLevelUpRewardItemGrid();
	}

	private CalabashAttributeItem CreateAttributeItem()
	{
		return new CalabashAttributeItem();
	}

	protected override void OnBeforeShow()
	{
		RefreshNoCircleExhibitionView(NeedInitExhibition);
		NeedInitExhibition = false;
		RefreshCalabashPlayerInfo();
	}

	private void OnRewardBtnClick()
	{
		int calabashLevel = CalabashModel.Instance.GetCalabashLevel();
		List<int> list = new List<int>();
		for (int i = 0; i <= calabashLevel; i++)
		{
			if (CalabashModel.Instance.GetReceiveRewardStateByLevel(i) == ECalabashRewardState.CanReceive)
			{
				list.Add(i);
			}
		}
		CalabashController.Instance.RequestMultiCalabashLevelReward(list.ToArray());
	}

	private void OnRewardViewClose(EUiViewName viewName, int _)
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		//IL_014e: Unknown result type (might be due to invalid IL or missing references)
		if (viewName != EUiViewName.CommonRewardView)
		{
			return;
		}
		int value = ConfigCommonParamById.GetIntConfig("StrengthItemId").Value;
		if (AchieveStrengthItemNum == 0)
		{
			return;
		}
		Nullable itemConfig = InventoryConfig.Instance.GetItemConfig(value);
		if (!itemConfig.HasValue)
		{
			return;
		}
		ItemInfo value2 = itemConfig.Value;
		if (value2.Parameters() == null)
		{
			return;
		}
		int num = 0;
		value2 = itemConfig.Value;
		using (Dictionary<int, int>.Enumerator enumerator = value2.Parameters().GetEnumerator())
		{
			if (enumerator.MoveNext())
			{
				num = enumerator.Current.Value;
			}
		}
		if (num == 0)
		{
			return;
		}
		Nullable config = ConfigPropRewardConfById.GetConfig(num, true);
		if (!config.HasValue)
		{
			return;
		}
		float num2 = 0f;
		PropRewardConf value3 = config.Value;
		ConfigPropValue[] array = value3.Props();
		for (int i = 0; i < array.Length; i++)
		{
			ConfigPropValue val = array[i];
			if (val.Id == 69)
			{
				num2 = val.Value * (float)AchieveStrengthItemNum;
				break;
			}
		}
		if (num2 != 0f)
		{
			int num3 = (int)FormationAttributeController.Instance.GetBaseMax(EFormationAttributeId.Strength);
			Nullable propertyIndexInfo = PropertyIndexConfig.Instance.GetPropertyIndexInfo(69);
			AttributeInfo attributeInfo = new AttributeInfo();
			PropertyIndex value4 = propertyIndexInfo.Value;
			attributeInfo.Name = value4.Name;
			value4 = propertyIndexInfo.Value;
			attributeInfo.IconPath = value4.Icon;
			attributeInfo.ShowArrow = true;
			attributeInfo.PreText = Math.Floor((double)((float)num3 - num2) / 100.0).ToString();
			attributeInfo.CurText = Math.Floor((double)num3 / 100.0).ToString();
			AttributeInfo item = attributeInfo;
			LevelUpSuccessAttributeData data = new LevelUpSuccessAttributeData
			{
				Title = "PrefabTextItem_HuluStaminaUp_Text",
				StrengthUpgradeData = new StrengthUpgradeData
				{
					AttributeId = EFormationAttributeId.Strength,
					SingleStrengthValue = ConfigCommonParamById.GetIntConfig("SingleStrengthValue").Value,
					MaxSingleStrengthItemCount = ConfigCommonParamById.GetIntConfig("MaxSingleStrengthItemCount").Value,
					MaxStrength = num3
				},
				AttributeInfo = new List<IAttributeInfo> { item }
			};
			RoleLevelUpSuccessController.Instance.OpenSuccessAttributeView(data);
			RefreshStrengthItemNum();
		}
	}

	private void MoveCalabashGrid(int showIndex)
	{
		CurrentSelectedLevel = showIndex;
		if (NoCircleExhibitionView.GetCurrentSelectIndex() != showIndex)
		{
			NoCircleExhibitionView.AttachToIndex(showIndex);
		}
		OnSelectedLevelChange();
	}

	private void OnSelectedLevelChange()
	{
		RefreshSelectedLevelInfo();
		RefreshStrengthItemNum();
	}

	private void RefreshSelectedLevelInfo()
	{
		RefreshReward();
		RefreshButtonState();
		RefreshAttribute();
	}

	private void RefreshCalabashPlayerInfo()
	{
		int calabashLevel = CalabashModel.Instance.GetCalabashLevel();
		LguiUtil.Instance.SetLocalTextNew(GetText(10), "PrefabTextItem_HuluCurrentLv_Text", new _003C_003Ez__ReadOnlySingleElementList<object>(calabashLevel));
		int calabashAllSchedule = CalabashModel.Instance.GetCalabashAllSchedule();
		int calabashOwnSchedule = CalabashModel.Instance.GetCalabashOwnSchedule();
		LguiUtil.Instance.SetLocalTextNew(GetText(11), "Phanton_CollectNum", new _003C_003Ez__ReadOnlyArray<object>(new object[2] { calabashOwnSchedule, calabashAllSchedule }));
		RefreshExpText(calabashLevel);
	}

	private void RefreshReward()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		CalabashLevel value = CalabashConfig.Instance.GetCalabashConfigByLevel(CurrentSelectedLevel).Value;
		int rewardId = value.RewardId;
		if (rewardId <= 0)
		{
			RewardLayout?.SetActive(bActive: false);
			GetItem(12).SetUIActive(true);
			return;
		}
		Dictionary<int, int>? dropPackagePreview = RewardConfig.Instance.GetDropPackagePreview(rewardId);
		RewardLayout?.SetActive(bActive: true);
		GetItem(12).SetUIActive(false);
		ECalabashRewardState receiveRewardStateByLevel = CalabashModel.Instance.GetReceiveRewardStateByLevel(CurrentSelectedLevel);
		int num = 0;
		foreach (KeyValuePair<int, int> item in dropPackagePreview)
		{
			CalabashRewardItemData calabashRewardItemData = null;
			if (num < RewardDataList.Count)
			{
				calabashRewardItemData = RewardDataList[num];
			}
			else
			{
				calabashRewardItemData = new CalabashRewardItemData();
				RewardDataList.Add(calabashRewardItemData);
			}
			calabashRewardItemData.ReceiveState = receiveRewardStateByLevel;
			calabashRewardItemData.ItemData = new TItem(new InventoryDefine.GetItemData(item.Key, 0), item.Value);
			num++;
		}
		RewardLayout?.RefreshByData(RewardDataList);
	}

	private void RefreshStrengthItemNum()
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		AchieveStrengthItemNum = 0;
		int value = ConfigCommonParamById.GetIntConfig("StrengthItemId").Value;
		int calabashLevel = CalabashModel.Instance.GetCalabashLevel();
		for (int i = 0; i <= calabashLevel; i++)
		{
			if (CalabashModel.Instance.GetReceiveRewardStateByLevel(i) != ECalabashRewardState.CanReceive)
			{
				continue;
			}
			CalabashLevel value2 = CalabashConfig.Instance.GetCalabashConfigByLevel(i).Value;
			int rewardId = value2.RewardId;
			if (rewardId <= 0)
			{
				continue;
			}
			foreach (KeyValuePair<int, int> item in RewardConfig.Instance.GetDropPackagePreview(rewardId))
			{
				if (value == item.Key)
				{
					AchieveStrengthItemNum += item.Value;
					break;
				}
			}
		}
	}

	private void RefreshButtonState()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		ECalabashRewardState receiveRewardStateByLevel = CalabashModel.Instance.GetReceiveRewardStateByLevel(CurrentSelectedLevel);
		((ULGUIBehaviour)GetButton(6)).RootUIComp.Get().SetUIActive(receiveRewardStateByLevel == ECalabashRewardState.CanReceive);
		GetItem(8).SetUIActive(receiveRewardStateByLevel == ECalabashRewardState.CantReceive);
		GetItem(7).SetUIActive(receiveRewardStateByLevel == ECalabashRewardState.HasReceived);
		if (receiveRewardStateByLevel == ECalabashRewardState.CantReceive)
		{
			UUIText text = GetText(9);
			if (CalabashGridDataList[CurrentSelectedLevel].HasOverFlowExpReach)
			{
				CalabashLevel value = CalabashConfig.Instance.GetCalabashConfigByLevel(CurrentSelectedLevel).Value;
				Nullable config = ConfigConditionGroupById.GetConfig(value.LevelUpCondition, true);
				LguiUtil instance = LguiUtil.Instance;
				ConditionGroup value2 = config.Value;
				instance.SetLocalTextNew(text, value2.HintText);
			}
			else
			{
				LguiUtil.Instance.SetLocalTextNew(text, "PrefabTextItem_HuluLvNotEnough_Text");
			}
		}
	}

	private void RefreshAttribute()
	{
		ClearAttributeData();
		CreateBasicAbsorptionData();
		CreateUpAbsorptionData();
		CreateLowCostAbsorptionData();
		CreateMaxQualityData();
		CreateMaxCostData();
		foreach (CalabashAttributeData attributeData in AttributeDataList)
		{
			attributeData.ClickCallBack = OnClickDetailItem;
			attributeData.CurrentSelect = CurrentSelectDetailType == attributeData.Type;
			attributeData.CurrentSelectLevel = CurrentSelectedLevel;
		}
		AttributeLayout?.RefreshByData(AttributeDataList);
	}

	private void CreateBasicAbsorptionData()
	{
		int calabashLevel = CalabashModel.Instance.GetCalabashLevel();
		bool flag = calabashLevel >= CurrentSelectedLevel;
		CalabashAttributeData attributeData = GetAttributeData();
		attributeData.Type = ECalabashAttributeDataType.BasicAbsorption;
		attributeData.Name = "PrefabTextItem_1948060625_Text";
		attributeData.IsCost = false;
		attributeData.IsUp = false;
		int catchGainByLevel = CalabashModel.Instance.GetCatchGainByLevel(CurrentSelectedLevel);
		attributeData.Value = new TableTextArgNew("Text_ExplorationDegree_Text", new _003C_003Ez__ReadOnlySingleElementList<object>(Math.Ceiling((double)catchGainByLevel / 10.0).ToString()));
		attributeData.IsToggleRaycast = false;
		if (!flag)
		{
			int catchGainByLevel2 = CalabashModel.Instance.GetCatchGainByLevel(calabashLevel);
			attributeData.IsUp = catchGainByLevel > catchGainByLevel2;
		}
	}

	private void CreateUpAbsorptionData()
	{
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_0182: Unknown result type (might be due to invalid IL or missing references)
		//IL_0187: Unknown result type (might be due to invalid IL or missing references)
		int calabashLevel = CalabashModel.Instance.GetCalabashLevel();
		Nullable val = CalabashConfig.Instance?.GetCalabashConfigByLevel(calabashLevel);
		if (!val.HasValue)
		{
			Log.Instance.Error((ELogModule)161, (ELogAuthor)88, "找不到对应等级的配置信息", new ReadOnlySpan<(string, object)>(("curLevel", (object)calabashLevel)));
			return;
		}
		Nullable val2 = CalabashConfig.Instance?.GetCalabashConfigByLevel(CurrentSelectedLevel);
		bool flag = calabashLevel >= CurrentSelectedLevel;
		if (!val2.HasValue)
		{
			Log.Instance.Error((ELogModule)161, (ELogAuthor)88, "找不到对应等级的配置信息", new ReadOnlySpan<(string, object)>(("CurrentSelectedLevel", (object)CurrentSelectedLevel)));
			return;
		}
		CalabashAttributeData attributeData = GetAttributeData();
		attributeData.Type = ECalabashAttributeDataType.UpAbsorption;
		attributeData.Name = ECalabashTxt.UpAbsorptionTargetAdvanced.ToString();
		attributeData.IsCost = false;
		attributeData.IsUp = false;
		attributeData.IsToggleRaycast = true;
		int catchGainByLevel = CalabashModel.Instance.GetCatchGainByLevel(CurrentSelectedLevel);
		CalabashLevel value = val2.Value;
		int tempCatchGain = value.TempCatchGain;
		if (tempCatchGain <= catchGainByLevel)
		{
			attributeData.Value = new TableTextArgNew("PrefabTextItem_HuluTempCatchGainDisable_Text");
			return;
		}
		attributeData.Value = new TableTextArgNew("Text_ExplorationDegree_Text", new _003C_003Ez__ReadOnlySingleElementList<object>(Math.Ceiling((double)tempCatchGain / 10.0).ToString()));
		if (!flag)
		{
			value = val.Value;
			int tempCatchGain2 = value.TempCatchGain;
			attributeData.IsUp = tempCatchGain > tempCatchGain2;
		}
	}

	private void CreateLowCostAbsorptionData()
	{
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		Nullable val = CalabashConfig.Instance?.GetCalabashConfigByLevel(CurrentSelectedLevel);
		if (!val.HasValue)
		{
			Log.Instance.Error((ELogModule)161, (ELogAuthor)88, "找不到对应等级的配置信息", new ReadOnlySpan<(string, object)>(("CurrentSelectedLevel", (object)CurrentSelectedLevel)));
			return;
		}
		CalabashLevel value = val.Value;
		int lowCostTempCatchGain = value.LowCostTempCatchGain;
		if (lowCostTempCatchGain > 0)
		{
			CalabashAttributeData attributeData = GetAttributeData();
			attributeData.Type = ECalabashAttributeDataType.LowCostUpAbsorption;
			attributeData.Name = ECalabashTxt.UpAbsorptionTargetJunior.ToString();
			attributeData.IsCost = false;
			attributeData.IsUp = false;
			attributeData.IsToggleRaycast = true;
			attributeData.Value = new TableTextArgNew("Text_ExplorationDegree_Text", new _003C_003Ez__ReadOnlySingleElementList<object>(Math.Ceiling((double)lowCostTempCatchGain / 10.0).ToString()));
		}
	}

	private void CreateMaxQualityData()
	{
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		int calabashLevel = CalabashModel.Instance.GetCalabashLevel();
		Nullable val = CalabashConfig.Instance?.GetCalabashConfigByLevel(calabashLevel);
		if (!val.HasValue)
		{
			Log.Instance.Error((ELogModule)161, (ELogAuthor)88, "找不到对应等级的配置信息", new ReadOnlySpan<(string, object)>(("curLevel", (object)calabashLevel)));
			return;
		}
		Nullable val2 = CalabashConfig.Instance?.GetCalabashConfigByLevel(CurrentSelectedLevel);
		bool flag = calabashLevel >= CurrentSelectedLevel;
		if (!val2.HasValue)
		{
			Log.Instance.Error((ELogModule)161, (ELogAuthor)88, "找不到对应等级的配置信息", new ReadOnlySpan<(string, object)>(("CurrentSelectedLevel", (object)CurrentSelectedLevel)));
			return;
		}
		CalabashAttributeData attributeData = GetAttributeData();
		attributeData.Type = ECalabashAttributeDataType.MaxQuality;
		attributeData.Name = "PrefabTextItem_3681645418_Text";
		attributeData.IsCost = false;
		attributeData.IsUp = false;
		CalabashLevel value = val2.Value;
		string qualityDescription = value.QualityDescription;
		attributeData.Value = new TableTextArgNew(qualityDescription);
		if (!flag)
		{
			value = val.Value;
			string qualityDescription2 = value.QualityDescription;
			attributeData.IsUp = qualityDescription != qualityDescription2;
		}
		attributeData.IsToggleRaycast = true;
	}

	private void CreateMaxCostData()
	{
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		int calabashLevel = CalabashModel.Instance.GetCalabashLevel();
		Nullable val = CalabashConfig.Instance?.GetCalabashConfigByLevel(calabashLevel);
		if (!val.HasValue)
		{
			Log.Instance.Error((ELogModule)161, (ELogAuthor)88, "找不到对应等级的配置信息", new ReadOnlySpan<(string, object)>(("curLevel", (object)calabashLevel)));
			return;
		}
		Nullable val2 = CalabashConfig.Instance?.GetCalabashConfigByLevel(CurrentSelectedLevel);
		bool flag = calabashLevel >= CurrentSelectedLevel;
		if (!val2.HasValue)
		{
			Log.Instance.Error((ELogModule)161, (ELogAuthor)88, "找不到对应等级的配置信息", new ReadOnlySpan<(string, object)>(("CurrentSelectedLevel", (object)CurrentSelectedLevel)));
			return;
		}
		CalabashAttributeData attributeData = GetAttributeData();
		attributeData.Type = ECalabashAttributeDataType.MaxCost;
		attributeData.Name = "PrefabTextItem_HuluCostLimit_Text";
		attributeData.IsCost = true;
		attributeData.IsUp = false;
		CalabashLevel value = val2.Value;
		int num = (attributeData.CostCount = value.Cost);
		if (!flag)
		{
			value = val.Value;
			int cost = value.Cost;
			attributeData.IsUp = num > cost;
		}
		attributeData.IsToggleRaycast = false;
	}

	private void ClearAttributeData()
	{
		foreach (CalabashAttributeData attributeData in AttributeDataList)
		{
			AttributeDataListPool.Add(attributeData);
		}
		AttributeDataList.Clear();
	}

	private CalabashAttributeData GetAttributeData()
	{
		CalabashAttributeData calabashAttributeData = null;
		if (AttributeDataListPool.Count > 0)
		{
			calabashAttributeData = AttributeDataListPool[0];
			AttributeDataListPool.RemoveAt(0);
		}
		if (calabashAttributeData == null)
		{
			calabashAttributeData = new CalabashAttributeData();
		}
		AttributeDataList.Add(calabashAttributeData);
		return calabashAttributeData;
	}

	private void OnClickDetailItem(CalabashAttributeData data)
	{
		CurrentSelectDetailType = ((data.Type == CurrentSelectDetailType) ? ECalabashAttributeDataType.Default : data.Type);
		RefreshAttribute();
	}

	private void RefreshCalabash()
	{
		RefreshNoCircleExhibitionView();
		RefreshSelectedLevelInfo();
		RefreshCalabashPlayerInfo();
	}

	public override UUIItem[]? GetGuideUiItemAndUiItemForShowEx(string[] configParams)
	{
		if (configParams.Length != 1 && int.TryParse(configParams[0], out var _))
		{
			Log.Instance.Error((ELogModule)52, (ELogAuthor)54, "聚焦引导extraParam项配置有误", new ReadOnlySpan<(string, object)>(("configParams", (object)configParams)));
			return null;
		}
		UUIItem val = AttributeLayout?.GetItemByIndex(int.Parse(configParams[0]));
		if (val != null)
		{
			return new UUIItem[2] { val, val };
		}
		return null;
	}

	private void RefreshNoCircleExhibitionView(bool isInit = false)
	{
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		int calabashLevel = CalabashModel.Instance.GetCalabashLevel();
		int currentExp = CalabashModel.Instance.GetCurrentExp();
		int calabashMaxLevel = CalabashModel.Instance.GetCalabashMaxLevel();
		if (CalabashGridDataList == null)
		{
			CalabashGridDataList = new CalabashGridData[calabashMaxLevel + 1];
		}
		int num = 0;
		for (int i = 0; i <= calabashMaxLevel; i++)
		{
			CalabashLevel value = CalabashConfig.Instance.GetCalabashConfigByLevel(i).Value;
			int levelUpExp = value.LevelUpExp;
			int num2 = 0;
			int num3 = 0;
			if (i < calabashLevel)
			{
				num2 = levelUpExp;
				num3 = levelUpExp;
			}
			else
			{
				num2 = Math.Min(levelUpExp, currentExp - num);
				num3 = 0;
				num += levelUpExp;
			}
			CalabashGridData calabashGridData = CalabashGridDataList[i];
			if (calabashGridData == null)
			{
				calabashGridData = new CalabashGridData();
				CalabashGridDataList[i] = calabashGridData;
			}
			calabashGridData.Level = i;
			calabashGridData.OverFlowExp = num2;
			calabashGridData.LimitExp = num3;
			calabashGridData.MaxExp = levelUpExp;
			calabashGridData.IsMaxLevel = i == calabashMaxLevel;
			if (i == 0)
			{
				calabashGridData.HasOverFlowExpReach = true;
				continue;
			}
			CalabashGridData calabashGridData2 = CalabashGridDataList[i - 1];
			calabashGridData.HasOverFlowExpReach = calabashGridData2.OverFlowExp == calabashGridData2.MaxExp;
		}
		if (isInit)
		{
			NoCircleExhibitionView.ReloadView(CalabashGridDataList.Length, CalabashGridDataList);
			NoCircleExhibitionView.AttachToIndex(calabashLevel, force: true);
			return;
		}
		foreach (CalabashGrid item in NoCircleExhibitionView.GetItems())
		{
			item.SetData(CalabashGridDataList);
			item.RefreshItem();
		}
	}

	private void RefreshExpText(int curLevel)
	{
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		int calabashMaxLevel = CalabashModel.Instance.GetCalabashMaxLevel();
		if (curLevel >= calabashMaxLevel)
		{
			LguiUtil.Instance.TrySetLocalTextNew(GetText(3), "DataBankLevelTips_Max");
			return;
		}
		int currentExp = CalabashModel.Instance.GetCurrentExp();
		Nullable calabashConfigByLevel = CalabashConfig.Instance.GetCalabashConfigByLevel(curLevel);
		int? num;
		if (!calabashConfigByLevel.HasValue)
		{
			num = null;
		}
		else
		{
			CalabashLevel valueOrDefault = calabashConfigByLevel.GetValueOrDefault();
			num = valueOrDefault.LevelUpExp;
		}
		int? num2 = num;
		LguiUtil.Instance.SetLocalTextNew(GetText(3), "CalabashLevelUpTabView_ExpText", new _003C_003Ez__ReadOnlyArray<object>(new object[2]
		{
			currentExp.ToString(),
			num2.ToString()
		}));
	}
}
