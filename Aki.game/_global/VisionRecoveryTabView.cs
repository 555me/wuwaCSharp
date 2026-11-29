using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.Reward;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class VisionRecoveryTabView : UiTabViewBase
{
	private enum EComponent
	{
		RecoverySlotPanel,
		RecoveryChoosePanelRoot,
		RecoveryCountText,
		RecoveryBtn,
		RewardLayout,
		NormalRecoveryRoot,
		BatchRecoveryRoot,
		BatchRewardLayout,
		BatchMaterialText,
		BatchCountText,
		BatchRecoveryBtn,
		TabLayout,
		TabItem,
		DirectionalItem,
		RecoveryCountTextItem,
		IntoBtnText,
		BatchRecoveryBtnText
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__19 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public VisionRecoveryTabView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_0193: Unknown result type (might be due to invalid IL or missing references)
			//IL_0198: Unknown result type (might be due to invalid IL or missing references)
			//IL_019f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0230: Unknown result type (might be due to invalid IL or missing references)
			//IL_0235: Unknown result type (might be due to invalid IL or missing references)
			//IL_023c: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0157: Unknown result type (might be due to invalid IL or missing references)
			//IL_015c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0160: Unknown result type (might be due to invalid IL or missing references)
			//IL_0165: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0200: Unknown result type (might be due to invalid IL or missing references)
			//IL_0205: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0179: Unknown result type (might be due to invalid IL or missing references)
			//IL_017a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0219: Unknown result type (might be due to invalid IL or missing references)
			//IL_021a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			VisionRecoveryTabView visionRecoveryTabView = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				UUIItem item;
				switch (num)
				{
				default:
					visionRecoveryTabView.RecoverySlotPanel = new VisionRecoverySlotPanel(visionRecoveryTabView.OnClickSlotCallBack);
					val2 = visionRecoveryTabView.RecoverySlotPanel.CreateThenShowByActorAsync(((UActorComponent)visionRecoveryTabView.GetItem(0)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__19>(ref val, ref this);
						return;
					}
					goto IL_00a3;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00a3;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01ae;
				case 2:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_01ae:
					val.GetResult();
					visionRecoveryTabView.TabLayout = new GenericLayout<VisionRecoveryTabItem, EVisionRecoveryTabViewType>((UUILayoutBase)(object)visionRecoveryTabView.GetHorizontalLayout(11), visionRecoveryTabView.OnInitTabItem);
					visionRecoveryTabView.DirectionalFusionItem = new VisionRecoveryDirectionalFusionItem();
					val2 = visionRecoveryTabView.DirectionalFusionItem.CreateByActorAsync(((UActorComponent)visionRecoveryTabView.GetItem(13)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__19>(ref val, ref this);
						return;
					}
					break;
					IL_00a3:
					val.GetResult();
					visionRecoveryTabView.RewardLayout = new GenericLayout<CommonItemSmallItemGrid, TItem>((UUILayoutBase)(object)visionRecoveryTabView.GetHorizontalLayout(4), visionRecoveryTabView.OnRewardLayoutUpdate);
					visionRecoveryTabView.BatchRewardLayout = new GenericLayout<CommonItemSmallItemGrid, TItem>((UUILayoutBase)(object)visionRecoveryTabView.GetHorizontalLayout(7), visionRecoveryTabView.OnRewardLayoutUpdate);
					visionRecoveryTabView.InitPreviewReward();
					visionRecoveryTabView.RecoveryChoosePanel = new VisionRecoveryChoosePanel<PhantomItemData>();
					visionRecoveryTabView.RecoveryChoosePanel.BindClickCloseCallBack(visionRecoveryTabView.OnRecoveryChoosePanelClose);
					visionRecoveryTabView.RecoveryChoosePanel.BindFilterSortRefresh(visionRecoveryTabView.OnVisionChooseSortRefresh);
					visionRecoveryTabView.RecoveryChoosePanel.BindClickSelectAllToggleCallback(visionRecoveryTabView.OnClickSelectAllToggle);
					item = visionRecoveryTabView.GetItem(1);
					val2 = visionRecoveryTabView.RecoveryChoosePanel.CreateByResourceIdAsync("UiItem_VisionRecoveryList", item);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__19>(ref val, ref this);
						return;
					}
					goto IL_01ae;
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

	private List<ISelectedData> SelectedVisionList = new List<ISelectedData>();

	private List<PhantomItemData> AllVisionItemInfoList = new List<PhantomItemData>();

	private List<PhantomItemData> FilterVisionItemInfoList = new List<PhantomItemData>();

	private VisionRecoveryChoosePanel<PhantomItemData>? RecoveryChoosePanel;

	private VisionRecoverySlotPanel? RecoverySlotPanel;

	private VisionRecoveryDirectionalFusionItem? DirectionalFusionItem;

	private GenericLayout<VisionRecoveryTabItem, EVisionRecoveryTabViewType>? TabLayout;

	private GenericLayout<CommonItemSmallItemGrid, TItem>? RewardLayout;

	private GenericLayout<CommonItemSmallItemGrid, TItem>? BatchRewardLayout;

	private bool IsShowRecoveryChoosePanel;

	private bool HasInitRecoveryChoosePanel;

	private EVisionRecoveryMode VisionRecoveryMode = EVisionRecoveryMode.Batch;

	private readonly int SlotMaxNum = 5;

	private int BatchMaxNum;

	private EVisionRecoveryTabViewType CurrentShowType;

	private UUIExtendToggle? CurrentSelectToggle;

	private Action? OnQuitInternalViewCallback;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIText)),
			(3, typeof(UUIButtonComponent)),
			(4, typeof(UUIHorizontalLayout)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIHorizontalLayout)),
			(8, typeof(UUIText)),
			(9, typeof(UUIText)),
			(10, typeof(UUIButtonComponent)),
			(11, typeof(UUIHorizontalLayout)),
			(12, typeof(UUIItem)),
			(13, typeof(UUIItem)),
			(14, typeof(UUIItem)),
			(15, typeof(UUIText)),
			(16, typeof(UUIText))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(3, new Action(OnClickRecoveryBtn)),
			(10, new Action(OnClickBatchRecoveryBtn))
		};
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__19))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__19 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__19>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		CalabashModel.Instance.DirectionalFusionTargetFetterGroup = 0;
		RefreshRecoverySlotPanel(SelectedVisionList);
		LevelSequencePlayer levelSequencePlayer = GetTabBehavior<UiTabSequence>()?.GetLevelSequencePlayer();
		if (levelSequencePlayer != null)
		{
			levelSequencePlayer.BindSequenceStartEvent(OnTabSequenceStart);
			levelSequencePlayer.BindSequenceCloseEvent(OnTabSequenceFinish);
		}
		bool isOpenAim = FunctionModel.Instance.IsOpen(10100);
		TabLayout?.RefreshByData(new List<EVisionRecoveryTabViewType>
		{
			EVisionRecoveryTabViewType.DirectionalFusion,
			EVisionRecoveryTabViewType.NormalFusion
		}, () =>
		{
			if (!isOpenAim)
			{
				TabLayout?.GetLayoutItemByIndex(1)?.SelectToggle();
			}
			else if (CalabashModel.Instance.DirectionalFusionTimeMax - CalabashModel.Instance.DirectionalFusionTime > 0)
			{
				TabLayout?.GetLayoutItemByIndex(0)?.SelectToggle();
			}
			else
			{
				TabLayout?.GetLayoutItemByIndex(1)?.SelectToggle();
			}
		});
		GenericLayout<VisionRecoveryTabItem, EVisionRecoveryTabViewType>? tabLayout = TabLayout;
		if (tabLayout != null)
		{
			UUIItem? rootUiItem = tabLayout.GetRootUiItem();
			if (rootUiItem != null)
			{
				rootUiItem.SetUIActive(isOpenAim);
			}
		}
		PhantomBattleModel.Instance.RecordVisionRecoveryRedDot(value: false);
		PhantomBattleModel.Instance.RecordVisionRecoveryAimRedDot(value: false);
	}

	protected override void AddEventListener()
	{
		EventSystem.Instance.Add<OneOf<PhantomBatchDirectRefiningResponse, PhantomRefiningResponse>>(EEventName.OnVisionRecoveryResult, OnVisionRecoveryResult);
		EventSystem.Instance.Add<OneOf<PhantomBatchDirectRefiningResponse, PhantomBatchRefiningResponse>>(EEventName.OnVisionRecoveryBatchResult, OnVisionRecoveryBatchResult);
		EventSystem.Instance.Add<int>(EEventName.OnItemFuncValueChange, OnItemFuncValueChange);
		EventSystem.Instance.Add(EEventName.SelectDirectionalFusionTarget, (Action)SelectDirectionalFusionTarget);
		EventSystem.Instance.Add(EEventName.PhantomDirectRefiningWeeklyReset, (Action)PhantomDirectRefiningWeeklyReset);
	}

	protected override void OnBeforeShow()
	{
		if (IsShowRecoveryChoosePanel)
		{
			AllVisionItemInfoList = InventoryModel.Instance.GetUnEquipPhantomItemDataList();
			RemoveInvalidSelectedVisions();
			RefreshRecoveryChoosePanel(AllVisionItemInfoList, SelectedVisionList);
		}
	}

	private void InitRecoveryChoosePanel(EVisionRecoveryMode recoveryMode)
	{
		HasInitRecoveryChoosePanel = true;
		AllVisionItemInfoList = InventoryModel.Instance.GetUnEquipPhantomItemDataList();
		RefreshRecoveryChoosePanel(AllVisionItemInfoList, SelectedVisionList);
	}

	private void InitPreviewReward()
	{
		int value = ConfigCommonParamById.GetIntConfig("VisionRecoveryPreviewRewardDropId").Value;
		List<TItem> list = new List<TItem>();
		Dictionary<int, int> dropPackagePreview = RewardConfig.Instance.GetDropPackagePreview(value);
		if (dropPackagePreview != null)
		{
			foreach (KeyValuePair<int, int> item2 in dropPackagePreview)
			{
				InventoryDefine.GetItemData itemData = new InventoryDefine.GetItemData(item2.Key, 0);
				TItem item = new TItem(itemData, item2.Value);
				list.Add(item);
			}
		}
		RewardLayout.RefreshByData(list);
		BatchRewardLayout.RefreshByData(list);
	}

	private void RefreshRecoveryChoosePanel(List<PhantomItemData> itemDataList, List<ISelectedData> selectedDataList)
	{
		CommonItemSelectViewOpenViewData<PhantomItemData> commonItemSelectViewOpenViewData = new CommonItemSelectViewOpenViewData<PhantomItemData>();
		SelectableComponentData selectableComponentData = new SelectableComponentData();
		selectableComponentData.IsSingleSelected = false;
		selectableComponentData.MaxSelectedGridNum = BatchMaxNum;
		selectableComponentData.OnlyGold = CurrentShowType == EVisionRecoveryTabViewType.DirectionalFusion;
		selectableComponentData.IsSelectFrameFollowClick = true;
		selectableComponentData.OnChangeSelectedFunction = OnChangeSelectedFunction;
		commonItemSelectViewOpenViewData.SelectableComponentType = ESelectableComponentType.VisionRecovery;
		commonItemSelectViewOpenViewData.ItemDataBaseList = new List<PhantomItemData>(itemDataList);
		commonItemSelectViewOpenViewData.SelectedDataList = selectedDataList;
		commonItemSelectViewOpenViewData.ExpData = null;
		commonItemSelectViewOpenViewData.SelectableComponentData = selectableComponentData;
		commonItemSelectViewOpenViewData.UseWayId = ((CurrentShowType == EVisionRecoveryTabViewType.NormalFusion) ? EFilterSortGroupId.VisionRecovery : EFilterSortGroupId.VersionAim);
		commonItemSelectViewOpenViewData.InitSortToggleState = true;
		RecoveryChoosePanel.RefreshUi(commonItemSelectViewOpenViewData);
		RecoveryChoosePanel.SetAllSelectToggleVisible(state: true);
	}

	private void RefreshRecoverySlotPanel(List<ISelectedData> selectedDataList)
	{
		List<PhantomItemData> list = new List<PhantomItemData>();
		foreach (ISelectedData selectedData in selectedDataList)
		{
			if (list.Count >= SlotMaxNum)
			{
				break;
			}
			PhantomItemData phantomItemData = InventoryModel.Instance.GetPhantomItemData(selectedData.IncId);
			if (phantomItemData == null)
			{
				continue;
			}
			int unitCount = PhantomStackUtil.GetUnitCount(selectedData);
			for (int i = 0; i < unitCount; i++)
			{
				if (list.Count >= SlotMaxNum)
				{
					break;
				}
				list.Add(phantomItemData);
			}
		}
		RecoverySlotPanel.RefreshUi(list);
		GetItem(14).SetUIActive(CurrentShowType == EVisionRecoveryTabViewType.DirectionalFusion);
		int num = CalabashModel.Instance.DirectionalFusionTimeMax - CalabashModel.Instance.DirectionalFusionTime;
		UUIText text = GetText(2);
		LguiUtil.Instance.SetLocalTextNew(text, (num > 0) ? "DirectionalFusion_Times" : "DirectionalFusion_Times_Red", new _003C_003Ez__ReadOnlyArray<object>(new object[2]
		{
			num,
			CalabashModel.Instance.DirectionalFusionTimeMax
		}));
	}

	private void RefreshRecoveryBatchPanel(List<ISelectedData> selectedDataList)
	{
		int selectedUnitCount = PhantomStackUtil.GetSelectedUnitCount(selectedDataList);
		if (CurrentShowType == EVisionRecoveryTabViewType.NormalFusion)
		{
			int num = (int)Math.Floor((float)selectedUnitCount / (float)SlotMaxNum);
			LguiUtil.Instance.SetLocalTextNew(GetText(8), "Text_BatchEchoSelect_Text", new _003C_003Ez__ReadOnlyArray<object>(new object[2] { selectedUnitCount, BatchMaxNum }));
			LguiUtil.Instance.SetLocalTextNew(GetText(9), "Text_BatchEchoSelectNum_Text", new _003C_003Ez__ReadOnlySingleElementList<object>(num));
		}
		if (CurrentShowType == EVisionRecoveryTabViewType.DirectionalFusion)
		{
			int num2 = CalabashModel.Instance.DirectionalFusionTimeMax - CalabashModel.Instance.DirectionalFusionTime;
			LguiUtil.Instance.SetLocalTextNew(GetText(8), "Text_BatchEchoSelect_Text", new _003C_003Ez__ReadOnlyArray<object>(new object[2]
			{
				selectedUnitCount,
				num2 * 5
			}));
			LguiUtil.Instance.SetLocalTextNew(GetText(9), "DirectionalFusion_Times", new _003C_003Ez__ReadOnlyArray<object>(new object[2]
			{
				num2,
				CalabashModel.Instance.DirectionalFusionTimeMax
			}));
		}
	}

	private void ShowRecoveryChoosePanel()
	{
		if (!IsShowRecoveryChoosePanel)
		{
			IsShowRecoveryChoosePanel = true;
			RecoveryChoosePanel.SetActive(visibility: true);
			UiViewSequence.PlaySequence("SwitchA");
			RecoveryChoosePanel.UiViewSequence.PlaySequence("SwitchA");
			EventSystem.Instance.Emit(EEventName.OnRefreshCalabashTabShowState, p1: true);
			EventSystem.Instance.Emit(EEventName.CalabashEnterInternalView);
		}
	}

	private void HideRecoveryChoosePanel()
	{
		if (IsShowRecoveryChoosePanel)
		{
			IsShowRecoveryChoosePanel = false;
			UiViewSequence.PlaySequence("SwitchB");
			RecoveryChoosePanel.UiViewSequence.PlaySequence("SwitchB");
			RecoveryChoosePanel.UiViewSequence.AddSequenceFinishEvent("SwitchB", OnRecoveryChoosePanelHideAniFinish);
			DirectionalFusionItem?.SetUiActive(visibility: false);
			EventSystem.Instance.Emit(EEventName.OnRefreshCalabashTabShowState, p1: false);
			EventSystem.Instance.Emit(EEventName.CalabashQuitInternalView);
			OnQuitInternalViewCallback?.Invoke();
		}
	}

	protected override void RemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnVisionRecoveryResult, (Delegate)new Action<OneOf<PhantomBatchDirectRefiningResponse, PhantomRefiningResponse>>(OnVisionRecoveryResult));
		EventSystem.Instance.Remove(EEventName.OnVisionRecoveryBatchResult, (Delegate)new Action<OneOf<PhantomBatchDirectRefiningResponse, PhantomBatchRefiningResponse>>(OnVisionRecoveryBatchResult));
		EventSystem.Instance.Remove(EEventName.OnItemFuncValueChange, (Delegate)new Action<int>(OnItemFuncValueChange));
		EventSystem.Instance.Remove(EEventName.SelectDirectionalFusionTarget, (Action)SelectDirectionalFusionTarget);
		EventSystem.Instance.Remove(EEventName.PhantomDirectRefiningWeeklyReset, (Action)PhantomDirectRefiningWeeklyReset);
	}

	private void PlayBatchInAnim()
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		UiViewSequence.StopPrevSequence(needEvent: false);
		GetItem(5).SetUIActive(true);
		UiViewSequence.PlaySequence("BatchIn");
		((ULGUIBehaviour)GetHorizontalLayout(11)).RootUIComp.Get().SetUIActive(false);
	}

	private void PlayBatchOutAnim()
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		UiViewSequence.StopPrevSequence(needEvent: false);
		UiViewSequence.PlaySequence("BatchOut");
		bool uIActive = FunctionModel.Instance.IsOpen(10100);
		((ULGUIBehaviour)GetHorizontalLayout(11)).RootUIComp.Get().SetUIActive(uIActive);
	}

	private void OnRecoveryChoosePanelHideAniFinish(string _)
	{
		RecoveryChoosePanel.SetActive(visibility: false);
		RecoveryChoosePanel.UiViewSequence.RemoveSequenceFinishEvent("SwitchB", OnRecoveryChoosePanelHideAniFinish);
	}

	private void OnTabSequenceStart(string sequenceName)
	{
		if (sequenceName == "Start".ToString() || sequenceName == "ShowView".ToString() || sequenceName == "Sle".ToString())
		{
			UiLayer.Instance.SetShowMaskLayer(EUiTabViewName.VisionRecoveryTabView, show: true);
		}
	}

	private void OnTabSequenceFinish(string sequenceName)
	{
		if (sequenceName == "Start".ToString() || sequenceName == "ShowView".ToString() || sequenceName == "Sle".ToString())
		{
			UiLayer.Instance.SetShowMaskLayer(EUiTabViewName.VisionRecoveryTabView, show: false);
			ExecuteViewParams();
		}
	}

	private void ExecuteViewParams()
	{
		if (ExtraParams is VisionRecoveryTabViewParam visionRecoveryTabViewParam)
		{
			OnQuitInternalViewCallback = visionRecoveryTabViewParam.OnQuitInternalView;
			EVisionRecoveryMode? recoveryMode = visionRecoveryTabViewParam.RecoveryMode;
			if (recoveryMode.HasValue)
			{
				switch (recoveryMode.Value)
				{
				case EVisionRecoveryMode.DirectionalFusion:
					OnClickDirectionalFusionModelBtn();
					break;
				case EVisionRecoveryMode.Batch:
					OnClickRecoveryModelBtn();
					break;
				}
			}
		}
		ExtraParams = null;
	}

	private void OnClickSlotCallBack(bool isAddVision, PhantomItemData? data)
	{
	}

	private void BatchQuickAddVisionItem()
	{
		if (!HasInitRecoveryChoosePanel)
		{
			RefreshFilterVisionItemInfoList();
		}
		int num = PhantomStackUtil.GetSelectedUnitCount(SelectedVisionList);
		foreach (PhantomItemData filterVisionItemInfo in FilterVisionItemInfoList)
		{
			if (num >= BatchMaxNum)
			{
				break;
			}
			ISelectedData selectedData = FindSelectedVisionData(filterVisionItemInfo.GetUniqueId());
			if (selectedData != null)
			{
				int num2 = BatchMaxNum - num;
				int num3 = filterVisionItemInfo.GetStackCount() - selectedData.SelectedCount;
				int num4 = ((num3 < num2) ? num3 : num2);
				if (num4 > 0)
				{
					selectedData.SelectedCount += num4;
					num += num4;
				}
			}
		}
		foreach (PhantomItemData filterVisionItemInfo2 in FilterVisionItemInfoList)
		{
			if (num >= BatchMaxNum)
			{
				break;
			}
			PhantomBattleData phantomBattleData = PhantomBattleModel.Instance.GetPhantomBattleData(filterVisionItemInfo2.GetUniqueId());
			if (phantomBattleData != null && phantomBattleData.GetVisionIfCanRecovery(CurrentShowType == EVisionRecoveryTabViewType.DirectionalFusion) && FindSelectedVisionData(phantomBattleData.GetIncrId()) == null)
			{
				SelectablePropData selectablePropData = SelectablePropDataUtil.GetSelectablePropData(filterVisionItemInfo2);
				int num5 = BatchMaxNum - num;
				int stackCount = filterVisionItemInfo2.GetStackCount();
				selectablePropData.SelectedCount = ((stackCount < num5) ? stackCount : num5);
				num += selectablePropData.SelectedCount;
				SelectedVisionList.Add(selectablePropData);
			}
		}
		RefreshRecoveryBatchPanel(SelectedVisionList);
		RefreshRecoveryChoosePanel(AllVisionItemInfoList, SelectedVisionList);
	}

	private ISelectedData? FindSelectedVisionData(int incId)
	{
		foreach (ISelectedData selectedVision in SelectedVisionList)
		{
			if (selectedVision.IncId == incId)
			{
				return selectedVision;
			}
		}
		return null;
	}

	private void RefreshFilterVisionItemInfoList()
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		FilterVisionItemInfoList = InventoryModel.Instance.GetUnEquipPhantomItemDataList();
		int sortId = SortConfig.Instance.GetSortId(EFilterSortGroupId.VisionRecovery);
		Nullable sortConfig = SortConfig.Instance.GetSortConfig(sortId);
		SortResultData sortResultData = new SortResultData();
		Sort value = sortConfig.Value;
		sortResultData.SetConfigId(value.Id);
		sortResultData.SetIsAscending(value: true);
		value = sortConfig.Value;
		int ruleId = value.BaseSortList()[0];
		SortConfig instance = SortConfig.Instance;
		value = sortConfig.Value;
		string sortRuleName = instance.GetSortRuleName(ruleId, (ESortDataType)value.DataId);
		sortResultData.SetSelectBaseSort(new SortViewBaseSort(ruleId, sortRuleName));
		SortModel instance2 = SortModel.Instance;
		List<PhantomItemData> filterVisionItemInfoList = FilterVisionItemInfoList;
		value = sortConfig.Value;
		instance2.SortDataList(filterVisionItemInfoList, value.Id, sortResultData);
	}

	private void RemoveAllVisionItem()
	{
		if (SelectedVisionList.Count > 0)
		{
			SelectedVisionList = new List<ISelectedData>();
			RefreshRecoveryBatchPanel(SelectedVisionList);
			RefreshRecoveryChoosePanel(AllVisionItemInfoList, SelectedVisionList);
		}
	}

	public void RemoveAllVisionItemOutside()
	{
		AllVisionItemInfoList = InventoryModel.Instance.GetUnEquipPhantomItemDataList();
		RemoveAllVisionItem();
	}

	private void OnClickRecoveryBtn()
	{
		if (!IsShowRecoveryChoosePanel)
		{
			switch (CurrentShowType)
			{
			case EVisionRecoveryTabViewType.NormalFusion:
				OnClickRecoveryModelBtn();
				break;
			case EVisionRecoveryTabViewType.DirectionalFusion:
				OnClickDirectionalFusionModelBtn();
				break;
			}
			return;
		}
		RemoveInvalidSelectedVisions();
		if (PhantomStackUtil.GetSelectedUnitCount(SelectedVisionList) < SlotMaxNum)
		{
			ScrollingTipsController.Instance.ShowTipsById("Text_EchoLack_Text");
			return;
		}
		switch (CurrentShowType)
		{
		case EVisionRecoveryTabViewType.NormalFusion:
			VisionRecovery(() =>
			{
				CalabashController.Instance.RequestPhantomRefiningRequest(SelectedVisionList.ToArray());
			});
			break;
		case EVisionRecoveryTabViewType.DirectionalFusion:
			VisionRecovery(() =>
			{
				CalabashController.Instance.PhantomBatchDirectRefiningRequest(SelectedVisionList.ToArray());
			});
			break;
		}
	}

	private void VisionRecovery(Action refineRequest)
	{
		Action action = () =>
		{
			bool flag4 = false;
			foreach (ISelectedData selectedVision in SelectedVisionList)
			{
				if (selectedVision.IncId > 0 && VisionEquipGroupModel.Instance.CheckVisionConsumeBreakGroup(selectedVision.IncId, PhantomStackUtil.GetUnitCount(selectedVision)))
				{
					flag4 = true;
					break;
				}
			}
			if (flag4)
			{
				ConfirmBoxDataNew confirmBoxDataNew2 = new ConfirmBoxDataNew(EConfirmBoxConfigId.DestroyVisionInGroup)
				{
					FunctionMap = { { 2, refineRequest } }
				};
				ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew2);
			}
			else
			{
				refineRequest();
			}
		};
		if (CalabashModel.Instance.HideVisionRecoveryConfirmBox)
		{
			action();
			return;
		}
		bool flag = false;
		bool flag2 = false;
		bool flag3 = false;
		foreach (ISelectedData selectedVision2 in SelectedVisionList)
		{
			PhantomBattleData phantomItemDataByUniqueId = PhantomBattleController.Instance.GetPhantomItemDataByUniqueId(selectedVision2.IncId);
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
		EConfirmBoxConfigId? eConfirmBoxConfigId = null;
		List<string> list = new List<string>();
		if (flag)
		{
			string textById = TextConfig.Instance.GetTextById("VisionHighQuality");
			if (textById != null)
			{
				list.Add(textById);
			}
		}
		if (flag2)
		{
			string textById2 = TextConfig.Instance.GetTextById("VisionHighLevel");
			if (textById2 != null)
			{
				list.Add(textById2);
			}
		}
		if (flag3)
		{
			string textById3 = TextConfig.Instance.GetTextById("VisionHighRare");
			if (textById3 != null)
			{
				list.Add(textById3);
			}
		}
		switch (list.Count)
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
		if (eConfirmBoxConfigId.HasValue)
		{
			ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(eConfirmBoxConfigId.Value);
			confirmBoxDataNew.SetTextArgs(list.ToArray());
			confirmBoxDataNew.FunctionMap.Add(2, action);
			confirmBoxDataNew.HasToggle = true;
			confirmBoxDataNew.ToggleText = ConfigMultiTextLang.GetLocalTextNew("Text_ItemRecycleConfirmToggle_text", (string)null);
			confirmBoxDataNew.SetToggleFunction(OnClickedNotShowConfirm);
			ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
		}
		else
		{
			action();
		}
	}

	private void OnClickedNotShowConfirm(bool isSelectedOn)
	{
		CalabashModel.Instance.HideVisionRecoveryConfirmBox = isSelectedOn;
	}

	private void OnClickRecoveryModelBtn()
	{
		VisionRecoveryMode = EVisionRecoveryMode.Batch;
		SelectedVisionList = new List<ISelectedData>();
		if (!HasInitRecoveryChoosePanel)
		{
			InitRecoveryChoosePanel(VisionRecoveryMode);
		}
		else
		{
			RefreshRecoveryChoosePanel(AllVisionItemInfoList, SelectedVisionList);
		}
		RefreshRecoverySlotPanel(SelectedVisionList);
		RefreshRecoveryBatchPanel(SelectedVisionList);
		PlayBatchInAnim();
		ShowRecoveryChoosePanel();
		RefreshRewardItemTag();
		LguiUtil.Instance.SetLocalTextNew(GetText(16), "VisionRecoveryTabView_Btn_RandomModel");
		EventSystem.Instance.Emit(EEventName.OnGuideTriggerEvent, "VisionRecoveryBatchStart");
	}

	private void OnClickDirectionalFusionModelBtn()
	{
		if (CalabashModel.Instance.DirectionalFusionTimeMax - CalabashModel.Instance.DirectionalFusionTime <= 0)
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("PhantomRecycle_Tips02");
		}
		else if (!UiManager.Instance.IsViewOpen(EUiViewName.VisionDirectionalFusionSelectTargetView))
		{
			UiManager.Instance.OpenView(EUiViewName.VisionDirectionalFusionSelectTargetView);
		}
	}

	private void OnEnterDirectionalFusionModel()
	{
		VisionRecoveryMode = EVisionRecoveryMode.DirectionalFusion;
		SelectedVisionList = new List<ISelectedData>();
		if (!HasInitRecoveryChoosePanel)
		{
			InitRecoveryChoosePanel(VisionRecoveryMode);
		}
		else
		{
			RefreshRecoveryChoosePanel(AllVisionItemInfoList, SelectedVisionList);
		}
		RefreshRecoverySlotPanel(SelectedVisionList);
		RefreshRecoveryBatchPanel(SelectedVisionList);
		PlayBatchInAnim();
		ShowRecoveryChoosePanel();
		DirectionalFusionItem?.SetUiActive(visibility: true);
		DirectionalFusionItem?.RefreshItem();
		LguiUtil.Instance.SetLocalTextNew(GetText(16), "VisionRecoveryTabView_Btn_AimModel");
		EventSystem.Instance.Emit(EEventName.OnGuideTriggerEvent, "VisionRecoveryBatchStart");
	}

	private void OnClickBatchRecoveryBtn()
	{
		if (!IsShowRecoveryChoosePanel)
		{
			switch (CurrentShowType)
			{
			case EVisionRecoveryTabViewType.NormalFusion:
				OnClickRecoveryModelBtn();
				break;
			case EVisionRecoveryTabViewType.DirectionalFusion:
				OnClickDirectionalFusionModelBtn();
				break;
			}
			return;
		}
		RemoveInvalidSelectedVisions();
		if (PhantomStackUtil.GetSelectedUnitCount(SelectedVisionList) < SlotMaxNum)
		{
			ScrollingTipsController.Instance.ShowTipsById("Text_BatchEchoLack");
			return;
		}
		switch (CurrentShowType)
		{
		case EVisionRecoveryTabViewType.NormalFusion:
			VisionRecovery(() =>
			{
				CalabashController.Instance.RequestBatchRefiningRequest(SelectedVisionList.ToArray());
			});
			break;
		case EVisionRecoveryTabViewType.DirectionalFusion:
			VisionRecovery(() =>
			{
				CalabashController.Instance.PhantomBatchDirectRefiningRequest(SelectedVisionList.ToArray());
			});
			break;
		}
	}

	private CommonItemSmallItemGrid OnRewardLayoutUpdate()
	{
		return new CommonItemSmallItemGrid();
	}

	private VisionRecoveryTabItem OnInitTabItem()
	{
		return new VisionRecoveryTabItem
		{
			OnClickToggleCallBack = OnClickTabItemCallBack
		};
	}

	private void OnClickTabItemCallBack(EVisionRecoveryTabViewType type, UUIExtendToggle toggle)
	{
		UUIExtendToggle? currentSelectToggle = CurrentSelectToggle;
		if (currentSelectToggle != null)
		{
			currentSelectToggle.SetToggleStateForce((EToggleState)0, false, false, false);
		}
		CurrentSelectToggle = toggle;
		CurrentShowType = type;
		SelectedVisionList = new List<ISelectedData>();
		if (type == EVisionRecoveryTabViewType.NormalFusion)
		{
			BatchMaxNum = CalabashConfig.Instance.GetVisionBatchRecoveryMaxCount();
			LguiUtil.Instance.SetLocalTextNew(GetText(15), "VisionRecoveryTabView_Out_Btn_RandomModel");
			GetItem(14).SetUIActive(false);
		}
		else
		{
			int num = CalabashModel.Instance.DirectionalFusionTimeMax - CalabashModel.Instance.DirectionalFusionTime;
			BatchMaxNum = num * SlotMaxNum;
			LguiUtil.Instance.SetLocalTextNew(GetText(15), "VisionRecoveryTabView_Out_Btn_AimModel");
			GetItem(14).SetUIActive(true);
		}
		RefreshRecoverySlotPanel(SelectedVisionList);
		RefreshRewardItemTag();
		UiViewSequence?.PlaySequence("Change");
	}

	private void RefreshRewardItemTag()
	{
		foreach (CommonItemSmallItemGrid item in RewardLayout?.GetLayoutItemList() ?? new List<CommonItemSmallItemGrid>())
		{
			item.SetDirectionalFusionComponent((CurrentShowType == EVisionRecoveryTabViewType.DirectionalFusion) ? (-1) : 0);
		}
		foreach (CommonItemSmallItemGrid item2 in BatchRewardLayout?.GetLayoutItemList() ?? new List<CommonItemSmallItemGrid>())
		{
			item2.SetDirectionalFusionComponent((CurrentShowType == EVisionRecoveryTabViewType.DirectionalFusion) ? CalabashModel.Instance.DirectionalFusionTargetFetterGroup : 0);
		}
	}

	private void OnChangeSelectedFunction(List<ISelectedData> selectedDataList, SelectableExpData _)
	{
		SelectedVisionList = selectedDataList;
		RefreshRecoveryBatchPanel(SelectedVisionList);
	}

	private void OnRecoveryChoosePanelClose()
	{
		SelectedVisionList = new List<ISelectedData>();
		RefreshRecoveryChoosePanel(AllVisionItemInfoList, SelectedVisionList);
		RefreshRecoverySlotPanel(SelectedVisionList);
		RefreshRecoveryBatchPanel(SelectedVisionList);
		PlayBatchOutAnim();
		HideRecoveryChoosePanel();
	}

	private void OnVisionRecoveryResult(OneOf<PhantomBatchDirectRefiningResponse, PhantomRefiningResponse> response)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		EventSystem.Instance.Emit(EEventName.CalabashQuitInternalView);
		UiManager.Instance.OpenView(EUiViewName.VisionRecoveryResultView, response, (bool _2, int _3) =>
		{
			AllVisionItemInfoList = InventoryModel.Instance.GetUnEquipPhantomItemDataList();
			RemoveAllVisionItem();
			RefreshRecoverySlotPanel(SelectedVisionList);
			PlayBatchOutAnim();
			HideRecoveryChoosePanel();
		});
	}

	private void OnVisionRecoveryBatchResult(OneOf<PhantomBatchDirectRefiningResponse, PhantomBatchRefiningResponse> response)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		if (CurrentShowType == EVisionRecoveryTabViewType.DirectionalFusion)
		{
			int num = CalabashModel.Instance.DirectionalFusionTimeMax - CalabashModel.Instance.DirectionalFusionTime;
			BatchMaxNum = num * SlotMaxNum;
		}
		UiManager.Instance.OpenView(EUiViewName.VisionRecoveryBatchResultView, response, (bool _2, int _3) =>
		{
			AllVisionItemInfoList = InventoryModel.Instance.GetUnEquipPhantomItemDataList();
			RemoveAllVisionItem();
			RefreshRecoverySlotPanel(SelectedVisionList);
			if (CurrentShowType == EVisionRecoveryTabViewType.DirectionalFusion && CalabashModel.Instance.DirectionalFusionTimeMax - CalabashModel.Instance.DirectionalFusionTime <= 0)
			{
				OnRecoveryChoosePanelClose();
			}
		});
	}

	private void OnItemFuncValueChange(int uniqueId)
	{
		PhantomItemData phantomItemData = InventoryModel.Instance.GetPhantomItemData(uniqueId);
		if (phantomItemData != null)
		{
			int num = SelectedVisionList.FindIndex((ISelectedData value) => value.IncId == uniqueId);
			if (num >= 0 && phantomItemData.GetIsLock())
			{
				SelectedVisionList.RemoveAt(num);
				RefreshRecoveryBatchPanel(SelectedVisionList);
			}
			int num2 = FilterVisionItemInfoList.FindIndex((PhantomItemData visionData) => visionData.GetUniqueId() == uniqueId);
			if (num2 >= 0)
			{
				RecoveryChoosePanel.UpdatePartByIndex(num2);
			}
		}
	}

	private int RemoveInvalidSelectedVisions()
	{
		int num = 0;
		for (int num2 = SelectedVisionList.Count - 1; num2 >= 0; num2--)
		{
			int incId = SelectedVisionList[num2].IncId;
			PhantomItemData phantomItemData = InventoryModel.Instance.GetPhantomItemData(incId);
			if (phantomItemData == null || phantomItemData.GetIsLock())
			{
				SelectedVisionList.RemoveAt(num2);
				num++;
			}
		}
		if (num > 0)
		{
			RefreshRecoveryBatchPanel(SelectedVisionList);
		}
		return num;
	}

	private void SelectDirectionalFusionTarget()
	{
		DirectionalFusionItem?.RefreshItem();
		RefreshRewardItemTag();
		OnEnterDirectionalFusionModel();
	}

	private void PhantomDirectRefiningWeeklyReset()
	{
		UiManager.Instance.CloseView(EUiViewName.CalabashRootView);
	}

	private void OnVisionChooseSortRefresh(List<PhantomItemData> list)
	{
		if (list != null)
		{
			FilterVisionItemInfoList = list;
		}
	}

	private void OnClickSelectAllToggle(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		if ((int)state == 0)
		{
			RemoveAllVisionItem();
		}
		else
		{
			BatchQuickAddVisionItem();
		}
	}

	public override UUIItem[]? GetGuideUiItemAndUiItemForShowEx(string[] configParams)
	{
		if (configParams[0] == "Filter")
		{
			UUIItem filterToggleItem = RecoveryChoosePanel.GetFilterToggleItem();
			if (filterToggleItem == null)
			{
				return null;
			}
			return new UUIItem[2] { filterToggleItem, filterToggleItem };
		}
		return null;
	}
}
