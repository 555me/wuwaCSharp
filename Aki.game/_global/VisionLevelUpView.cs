using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using CSharpScript.Game.Module.GenericPrompt;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.Item;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class VisionLevelUpView : UiTabViewBase
{
	private enum EComponent
	{
		ExpItem = 0,
		AttributeItem = 1,
		ConsumeItem = 2,
		SubAttributeItem = 3,
		VisionName = 4,
		LockToggle = 5,
		DeprecateToggle = 6,
		VisionIdentifyLayOutItem = 9,
		VisionIdentifyCostItem = 10,
		MaxLevelTips = 11,
		MaxLevelTipsText = 12
	}

	private enum EStrengthBtnState
	{
		Strength,
		Identify,
		StrengthAndIdentify,
		MaxLevelOnlyIdentify,
		MaxLevelNoIdentify,
		MaxLevelAndIdentify
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCheckCanLevelUp_003Ed__44 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public VisionLevelUpView _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			VisionLevelUpView visionLevelUpView = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_007a;
				}
				if (visionLevelUpView.CheckSelectedMat() && visionLevelUpView.CheckEnoughMoney())
				{
					val = visionLevelUpView.CheckIdentify().GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CCheckCanLevelUp_003Ed__44>(ref val, ref this);
						return;
					}
					goto IL_007a;
				}
				goto end_IL_000e;
				IL_007a:
				if (val.GetResult())
				{
					visionLevelUpView.LevelUpClick();
				}
				end_IL_000e:;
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__20 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public VisionLevelUpView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_016e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0173: Unknown result type (might be due to invalid IL or missing references)
			//IL_017a: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0200: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0132: Unknown result type (might be due to invalid IL or missing references)
			//IL_0137: Unknown result type (might be due to invalid IL or missing references)
			//IL_013b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0140: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0154: Unknown result type (might be due to invalid IL or missing references)
			//IL_0155: Unknown result type (might be due to invalid IL or missing references)
			//IL_01dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_01de: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			VisionLevelUpView visionLevelUpView = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				CommonMultipleConsumeFunction consumeFunction;
				switch (num)
				{
				default:
					visionLevelUpView.LevelUpIdentifyComponent = new LevelUpIdentifyComponent(visionLevelUpView.GetItem(3));
					val2 = visionLevelUpView.LevelUpIdentifyComponent.Init(visionLevelUpView.GetViewName());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__20>(ref val, ref this);
						return;
					}
					goto IL_0095;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0095;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0189;
				case 2:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_0189:
					val.GetResult();
					visionLevelUpView.ItemGridConsumeComponent.SetActive(visibility: true);
					visionLevelUpView.VisionMainAttributeComponent = new VisionMainAttributeComponent();
					val2 = visionLevelUpView.VisionMainAttributeComponent.CreateByActorAsync(((UActorComponent)visionLevelUpView.GetItem(1)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__20>(ref val, ref this);
						return;
					}
					break;
					IL_0095:
					val.GetResult();
					consumeFunction = new CommonMultipleConsumeFunction
					{
						StrengthFunction = visionLevelUpView.OnClickStrengthBtn,
						MaterialItemFunction = visionLevelUpView.MaterialItemFunction,
						ItemClickFunction = visionLevelUpView.ItemClickFunction,
						ReduceItemFunction = visionLevelUpView.OnClickItemReduce,
						AutoFunction = visionLevelUpView.OnClickAutoFunction,
						DeleteSelectFunction = visionLevelUpView.OnClickDeleteSelectFunction
					};
					visionLevelUpView.ItemGridConsumeComponent = new ItemGridConsumeComponent(visionLevelUpView.GetItem(2), consumeFunction, EUiViewName.VisionLevelUpView, needSettingComponent: true);
					val2 = visionLevelUpView.ItemGridConsumeComponent.Init();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__20>(ref val, ref this);
						return;
					}
					goto IL_0189;
				}
				val.GetResult();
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

	private ItemGridConsumeComponent? ItemGridConsumeComponent;

	private int CurrentVisionUniqueId;

	private int CurrentAddLevel;

	private List<ISelectedData> CurrentSelectedMat = new List<ISelectedData>();

	private List<TCommonMultipleConsumeData>? ConsumeList;

	private SelectableExpData? CurrentExpData;

	private VisionMainAttributeComponent? VisionMainAttributeComponent;

	private LevelUpIdentifyComponent? LevelUpIdentifyComponent;

	private int CurrentAutoQualityIndex;

	private bool EventRegistState;

	private VisionNameText? VisionNameText;

	private bool AnimateState;

	private MediumItemGrid? ItemGridVariantSelect;

	private int TargetIdentifyNum;

	private EStrengthBtnState? BtnState;

	private EConfirmBoxConfigId? IdentifyConfirmBoxConfigId;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIText)),
			(5, typeof(UUIExtendToggle)),
			(6, typeof(UUIExtendToggle)),
			(9, typeof(UUIItem)),
			(10, typeof(UUIItem)),
			(11, typeof(UUIItem)),
			(12, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(5, new Action<EToggleState>(OnClickLockToggle)),
			(6, new Action<EToggleState>(OnClickDeprecateToggle))
		};
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__20))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__20 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__20>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		ExpComponent = new ExpComponent(GetItem(0));
		ExpComponent.Init();
		ExpComponent.SetLevelFormatText("VisionLevel");
		ExpComponent.BindPlayCompleteCallBack(OnTweenComplete);
		ItemGridConsumeComponent.InitFilter(EItemGridConsumeLocalDropDown.VisionLevelUp, ConditionFunction);
		ItemGridConsumeComponent.SetConsumeTexture(2);
		ItemGridConsumeComponent.SetSettingButtonVisible(bVisible: true);
		ItemGridConsumeComponent.BindSettingButtonRedDot(ERedDotName.VisionLevelUpSetting);
		ItemGridConsumeComponent.SetSettingButtonClickCallBack(() =>
		{
			RedDotBase redDot = RedDotModel.Instance.GetRedDot(ERedDotName.VisionLevelUpSetting);
			if (redDot != null && redDot.IsRedDotActive())
			{
				PhantomBattleController.Instance.RecordVisionLevelUpSettingRedDot();
			}
			UiManager.Instance.OpenView(EUiViewName.VisionLevelUpSettingPopView);
		});
		int maxCount = ItemGridConsumeComponent.GetMaxCount();
		ConsumeList = new List<TCommonMultipleConsumeData>(maxCount);
		for (int num = 0; num < maxCount; num++)
		{
			ConsumeList.Add(new TCommonMultipleConsumeData(new InventoryDefine.GetItemData(0, 0), 0));
		}
		VisionNameText = new VisionNameText(GetText(4));
	}

	private void ConditionFunction(int index)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		CurrentAutoQualityIndex = index;
		QualityInfo val = CommonConfig.Instance.GetItemQualityList()[CurrentAutoQualityIndex];
		int id = val.Id;
		ItemGridConsumeComponent? itemGridConsumeComponent = ItemGridConsumeComponent;
		val = CommonConfig.Instance.GetItemQualityById(id).Value;
		itemGridConsumeComponent.RefreshConditionText(val.ConsumeFilterText);
	}

	private void OnTweenComplete(bool isFinish)
	{
		if (isFinish)
		{
			UiLayer.Instance.SetShowMaskLayer("PhantomLevelUp", show: false);
			AnimateState = false;
			SelectableExpData expData = (CurrentExpData = GetCurrentExpData());
			ExpComponent.UpdateInitState(expData);
		}
	}

	private void ShowLevelSuccessView()
	{
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Expected Obj, but got Unknown
		LevelUpPastVisionData cachePhantomLevelUpData = PhantomBattleModel.Instance.GetCachePhantomLevelUpData();
		PhantomBattleData phantomItemDataByUniqueId = PhantomBattleController.Instance.GetPhantomItemDataByUniqueId(CurrentVisionUniqueId);
		if (phantomItemDataByUniqueId == null)
		{
			return;
		}
		int phantomLevel = phantomItemDataByUniqueId.GetPhantomLevel();
		if (cachePhantomLevelUpData == null || (cachePhantomLevelUpData.Level == phantomLevel && (cachePhantomLevelUpData.SubProp?.Count ?? 0) >= phantomItemDataByUniqueId.GetPhantomSubProp().Count))
		{
			return;
		}
		int visionLevelUpDelay = PhantomBattleConfig.Instance.GetVisionLevelUpDelay();
		TimerSystem.GameplayTimeInstance.Delay((TTimerAction)((float _) =>
		{
			UiModelBase uiModelBase = UiSceneManager.Instance.GetVisionSkeletalHandle()?.Model;
			if (uiModelBase != null)
			{
				UiModelUtil.Instance.SetRenderingMaterial(uiModelBase, "VisionStepupController");
			}
			ILevelUpSuccessAttributeData levelUpSuccessData = PhantomBattleModel.Instance.GetLevelUpSuccessData(CurrentVisionUniqueId);
			levelUpSuccessData.ClickFunction = () =>
			{
				UiInteractLogReport.ReportSpaceKeyInteract(EUiInteractSpaceKeyType.VisionLevelUp);
				CheckAndCloseItemHintViewNew();
			};
			RoleLevelUpSuccessController.Instance.OpenSuccessAttributeView(levelUpSuccessData);
			ItemHintViewNewData param = new ItemHintViewNewData
			{
				CheckPriorNext = () => PhantomBattleModel.Instance.GetTempSaveItemList().Length != 0,
				ShiftPriorItem = () =>
				{
					TItem? tItem = PhantomBattleModel.Instance.ShiftTempSaveItemList();
					if (tItem.HasValue)
					{
						ItemRewardInfo itemRewardInfo = new ItemRewardInfo
						{
							ItemId = tItem.Value.ItemData.ItemId,
							ItemCount = tItem.Value.Count
						};
						CSharpScript.Game.Module.Inventory.ItemConfig itemConfigData = InventoryConfig.Instance.GetItemConfigData(tItem.Value.ItemData.ItemId);
						itemRewardInfo.Quality = itemConfigData.QualityId;
						return itemRewardInfo;
					}
					return new ItemRewardInfo();
				},
				TitleTextId = "Text_ItemReturnTitle_Text"
			};
			UiManager.Instance.OpenView(EUiViewName.ItemHintViewNew, param);
		}), (float)visionLevelUpDelay, (Stat)null, (string)null, true, 1f);
	}

	private void CheckAndCloseItemHintViewNew()
	{
		if (UiManager.Instance.IsViewOpen(EUiViewName.ItemHintViewNew))
		{
			UiManager.Instance.CloseView(EUiViewName.ItemHintViewNew);
		}
	}

	private void OnPhantomInfoUpdate()
	{
		CurrentSelectedMat.Clear();
		ClearConsume();
		ItemGridConsumeComponent.UpdateComponent(2, 0, ConsumeList);
		CurrentAddLevel = 0;
		PlayExpTween();
		RefreshItemGridConsume();
		RefreshAttributePreview();
		ShowLevelSuccessView();
	}

	private void PlayExpTween()
	{
		if (CurrentExpData.GetCurrentAddExp() > 0f)
		{
			UiLayer.Instance.SetShowMaskLayer("PhantomLevelUp", show: true);
			AnimateState = true;
			ExpComponent.PlayExpTween(CurrentExpData);
		}
	}

	private void OnItemFuncValueChange(int uniqueId)
	{
		if (uniqueId == CurrentVisionUniqueId)
		{
			RefreshToggleState();
		}
	}

	private void OnVisionLevelUpMaterialPutInModeChange()
	{
		RefreshPutInModeState();
	}

	private void OnVisionLevelUpIdentifyChange()
	{
		RefreshItemAndExp();
	}

	private void SetUniqueId(int uniqueId)
	{
		CurrentVisionUniqueId = uniqueId;
		SelectableExpData currentExpData = GetCurrentExpData();
		ExpComponent.UpdateInitState(currentExpData);
		OnChangeSelectedFunction(new List<ISelectedData>(), currentExpData);
	}

	private SelectableExpData GetCurrentExpData()
	{
		CommonIntensifyPropExpData commonIntensifyPropExpData = new CommonIntensifyPropExpData();
		PhantomBattleData phantomItemDataByUniqueId = PhantomBattleController.Instance.GetPhantomItemDataByUniqueId(CurrentVisionUniqueId);
		if (phantomItemDataByUniqueId == null)
		{
			return SelectableExpData.PhraseData(commonIntensifyPropExpData);
		}
		commonIntensifyPropExpData.CurrentExp = phantomItemDataByUniqueId.GetExp();
		commonIntensifyPropExpData.CurrentLevel = phantomItemDataByUniqueId.GetPhantomLevel();
		commonIntensifyPropExpData.CurrentMaxLevel = PhantomBattleController.Instance.GetMaxLevel(CurrentVisionUniqueId);
		commonIntensifyPropExpData.MaxExpFunction = MaxExpFunction;
		return SelectableExpData.PhraseData(commonIntensifyPropExpData);
	}

	protected override void OnBeforeShow()
	{
		EventSystem.Instance.Add(EEventName.PhantomLevelUp, (Action)OnPhantomInfoUpdate);
		EventSystem.Instance.Add<int>(EEventName.OnItemFuncValueChange, OnItemFuncValueChange);
		EventSystem.Instance.Add(EEventName.OnVisionLevelUpMaterialPutInModeChange, (Action)OnVisionLevelUpMaterialPutInModeChange);
		EventSystem.Instance.Add(EEventName.OnVisionLevelUpIdentifyChange, (Action)OnVisionLevelUpIdentifyChange);
		EventRegistState = true;
		CurrentVisionUniqueId = (int)(ExtraParams ?? ((object)0));
		CurrentAddLevel = 0;
		SetUniqueId(CurrentVisionUniqueId);
		RefreshName();
		RefreshToggleState();
		RefreshPutInModeState();
	}

	private void RefreshName()
	{
		PhantomBattleData phantomItemDataByUniqueId = PhantomBattleController.Instance.GetPhantomItemDataByUniqueId(CurrentVisionUniqueId);
		if (phantomItemDataByUniqueId != null)
		{
			VisionNameText.Update(phantomItemDataByUniqueId);
		}
	}

	private void RefreshAttributePreview()
	{
		PhantomBattleData phantomItemDataByUniqueId = PhantomBattleController.Instance.GetPhantomItemDataByUniqueId(CurrentVisionUniqueId);
		if (phantomItemDataByUniqueId != null)
		{
			List<AttrListScrollData> levelUpPreviewData = phantomItemDataByUniqueId.GetLevelUpPreviewData(phantomItemDataByUniqueId.GetPhantomLevel() + CurrentAddLevel);
			VisionMainAttributeComponent.Update(levelUpPreviewData.ToArray());
			List<VisionSubPropData> levelSubPropPreviewData = phantomItemDataByUniqueId.GetLevelSubPropPreviewData(phantomItemDataByUniqueId.GetPhantomLevel(), phantomItemDataByUniqueId.GetPhantomLevel() + CurrentAddLevel);
			VisionSubPropData[] array = new VisionSubPropData[levelSubPropPreviewData.Count];
			for (int i = 0; i < levelSubPropPreviewData.Count; i++)
			{
				array[i] = levelSubPropPreviewData[i];
			}
			LevelUpIdentifyComponent.Update(array, ifPreCache: false);
			LevelUpIdentifyComponent.GetRootItem().SetUIActive(levelSubPropPreviewData.Count > 0);
		}
	}

	private void RefreshToggleState()
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		AttributeItemData attributeItemData = InventoryModel.Instance.GetAttributeItemData(CurrentVisionUniqueId);
		if (attributeItemData != null)
		{
			EToggleState val = (EToggleState)(!attributeItemData.GetIsLock());
			GetExtendToggle(5).SetToggleState(val, false, false, false);
			EToggleState val2 = (EToggleState)(attributeItemData.GetIsDeprecated() ? 1 : 0);
			GetExtendToggle(6).SetToggleState(val2, false, false, false);
		}
	}

	private void RefreshPutInModeState()
	{
		string textId = ((PhantomBattleModel.Instance.GetVisionLevelUpMaterialPutInMode() == EVisionLevelUpMaterialPutInMode.AllIn) ? "Text_QuickInsertion_Text" : "Text_StageInsertion_Text");
		ItemGridConsumeComponent?.UpdateAutoSelectTextByTextId(textId);
	}

	private bool CheckEnableIdentify(PhantomDataBase data)
	{
		bool flag = PhantomBattleModel.Instance.GetVisionLevelUpIdentify() == EVisionLevelUpIdentify.EnableIdentify;
		bool flag2 = data.GetQuality() > 2;
		return flag & flag2;
	}

	private void RemoveEvent()
	{
		if (EventRegistState)
		{
			EventRegistState = false;
			EventSystem.Instance.Remove(EEventName.PhantomLevelUp, (Action)OnPhantomInfoUpdate);
			EventSystem.Instance.Remove(EEventName.OnItemFuncValueChange, (Delegate)new Action<int>(OnItemFuncValueChange));
			EventSystem.Instance.Remove(EEventName.OnVisionLevelUpMaterialPutInModeChange, (Action)OnVisionLevelUpMaterialPutInModeChange);
			EventSystem.Instance.Remove(EEventName.OnVisionLevelUpIdentifyChange, (Action)OnVisionLevelUpIdentifyChange);
		}
	}

	protected override void OnBeforeHide()
	{
		RemoveEvent();
	}

	private bool CheckSelectedMat()
	{
		if ((CurrentSelectedMat == null || CurrentSelectedMat.Count == 0) && BtnState == EStrengthBtnState.Strength)
		{
			GenericPromptController.Instance.ShowPromptByCode("VisionNotSelectItem");
			return false;
		}
		return true;
	}

	private bool CheckEnoughMoney()
	{
		if (!ItemGridConsumeComponent.GetEnoughMoney())
		{
			ScrollingTipsController.Instance.ShowTipsById("WeaponNoEnoughMoneyText");
			return false;
		}
		return true;
	}

	private void OnClickStrengthBtn(int _)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.Forget(CheckCanLevelUp());
	}

	[AsyncStateMachine(typeof(_003CCheckCanLevelUp_003Ed__44))]
	private UniTask CheckCanLevelUp()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCheckCanLevelUp_003Ed__44 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCheckCanLevelUp_003Ed__44>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private UniTask<bool> CheckIdentify()
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		CustomPromise<bool> customPromise = new CustomPromise<bool>();
		if (!IdentifyConfirmBoxConfigId.HasValue)
		{
			customPromise.SetResult(true);
			return customPromise.Promise;
		}
		if (CurrentSelectedMat.Count == 0 && IdentifyConfirmBoxConfigId.Value == EConfirmBoxConfigId.VisionLevelUpIdentifyLessMin)
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("GenericPrompt_LevelUpMaterialShort_TipsText");
			customPromise.SetResult(false);
			return customPromise.Promise;
		}
		List<string> list = new List<string>();
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(IdentifyConfirmBoxConfigId.Value);
		list.Add(TargetIdentifyNum.ToString());
		confirmBoxDataNew.SetTextArgs(list.ToArray());
		confirmBoxDataNew.FunctionMap.Add(2, () =>
		{
			customPromise.SetResult(true);
		});
		confirmBoxDataNew.FunctionMap.Add(1, () =>
		{
			customPromise.SetResult(false);
		});
		ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
		return customPromise.Promise;
	}

	private void LevelUpClick()
	{
		List<PhantomConsumeItem> data = new List<PhantomConsumeItem>();
		Dictionary<int, int> overItemMap = new Dictionary<int, int>();
		ProcessSelectedMat(data, overItemMap);
		ProcessAutoIdentity(overItemMap);
		ProcessOverExp(overItemMap);
		Action request = () =>
		{
			if (!TryOpenLevelUpTipConfirmBox(data, overItemMap))
			{
				PhantomBattleController.Instance.SendPhantomLevelUpRequest(CurrentVisionUniqueId, data, TargetIdentifyNum);
			}
		};
		bool flag = false;
		foreach (PhantomConsumeItem item in data)
		{
			if (item.IncId > 0 && VisionEquipGroupModel.Instance.CheckVisionConsumeBreakGroup(item.IncId, PhantomStackUtil.GetUnitCount(item.Count)))
			{
				flag = true;
				break;
			}
		}
		if (flag)
		{
			ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.DestroyVisionInGroup);
			confirmBoxDataNew.FunctionMap.Add(2, () =>
			{
				request();
			});
			ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
		}
		else
		{
			request();
		}
	}

	private void ProcessSelectedMat(List<PhantomConsumeItem> data, Dictionary<int, int> overItemMap)
	{
		foreach (ISelectedData item in CurrentSelectedMat)
		{
			PhantomConsumeItem val = PhantomConsumeItem.Create();
			val.Count = item.SelectedCount;
			val.IncId = item.IncId;
			val.ItemId = item.ItemId;
			data.Add(val);
			PhantomBattleData phantomItemDataByUniqueId = PhantomBattleController.Instance.GetPhantomItemDataByUniqueId(item.IncId);
			if (phantomItemDataByUniqueId != null)
			{
				Dictionary<int, int> identifyBackItem = phantomItemDataByUniqueId.GetIdentifyBackItem();
				AddBackItemToTargetMap(identifyBackItem, overItemMap);
			}
		}
	}

	private void ProcessAutoIdentity(Dictionary<int, int> overItemMap)
	{
		if (TargetIdentifyNum <= 0)
		{
			return;
		}
		PhantomBattleData phantomItemDataByUniqueId = PhantomBattleController.Instance.GetPhantomItemDataByUniqueId(CurrentVisionUniqueId);
		if (phantomItemDataByUniqueId != null)
		{
			int currentIdentifyCostId = phantomItemDataByUniqueId.GetCurrentIdentifyCostId();
			overItemMap.TryGetValue(currentIdentifyCostId, out var value);
			int currentIdentifyCostValue = phantomItemDataByUniqueId.GetCurrentIdentifyCostValue();
			int num = TargetIdentifyNum * currentIdentifyCostValue;
			if (value > num)
			{
				overItemMap[currentIdentifyCostId] = value - num;
			}
			else
			{
				overItemMap.Remove(currentIdentifyCostId);
			}
		}
	}

	private void ProcessOverExp(Dictionary<int, int> overItemMap)
	{
		int overExp = CurrentExpData.GetOverExp();
		if (overExp > 0)
		{
			Dictionary<int, int> source = PhantomBattleModel.Instance.CalculateExpBackItem(overExp);
			AddBackItemToTargetMap(source, overItemMap);
		}
	}

	private bool TryOpenLevelUpTipConfirmBox(List<PhantomConsumeItem> data, Dictionary<int, int> overItemMap)
	{
		if (PhantomBattleModel.Instance.LevelUpConfirmTipsNotShow)
		{
			return false;
		}
		bool flag = false;
		bool flag2 = false;
		bool flag3 = false;
		foreach (ISelectedData item in CurrentSelectedMat)
		{
			PhantomBattleData phantomItemDataByUniqueId = PhantomBattleController.Instance.GetPhantomItemDataByUniqueId(item.IncId);
			if (phantomItemDataByUniqueId != null)
			{
				if (!flag && PhantomBattleModel.Instance.IsVisionHighQuality(phantomItemDataByUniqueId))
				{
					flag = true;
				}
				if (!flag2 && PhantomBattleModel.Instance.IsVisionHighLevel(phantomItemDataByUniqueId))
				{
					flag2 = true;
				}
				if (!flag3 && PhantomBattleModel.Instance.IsVisionHighRare(phantomItemDataByUniqueId))
				{
					flag3 = true;
				}
			}
		}
		List<string> list = new List<string>();
		if (flag)
		{
			string textById = TextConfig.Instance.GetTextById("VisionHighQuality");
			if (textById != null && textById.Length > 0)
			{
				list.Add(textById);
			}
		}
		if (flag2)
		{
			string textById2 = TextConfig.Instance.GetTextById("VisionHighLevel");
			if (textById2 != null && textById2.Length > 0)
			{
				list.Add(textById2);
			}
		}
		if (flag3)
		{
			string textById3 = TextConfig.Instance.GetTextById("VisionHighRare");
			if (textById3 != null && textById3.Length > 0)
			{
				list.Add(textById3);
			}
		}
		bool flag4 = overItemMap.Count > 0;
		bool flag5 = list.Count > 0;
		ConfirmBoxDataNew confirmBoxDataNew = null;
		if (flag4 & flag5)
		{
			confirmBoxDataNew = CreateLevelUpTipsWithAll(list, overItemMap);
		}
		else if (flag4)
		{
			confirmBoxDataNew = CreateLevelUpTipsWithOverflow(overItemMap);
		}
		else if (flag5)
		{
			confirmBoxDataNew = CreateLevelUpTipsWithCondition(list);
		}
		if (confirmBoxDataNew == null)
		{
			return false;
		}
		confirmBoxDataNew.HasToggle = true;
		confirmBoxDataNew.ToggleText = ConfigMultiTextLang.GetLocalTextNew("Text_PhantomLevelUpTips_Text", (string)null);
		confirmBoxDataNew.SetToggleFunction((bool isSelectOn) =>
		{
			PhantomBattleModel.Instance.LevelUpConfirmTipsNotShow = isSelectOn;
		});
		confirmBoxDataNew.FunctionMap.Add(2, () =>
		{
			PhantomBattleController.Instance.SendPhantomLevelUpRequest(CurrentVisionUniqueId, data, TargetIdentifyNum);
		});
		ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
		return true;
	}

	private ConfirmBoxDataNew CreateLevelUpTipsWithCondition(List<string> words)
	{
		EConfirmBoxConfigId? eConfirmBoxConfigId = null;
		switch (words.Count)
		{
		case 1:
			eConfirmBoxConfigId = EConfirmBoxConfigId.VisionLevelUpTips1;
			break;
		case 2:
			eConfirmBoxConfigId = EConfirmBoxConfigId.VisionLevelUpTips2;
			break;
		case 3:
			eConfirmBoxConfigId = EConfirmBoxConfigId.VisionLevelUpTips3;
			break;
		}
		if (!eConfirmBoxConfigId.HasValue)
		{
			return new ConfirmBoxDataNew(EConfirmBoxConfigId.VisionLevelUpTips1);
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
			eConfirmBoxConfigId = EConfirmBoxConfigId.VisionLevelUpTipsOverflow1;
			break;
		case 2:
			eConfirmBoxConfigId = EConfirmBoxConfigId.VisionLevelUpTipsOverflow2;
			break;
		case 3:
			eConfirmBoxConfigId = EConfirmBoxConfigId.VisionLevelUpTipsOverflow3;
			break;
		}
		if (!eConfirmBoxConfigId.HasValue)
		{
			return new ConfirmBoxDataNew(EConfirmBoxConfigId.VisionLevelUpTipsOverflow1);
		}
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(eConfirmBoxConfigId.Value);
		confirmBoxDataNew.SetTextArgs(words.ToArray());
		confirmBoxDataNew.ItemIdMap = overItemMap;
		return confirmBoxDataNew;
	}

	private void AddBackItemToTargetMap(Dictionary<int, int> source, Dictionary<int, int> target)
	{
		foreach (KeyValuePair<int, int> item in source)
		{
			int key = item.Key;
			int value = item.Value;
			target.TryGetValue(key, out var value2);
			value2 = (target[key] = value2 + value);
		}
	}

	private void OnClickDeleteSelectFunction()
	{
		CurrentSelectedMat.Clear();
		RefreshItemAndExp();
	}

	private void OnClickAutoFunction(int _)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		QualityInfo val = CommonConfig.Instance.GetItemQualityList()[CurrentAutoQualityIndex];
		int id = val.Id;
		PhantomBattleModel instance = PhantomBattleModel.Instance;
		EVisionLevelUpMaterialUseType visionLevelUpMaterialUseType = instance.GetVisionLevelUpMaterialUseType();
		ItemDataBase[] sortedExpMaterialList = instance.GetSortedExpMaterialList(CurrentVisionUniqueId, id, visionLevelUpMaterialUseType == EVisionLevelUpMaterialUseType.OnlyLevelUpMaterial);
		if (sortedExpMaterialList.Length == 0)
		{
			ScrollingTipsController.Instance.ShowTipsById("RoleNoMaterial");
			return;
		}
		List<ISelectedData> list = new List<ISelectedData>();
		ItemDataBase[] array = sortedExpMaterialList;
		foreach (ItemDataBase itemDataBase in array)
		{
			SelectedData item = new SelectedData
			{
				IncId = itemDataBase.GetUniqueId(),
				ItemId = itemDataBase.GetConfigId(),
				Count = itemDataBase.GetCount(),
				SelectedCount = 0
			};
			list.Add(item);
		}
		bool flag = instance.GetVisionLevelUpMaterialPutInMode() == EVisionLevelUpMaterialPutInMode.StepIn;
		int needExp = 0;
		if (flag)
		{
			IReadOnlyList<int> intArrayConfig = ConfigCommonParamById.GetIntArrayConfig("VisionLevelStageList");
			if (intArrayConfig == null || intArrayConfig.Count == 0)
			{
				return;
			}
			int currentLevel = CurrentExpData.GetCurrentLevel();
			int currentMaxLevel = CurrentExpData.GetCurrentMaxLevel();
			foreach (int item2 in intArrayConfig)
			{
				if (item2 > currentMaxLevel)
				{
					break;
				}
				if (item2 > currentLevel)
				{
					needExp = CurrentExpData.GetExpDistanceToLevel(item2);
					break;
				}
			}
		}
		else
		{
			needExp = CurrentExpData.GetExpDistanceToMax();
		}
		WeaponModel instance2 = WeaponModel.Instance;
		int maxCount = ItemGridConsumeComponent.GetMaxCount();
		if (flag && !instance2.CheckSatisfyExp(needExp, maxCount, list.ToArray(), GetItemExpFunction))
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("Text_EchoMaterialLack_Text");
		}
		List<ISelectedData> currentSelectedMat = instance2.AutoAddExpItem(needExp, maxCount, list.ToArray(), GetItemExpFunction);
		CurrentSelectedMat = currentSelectedMat;
		RefreshItemAndExp();
	}

	private void RefreshItemAndExp()
	{
		int num = 0;
		ClearConsume();
		if (CurrentSelectedMat != null)
		{
			for (int i = 0; i < CurrentSelectedMat.Count; i++)
			{
				ISelectedData selectedData = CurrentSelectedMat[i];
				TCommonMultipleConsumeData value = ConsumeList[i];
				value.ItemData = new InventoryDefine.GetItemData(selectedData.ItemId, selectedData.IncId);
				value.Count = selectedData.SelectedCount;
				ConsumeList[i] = value;
				num += GetItemExpFunction(selectedData) * selectedData.SelectedCount;
			}
		}
		CurrentExpData.UpdateExp(num);
		ExpComponent.Update(CurrentExpData);
		CurrentAddLevel = CurrentExpData.GetArrivedLevel() - CurrentExpData.GetCurrentLevel();
		int expDistanceToMax = CurrentExpData.GetExpDistanceToMax();
		int levelUpNeedCost = PhantomBattleController.Instance.GetLevelUpNeedCost(Math.Min(num, expDistanceToMax));
		ItemGridConsumeComponent.UpdateComponent(2, levelUpNeedCost, ConsumeList);
		RefreshItemGridConsume();
		RefreshAttributePreview();
	}

	private void ClearConsume()
	{
		for (int i = 0; i < ConsumeList.Count; i++)
		{
			TCommonMultipleConsumeData value = new TCommonMultipleConsumeData(new InventoryDefine.GetItemData(0, 0), 0);
			ConsumeList[i] = value;
		}
	}

	private void OnClickItemReduce(int? incId, int? itemId)
	{
		for (int num = CurrentSelectedMat.Count - 1; num >= 0; num--)
		{
			if (CurrentSelectedMat[num].ItemId == itemId && CurrentSelectedMat[num].IncId == incId)
			{
				CurrentSelectedMat[num].SelectedCount--;
				if (CurrentSelectedMat[num].SelectedCount == 0)
				{
					CurrentSelectedMat.RemoveAt(num);
				}
			}
		}
		RefreshItemAndExp();
	}

	private void ItemClickFunction()
	{
		MaterialItemFunction(0, 0);
	}

	private void MaterialItemFunction(int? incId, int? itemId)
	{
		CommonItemSelectViewOpenViewData<ItemDataBase> commonItemSelectViewOpenViewData = new CommonItemSelectViewOpenViewData<ItemDataBase>();
		ItemDataBase[] expMaterialList = PhantomBattleModel.Instance.GetExpMaterialList(CurrentVisionUniqueId);
		PhantomBattleData phantomItemDataByUniqueId = PhantomBattleController.Instance.GetPhantomItemDataByUniqueId(CurrentVisionUniqueId);
		if (phantomItemDataByUniqueId != null)
		{
			CommonIntensifyPropExpData commonIntensifyPropExpData = new CommonIntensifyPropExpData();
			commonIntensifyPropExpData.CurrentExp = phantomItemDataByUniqueId.GetExp();
			commonIntensifyPropExpData.CurrentLevel = phantomItemDataByUniqueId.GetPhantomLevel();
			commonIntensifyPropExpData.CurrentMaxLevel = PhantomBattleController.Instance.GetMaxLevel(CurrentVisionUniqueId);
			commonIntensifyPropExpData.MaxExpFunction = MaxExpFunction;
			commonIntensifyPropExpData.GetItemExpFunction = GetItemExpFunction;
			List<ISelectedData> currentSelectedMat = CurrentSelectedMat;
			commonItemSelectViewOpenViewData.ItemDataBaseList = new List<ItemDataBase>(expMaterialList);
			commonItemSelectViewOpenViewData.SelectedDataList = currentSelectedMat ?? new List<ISelectedData>();
			commonItemSelectViewOpenViewData.UseWayId = EFilterSortGroupId.VisionLevelUp;
			commonItemSelectViewOpenViewData.ExpData = commonIntensifyPropExpData;
			SelectableComponentData selectableComponentData = new SelectableComponentData();
			selectableComponentData.IsSingleSelected = false;
			selectableComponentData.MaxSelectedGridNum = ItemGridConsumeComponent.GetMaxCount();
			commonItemSelectViewOpenViewData.SelectableComponentData = selectableComponentData;
			selectableComponentData.OnChangeSelectedFunction = OnChangeSelectedFunction;
			UiManager.Instance.OpenView(EUiViewName.CommonItemSelectViewRight, commonItemSelectViewOpenViewData);
		}
	}

	private int MaxExpFunction(int level)
	{
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		PhantomBattleData phantomItemDataByUniqueId = PhantomBattleController.Instance.GetPhantomItemDataByUniqueId(CurrentVisionUniqueId);
		if (phantomItemDataByUniqueId == null)
		{
			return 0;
		}
		PhantomBattleInstance phantomInstanceByItemId = PhantomBattleModel.Instance.GetPhantomInstanceByItemId(phantomItemDataByUniqueId.GetConfigId());
		if (!phantomInstanceByItemId.PhantomItem.HasValue)
		{
			return 0;
		}
		PhantomBattleConfig instance = PhantomBattleConfig.Instance;
		PhantomItem value = phantomInstanceByItemId.PhantomItem.Value;
		return instance.GetPhantomLevelExpByGroupIdAndLevel(value.LevelUpGroupId, level + 1);
	}

	private void OnChangeSelectedFunction(List<ISelectedData> currentSelectedData, SelectableExpData expData)
	{
		CurrentSelectedMat = currentSelectedData;
		CurrentExpData = expData;
		RefreshItemAndExp();
	}

	private int GetItemExpFunction(ISelectedData selectedData)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		PhantomBattleData phantomItemDataByUniqueId = PhantomBattleController.Instance.GetPhantomItemDataByUniqueId(selectedData.IncId);
		if (phantomItemDataByUniqueId != null)
		{
			return phantomItemDataByUniqueId.GetEatFullExp();
		}
		PhantomExpItem phantomExpItemById = PhantomBattleConfig.Instance.GetPhantomExpItemById(selectedData.ItemId);
		return phantomExpItemById.Exp;
	}

	protected override void OnBeforeDestroy()
	{
		RemoveEvent();
		VisionMainAttributeComponent.Destroy();
		LevelUpIdentifyComponent.Destroy();
		CheckAndCloseItemHintViewNew();
		if (AnimateState)
		{
			UiLayer.Instance.SetShowMaskLayer("PhantomLevelUp", show: false);
		}
	}

	protected void OnClickLockToggle(EToggleState toggleState)
	{
		AttributeItemData attributeItemData = InventoryModel.Instance.GetAttributeItemData(CurrentVisionUniqueId);
		if (attributeItemData != null)
		{
			InventoryController.Instance.ItemLockRequest(CurrentVisionUniqueId, !attributeItemData.GetIsLock());
		}
	}

	protected void OnClickDeprecateToggle(EToggleState toggleState)
	{
		AttributeItemData attributeItemData = InventoryModel.Instance.GetAttributeItemData(CurrentVisionUniqueId);
		if (attributeItemData != null)
		{
			InventoryController.Instance.ItemDeprecateRequest(CurrentVisionUniqueId, !attributeItemData.GetIsDeprecated());
		}
	}

	private void RefreshItemGridConsume()
	{
		PhantomBattleData phantomItemDataByUniqueId = PhantomBattleController.Instance.GetPhantomItemDataByUniqueId(CurrentVisionUniqueId);
		if (phantomItemDataByUniqueId != null)
		{
			bool enableIdentify = CheckEnableIdentify(phantomItemDataByUniqueId);
			RefreshStrengthBtnTxt(phantomItemDataByUniqueId, enableIdentify);
			RefreshIdentifyConsume(phantomItemDataByUniqueId, enableIdentify);
		}
	}

	private void OnClickedRewardItem(MediumItemGridExtendCallback callbackParameter)
	{
		ItemGridVariantSelect?.SetSelected(bSelected: false, bForce: true);
		PhantomBattleData phantomItemDataByUniqueId = PhantomBattleController.Instance.GetPhantomItemDataByUniqueId(CurrentVisionUniqueId);
		if (phantomItemDataByUniqueId != null)
		{
			int currentIdentifyCostId = phantomItemDataByUniqueId.GetCurrentIdentifyCostId();
			List<ItemDataBase> itemDataBaseByConfigId = InventoryModel.Instance.GetItemDataBaseByConfigId(currentIdentifyCostId);
			int num = 0;
			if (itemDataBaseByConfigId.Count > 0)
			{
				num = itemDataBaseByConfigId[0].GetUniqueId();
			}
			if (num > 0)
			{
				ItemController.Instance.OpenItemTipsByItemUid(num, currentIdentifyCostId);
			}
			else
			{
				ItemController.Instance.OpenItemTipsByItemId(currentIdentifyCostId);
			}
		}
	}

	private void RefreshIdentifyConsume(PhantomDataBase itemData, bool enableIdentify)
	{
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		TargetIdentifyNum = 0;
		IdentifyConfirmBoxConfigId = null;
		if (!enableIdentify)
		{
			return;
		}
		foreach (VisionSubPropData levelSubPropPreviewDatum in itemData.GetLevelSubPropPreviewData(itemData.GetPhantomLevel(), itemData.GetPhantomLevel() + CurrentAddLevel))
		{
			if (levelSubPropPreviewDatum.SlotState == EVisionSlotState.PreviewUnLock || levelSubPropPreviewDatum.SlotState == EVisionSlotState.UnlockAndNoProp)
			{
				TargetIdentifyNum++;
			}
		}
		if (ItemGridVariantSelect == null)
		{
			ItemGridVariantSelect = new MediumItemGrid();
			ItemGridVariantSelect.Initialize(((UActorComponent)GetItem(10)).GetOwner());
			ItemGridVariantSelect.BindOnExtendToggleStateChanged(OnClickedRewardItem);
		}
		int currentIdentifyCostId = itemData.GetCurrentIdentifyCostId();
		Nullable itemConfig = InventoryConfig.Instance.GetItemConfig(currentIdentifyCostId);
		if (!itemConfig.HasValue)
		{
			return;
		}
		PropMediumItemGrid propMediumItemGrid = new PropMediumItemGrid
		{
			ItemConfigId = currentIdentifyCostId
		};
		ItemInfo value = itemConfig.Value;
		propMediumItemGrid.StarLevel = value.QualityId;
		PropMediumItemGrid propMediumItemGrid2 = propMediumItemGrid;
		int currentIdentifyCostValue = itemData.GetCurrentIdentifyCostValue();
		List<ItemDataBase> itemDataBaseByConfigId = InventoryModel.Instance.GetItemDataBaseByConfigId(currentIdentifyCostId);
		int num = 0;
		if (itemDataBaseByConfigId.Count > 0)
		{
			num = itemDataBaseByConfigId[0].GetCount();
		}
		int num2 = 0;
		if (TargetIdentifyNum > 0)
		{
			num2 = currentIdentifyCostValue * TargetIdentifyNum;
			Dictionary<int, int> dictionary = new Dictionary<int, int>();
			foreach (ISelectedData item in CurrentSelectedMat)
			{
				PhantomBattleData phantomItemDataByUniqueId = PhantomBattleController.Instance.GetPhantomItemDataByUniqueId(item.IncId);
				if (phantomItemDataByUniqueId != null)
				{
					Dictionary<int, int> identifyBackItem = phantomItemDataByUniqueId.GetIdentifyBackItem();
					AddBackItemToTargetMap(identifyBackItem, dictionary);
				}
			}
			int currentIdentifyCostId2 = itemData.GetCurrentIdentifyCostId();
			dictionary.TryGetValue(currentIdentifyCostId2, out var value2);
			int num3 = num;
			if (value2 > 0)
			{
				num2 = Math.Max(0, num2 - value2);
				num3 += value2;
			}
			if (num3 < currentIdentifyCostValue)
			{
				IdentifyConfirmBoxConfigId = EConfirmBoxConfigId.VisionLevelUpIdentifyLessMin;
			}
			else if (num3 < TargetIdentifyNum * currentIdentifyCostValue)
			{
				IdentifyConfirmBoxConfigId = EConfirmBoxConfigId.VisionLevelUpIdentifyLessTarget;
			}
			for (int num4 = TargetIdentifyNum; num4 >= 0; num4--)
			{
				if (num3 >= num4 * currentIdentifyCostValue)
				{
					TargetIdentifyNum = num4;
					break;
				}
			}
		}
		string text = null;
		text = ((num < num2) ? "Text_ItemCostNotEnough_Text" : "Text_CollectProgress_Text");
		propMediumItemGrid2.BottomText = StringUtils.Format(ConfigMultiTextLang.GetLocalTextNew(text, (string)null), new string[2]
		{
			num.ToString(),
			num2.ToString()
		});
		ItemGridVariantSelect?.Apply(propMediumItemGrid2);
		int num5 = GetIdentifyCostItemValue() * TargetIdentifyNum;
		int currentCostCount = ItemGridConsumeComponent.GetCurrentCostCount();
		ItemGridConsumeComponent.UpdateComponent(2, num5 + currentCostCount, ConsumeList);
	}

	private int GetIdentifyCostItemValue()
	{
		return PhantomBattleController.Instance.GetPhantomItemDataByUniqueId(CurrentVisionUniqueId)?.GetIdentifyCostItemValue() ?? 0;
	}

	private void RefreshStrengthBtnTxt(PhantomDataBase itemData, bool enableIdentify)
	{
		BtnState = CalculateBtnState(itemData, enableIdentify);
		OnBtnState();
	}

	private EStrengthBtnState CalculateBtnState(PhantomDataBase itemData, bool enableIdentify)
	{
		int phantomLevel = itemData.GetPhantomLevel();
		int maxLevel = PhantomBattleController.Instance.GetMaxLevel(CurrentVisionUniqueId);
		bool flag = phantomLevel == maxLevel;
		bool flag2 = false;
		List<VisionSubPropData> levelSubPropData = itemData.GetLevelSubPropData(phantomLevel);
		foreach (VisionSubPropData item in levelSubPropData)
		{
			if (item.SlotState == EVisionSlotState.UnlockAndNoProp)
			{
				flag2 = true;
				break;
			}
		}
		bool flag3 = true;
		foreach (VisionSubPropData item2 in levelSubPropData)
		{
			if (item2.SlotState != EVisionSlotState.UnlockAndHaveProp)
			{
				flag3 = false;
				break;
			}
		}
		bool flag4 = false;
		foreach (VisionSubPropData levelSubPropPreviewDatum in itemData.GetLevelSubPropPreviewData(phantomLevel, phantomLevel + CurrentAddLevel))
		{
			if (levelSubPropPreviewDatum.SlotState == EVisionSlotState.PreviewUnLock)
			{
				flag4 = true;
				break;
			}
		}
		bool flag5 = CurrentSelectedMat.Count > 0;
		List<(bool, EStrengthBtnState)> list = new List<(bool, EStrengthBtnState)>
		{
			((enableIdentify & flag2) && !flag5, EStrengthBtnState.Identify),
			(enableIdentify & flag2 & flag5, EStrengthBtnState.StrengthAndIdentify),
			((enableIdentify && !flag2) & flag4, EStrengthBtnState.StrengthAndIdentify),
			(enableIdentify & flag & flag2, EStrengthBtnState.MaxLevelOnlyIdentify),
			(enableIdentify & flag & flag3, EStrengthBtnState.MaxLevelAndIdentify),
			(!enableIdentify & flag, EStrengthBtnState.MaxLevelNoIdentify)
		};
		EStrengthBtnState result = EStrengthBtnState.Strength;
		foreach (var item3 in list)
		{
			if (item3.Item1)
			{
				result = item3.Item2;
			}
		}
		return result;
	}

	private void SetMaxState(bool isMaxLevel, bool isMaxIdentify, string text)
	{
		PhantomBattleData phantomItemDataByUniqueId = PhantomBattleController.Instance.GetPhantomItemDataByUniqueId(CurrentVisionUniqueId);
		if (phantomItemDataByUniqueId != null)
		{
			bool costRootItemState;
			bool strengthItemEnable;
			bool maxItemEnable;
			bool consumeListEnable;
			bool uIActive;
			bool flag;
			bool uIActive2;
			bool uIActive3;
			if (CheckEnableIdentify(phantomItemDataByUniqueId))
			{
				costRootItemState = !isMaxIdentify;
				strengthItemEnable = !isMaxIdentify;
				maxItemEnable = isMaxLevel & isMaxIdentify;
				consumeListEnable = !isMaxLevel;
				uIActive = isMaxLevel;
				flag = isMaxLevel & isMaxIdentify;
				uIActive2 = !isMaxIdentify;
				uIActive3 = !isMaxIdentify;
			}
			else
			{
				costRootItemState = !isMaxLevel;
				strengthItemEnable = !isMaxLevel;
				maxItemEnable = isMaxLevel;
				consumeListEnable = !isMaxLevel;
				uIActive = isMaxLevel;
				flag = isMaxLevel;
				uIActive2 = false;
				uIActive3 = false;
			}
			ItemGridConsumeComponent?.SetCostRootItemState(costRootItemState);
			ItemGridConsumeComponent?.SetStrengthItemEnable(strengthItemEnable);
			ItemGridConsumeComponent?.SetMaxItemEnable(maxItemEnable);
			ItemGridConsumeComponent?.SetConsumeListEnable(consumeListEnable);
			UUIItem? item = GetItem(11);
			if (item != null)
			{
				item.SetUIActive(uIActive);
			}
			UUIItem? item2 = GetItem(9);
			if (item2 != null)
			{
				item2.SetUIActive(uIActive2);
			}
			UUIItem? item3 = GetItem(12);
			if (item3 != null)
			{
				item3.SetUIActive(uIActive3);
			}
			if (flag)
			{
				ItemGridConsumeComponent?.SetMaxItemText(text);
			}
			else
			{
				ItemGridConsumeComponent?.SetStrengthItemText(text);
			}
		}
	}

	private void OnBtnState()
	{
		string text = null;
		bool isMaxLevel = false;
		bool isMaxIdentify = false;
		switch (BtnState)
		{
		case EStrengthBtnState.Strength:
			text = "PrefabTextItem_1704419995_Text";
			break;
		case EStrengthBtnState.Identify:
			text = "IdentifyText";
			break;
		case EStrengthBtnState.StrengthAndIdentify:
			text = "TuneEchoesProject_Button2";
			break;
		case EStrengthBtnState.MaxLevelOnlyIdentify:
			text = "TuneEchoesProject_Button4";
			isMaxLevel = true;
			break;
		case EStrengthBtnState.MaxLevelNoIdentify:
			text = "PrefabTextItem_1826757657_Text";
			isMaxLevel = true;
			break;
		case EStrengthBtnState.MaxLevelAndIdentify:
			text = "PrefabTextItem_183779057_Text";
			isMaxLevel = true;
			isMaxIdentify = true;
			break;
		default:
			text = "PrefabTextItem_1704419995_Text";
			break;
		}
		if (text != null)
		{
			SetMaxState(isMaxLevel, isMaxIdentify, text);
		}
	}
}
