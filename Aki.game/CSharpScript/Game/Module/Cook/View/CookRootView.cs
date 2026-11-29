using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using CSharpScript.Game.Module.FilterSort.Sort.SortEntrance;
using CSharpScript.Game.Module.Interaction;
using CSharpScript.Game.Module.Manufacture.Common;
using CSharpScript.Game.Module.UiCamera;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Cook.View;

public class CookRootView(UiViewInfo viewInfo) : UiViewBase(viewInfo), IUiViewCameraBehavior
{
	public enum ECookMainDefine
	{
		CookListTypeHorizontalLayout,
		CookListTypeHorizontalLayoutItem,
		ItemLoopScroll,
		FilterItem,
		IngredientDetail,
		CookLevelExtendToggle,
		CookLevelSprite,
		RedDotItem,
		NoItem,
		TxtConfirm,
		SortItem,
		PnlStar,
		PnlTime,
		TxtTime
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003C_003COnBeginPlayCookSuccessDisplay_003Eg__Temp_007C63_0_003Ed : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CookRootView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			CookRootView cookRootView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0081;
				}
				if (cookRootView.ChildPopView != null)
				{
					UniTask val2 = cookRootView.ChildPopView.PlaySequenceAsync("Close", new CustomPromise<bool>(), blockClick: true);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003COnBeginPlayCookSuccessDisplay_003Eg__Temp_007C63_0_003Ed>(ref val, ref this);
						return;
					}
					goto IL_0081;
				}
				goto end_IL_000e;
				IL_0081:
				val.GetResult();
				cookRootView.ChildPopView.PopItem?.SetActive(visibility: false);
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

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass61_0
	{
		public CookRootView _003C_003E4__this;

		public int index;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeShowAsyncImplement_003Ed__23 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CookRootView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			CookRootView cookRootView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0085;
				}
				if (UiCameraModel.Instance.IsPlayingBlendInSequence() && cookRootView.WaitUiBlendInCameraSequenceFinished != null)
				{
					UniTask promise = cookRootView.WaitUiBlendInCameraSequenceFinished.Promise;
					val = promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeShowAsyncImplement_003Ed__23>(ref val, ref this);
						return;
					}
					goto IL_0085;
				}
				goto end_IL_000e;
				IL_0085:
				val.GetResult();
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

		public CookRootView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			CookRootView cookRootView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					cookRootView.CookTipsView = new CookingIngredientsView();
					cookRootView.MainTypeVertical = new GenericLayout<MainTypeItem, ECookListType>((UUILayoutBase)(object)cookRootView.GetHorizontalLayout(0), cookRootView.InitMainTypeItem);
					UniTask val = UniTask.WhenAll(new UniTask[3]
					{
						cookRootView.CookTipsView.CreateByActorAsync(((UActorComponent)cookRootView.GetItem(4)).GetOwner()),
						cookRootView.MainTypeVertical.RefreshByDataAsync(new List<ECookListType>
						{
							ECookListType.Cooking,
							ECookListType.Machining
						}),
						UniTask<bool>.op_Implicit(CookController.Instance.SendCookingDataRequestAsync())
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__20>(ref val2, ref this);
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

	public const int TIMERGAP = 1000;

	private int SelectedCookingIndex;

	private int SelectedMachiningIndex;

	private GenericLayout<MainTypeItem, ECookListType>? MainTypeVertical;

	private LoopScrollView<CookMediumItemGrid, ICookItemData>? CookItemScrollView;

	private List<ICookingData> CookItemDataList = new List<ICookingData>();

	private List<IMachiningData> MachiningDataList = new List<IMachiningData>();

	private CookingIngredientsView? CookTipsView;

	private FilterEntrance<ICookItemData>? FilterComponent;

	private SortEntrance<ICookItemData>? SortComponent;

	private bool IsSwitchType;

	private StarLevelComponent? StartLevelComponent;

	private CustomPromise? WaitUiBlendInCameraSequenceFinished;

	private UiCameraHandleData? ViewHandleData;

	private bool IsEnterSequenceCompleted;

	private TimerHandle? RefreshTimer;

	protected override void OnRegisterComponent()
	{
		int num = 14;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUILoopScrollViewComponent));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (6, typeof(UUISprite));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIText));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		num2++;
		span[num2] = (11, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (12, typeof(UUIItem));
		num2++;
		span[num2] = (13, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (5, new Action(OnShowCookLevelView));
		BtnBindInfo = list2;
	}

	public void PushCameraHandleByOpenView(EUiViewName viewName, int viewId, EUiCameraHandleOperationType operationType)
	{
		if (OpenParam is ICookOpenParam cookOpenParam && !string.IsNullOrEmpty(cookOpenParam.UiCameraName))
		{
			bool blend = operationType == EUiCameraHandleOperationType.Blend;
			ViewHandleData = UiCameraModel.Instance.PushCameraHandleByHandleName(cookOpenParam.UiCameraName, blend);
		}
		else
		{
			UiCameraController.Instance.PushCameraHandleByOpenView(viewName, viewId, operationType);
		}
	}

	public void PopCameraHandleByCloseView(EUiViewName viewName, EUiViewName? nextViewName, int closeViewId, EUiCameraHandleOperationType operationType)
	{
		if (ViewHandleData != null)
		{
			UiCameraModel.Instance.PopCameraHandle(ViewHandleData);
			ViewHandleData = null;
		}
		else
		{
			UiCameraController.Instance.PopCameraHandleByCloseView(viewName, nextViewName, closeViewId, operationType);
		}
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
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Expected Obj, but got Unknown
		CookItemScrollView = new LoopScrollView<CookMediumItemGrid, ICookItemData>(GetLoopScrollViewComponent(2), TWeakObjectPtr<AUIBaseActor>.op_Implicit(GetLoopScrollViewComponent(2).TemplateGrid), OnGridProxyCreate);
		FilterComponent = new FilterEntrance<ICookItemData>(GetItem(3), OnFilterRefresh);
		SortComponent = new SortEntrance<ICookItemData>(GetItem(10), OnSortRefresh);
		SortComponent.SetSortToggleState(isAscending: true);
		LguiUtil.Instance.SetLocalText(GetText(9), "CookLevelButtonText");
		StartLevelComponent = new StarLevelComponent((UUILayoutBase)(object)GetHorizontalLayout(11));
		if (!InteractionModel.Instance.CurrentInteractEntityId.HasValue)
		{
			Log.Instance.Info((ELogModule)169, (ELogAuthor)65, "[LevelEventOpenSystem] 打开烹饪界面时找不到交互对象，直接关闭界面", default(ReadOnlySpan<(string, object)>));
			CloseMe();
		}
		WaitUiBlendInCameraSequenceFinished = new CustomPromise();
		CookModel instance = CookModel.Instance;
		instance.CurrentInteractCreatureDataLongId = InteractionModel.Instance.InteractCreatureDataLongId.Value;
		instance.CurrentCookListType = ECookListType.Cooking;
		ShowCookMainView();
		CookController.Instance.TryRequestChangeEntityStateByEvent(ECookMechanismState.EnterUi, this);
		EventSystem.Instance.Add(EEventName.OnExecuteUiCameraSequenceEvent, (Delegate)new Action<string>(OnExecuteUiCameraSequenceEvent));
		EventSystem.Instance.Add(EEventName.CloseCookRole, (Action)CloseCookRole);
	}

	protected override void OnBeforeShow()
	{
		ChildPopView?.PopItem?.SetMaskResponsibleState(state: false);
	}

	[AsyncStateMachine(typeof(_003COnBeforeShowAsyncImplement_003Ed__23))]
	protected override UniTask OnBeforeShowAsyncImplement()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeShowAsyncImplement_003Ed__23 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeShowAsyncImplement_003Ed__23>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnAfterShow()
	{
		RefreshPopItemVisible();
		WaitUiBlendInCameraSequenceFinished = null;
	}

	private void RefreshPopItemVisible()
	{
		CommonPopViewBase commonPopViewBase = ChildPopView?.PopItem;
		if (commonPopViewBase != null && !IsEnterSequenceCompleted)
		{
			bool flag = !UiCameraModel.Instance.IsPlayingBlendInSequence();
			if (commonPopViewBase.GetActive() != flag)
			{
				commonPopViewBase.SetActive(flag);
			}
		}
	}

	protected override void OnAfterPlayStartSequence()
	{
		int selectedCookingIndex = SelectedCookingIndex;
		CookItemScrollView.DeselectCurrentGridProxy();
		CookItemScrollView.ScrollToGridIndex(selectedCookingIndex);
		CookItemScrollView.SelectGridProxy(selectedCookingIndex);
	}

	private void CheckShowTab()
	{
		CookModel.Instance.CurrentCookViewType = ECookDataType.CookMain;
		List<MainTypeItem> layoutItemList = MainTypeVertical.GetLayoutItemList();
		bool flag = false;
		for (int i = 0; i < layoutItemList.Count; i++)
		{
			MainTypeItem mainTypeItem = layoutItemList[i];
			if (GetItemListByType(mainTypeItem.GetMainType()).Count > 0 || i == layoutItemList.Count - 1)
			{
				mainTypeItem.SetUiActive(visibility: true);
				if (!flag)
				{
					MainTypeVertical.SelectGridProxy(mainTypeItem.GridIndex);
					CookModel.Instance.CurrentCookListType = mainTypeItem.GetMainType();
					flag = true;
				}
			}
			else
			{
				mainTypeItem.SetUiActive(visibility: false);
			}
		}
	}

	private void ShowCookMainView()
	{
		CheckShowTab();
		SetCookLevelSprite();
		FilterComponent.UpdateData(EFilterSortGroupId.CookList, GetItemList());
		int uniqueIdByGroupId = FilterComponent.GetUniqueIdByGroupId(EFilterSortGroupId.CookList);
		SortComponent.SetFilterUniqueId(uniqueIdByGroupId);
		SortComponent.SetResultDataDirty();
		SortComponent.UpdateData(EFilterSortGroupId.CookList, GetItemList());
		int uniqueIdByGroupId2 = SortComponent.GetUniqueIdByGroupId(EFilterSortGroupId.CookList);
		FilterComponent.SetSortUniqueId(uniqueIdByGroupId2);
		OnShowRedDot();
		int cookerMaxLevel = CookModel.Instance.GetCookerMaxLevel();
		int cookingLevel = CookModel.Instance.GetCookerInfo().CookingLevel;
		StartLevelComponent.ShowLevel(cookingLevel, cookerMaxLevel);
		RefreshLimitTime();
	}

	private void OnShowCookRoleView(int id)
	{
		ShowCookRoleView(id);
	}

	private void ShowCookRoleView(int id)
	{
		UiManager.Instance.OpenView(EUiViewName.CookRoleView, id);
	}

	private void OnShowCookLevelView()
	{
		ShowCookLevelView();
	}

	private void ShowCookLevelView()
	{
		UiManager.Instance.OpenView(EUiViewName.CookLevelView);
	}

	protected override void OnAfterHide()
	{
		NewFlagModel.Instance.SaveNewFlagConfig(ELocalStoragePlayerKey.CookerLevelKey);
	}

	protected override void OnAddEventListener()
	{
		//IL_018c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a3: Expected Obj, but got Unknown
		EventSystem.Instance.Add(EEventName.UpdateFormula, (Action)UpdateCookItemScroll);
		EventSystem.Instance.Add(EEventName.CookSuccess, (Action)OnCookSuccess);
		EventSystem.Instance.Add(EEventName.CookFail, (Action)OnCookFail);
		EventSystem.Instance.Add(EEventName.MachiningSuccess, (Action)OnMachiningSuccess);
		EventSystem.Instance.Add(EEventName.MachiningStudyFail, (Action)OnMachiningStudyFail);
		EventSystem.Instance.Add(EEventName.GetCookData, (Action)ShowCookMainView);
		EventSystem.Instance.Add(EEventName.OpenCookRole, (Delegate)new Action<int>(OnShowCookRoleView));
		EventSystem.Instance.Add(EEventName.OpenCookLevel, (Action)OnShowCookLevelView);
		EventSystem.Instance.Add(EEventName.OnBeginPlayCookSuccessDisplay, (Action)OnBeginPlayCookSuccessDisplay);
		EventSystem.Instance.Add(EEventName.OnBeginPlayCookFailDisplay, (Action)OnBeginPlayCookFailDisplay);
		EventSystem.Instance.Add(EEventName.OnPlayCookSuccessDisplayFinished, (Action)OnPlayCookSuccessDisplayFinished);
		EventSystem.Instance.Add<EUiViewName, int>(EEventName.CloseView, OnCloseView);
		InputDistributeController.Instance.BindAction("UI左键点击", OnSkipSequenceForAction);
		InputDistributeController.Instance.BindTouch(0, OnSkipSequenceForTouch);
		RefreshTimer = TimerSystem.Instance.Forever((TTimerAction)OnSecondTimerRefresh, 1000f, 1f, (Stat)null, (string)null, true);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.UpdateFormula, (Action)UpdateCookItemScroll);
		EventSystem.Instance.Remove(EEventName.CookSuccess, (Action)OnCookSuccess);
		EventSystem.Instance.Remove(EEventName.CookFail, (Action)OnCookFail);
		EventSystem.Instance.Remove(EEventName.MachiningSuccess, (Action)OnMachiningSuccess);
		EventSystem.Instance.Remove(EEventName.MachiningStudyFail, (Action)OnMachiningStudyFail);
		EventSystem.Instance.Remove(EEventName.GetCookData, (Action)ShowCookMainView);
		EventSystem.Instance.Remove(EEventName.OpenCookRole, (Delegate)new Action<int>(OnShowCookRoleView));
		EventSystem.Instance.Remove(EEventName.OpenCookLevel, (Action)OnShowCookLevelView);
		EventSystem.Instance.Remove(EEventName.OnBeginPlayCookSuccessDisplay, (Action)OnBeginPlayCookSuccessDisplay);
		EventSystem.Instance.Remove(EEventName.OnBeginPlayCookFailDisplay, (Action)OnBeginPlayCookFailDisplay);
		EventSystem.Instance.Remove(EEventName.OnPlayCookSuccessDisplayFinished, (Action)OnPlayCookSuccessDisplayFinished);
		EventSystem.Instance.Remove(EEventName.CloseView, (Delegate)new Action<EUiViewName, int>(OnCloseView));
		InputDistributeController.Instance.UnBindAction("UI左键点击", OnSkipSequenceForAction);
		InputDistributeController.Instance.UnBindTouch(0, OnSkipSequenceForTouch);
		if (RefreshTimer != null && TimerSystem.Instance.Has(RefreshTimer))
		{
			TimerSystem.Instance.Remove(RefreshTimer);
			RefreshTimer = null;
		}
	}

	private MainTypeItem InitMainTypeItem()
	{
		MainTypeItem mainTypeItem = new MainTypeItem();
		mainTypeItem.SetMainTypeCallback(OnSwitchCallback);
		return mainTypeItem;
	}

	private void OnSecondTimerRefresh(float _)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		RefreshLimitTime();
		CookTipsView?.OnSecondTimerRefresh();
		if (CheckIsLimitCountRefresh() || CheckHasItemTimeoutStateChanged())
		{
			UniTaskExtensions.ContinueWith<bool>(CookController.Instance.SendCookingDataRequestAsync(), (Action<bool>)((bool result) =>
			{
				if (result)
				{
					UpdateCookItemScroll();
				}
			}));
		}
		else
		{
			if (!CheckHasItemTimeOut())
			{
				return;
			}
			UniTaskExtensions.ContinueWith<bool>(CookController.Instance.SendCookingDataRequestAsync(), (Action<bool>)((bool result) =>
			{
				if (result)
				{
					FilterComponent.UpdateData(EFilterSortGroupId.CookList, GetItemList());
					int uniqueIdByGroupId = FilterComponent.GetUniqueIdByGroupId(EFilterSortGroupId.CookList);
					SortComponent.SetFilterUniqueId(uniqueIdByGroupId);
				}
			}));
		}
	}

	private void RefreshLimitTime()
	{
		string refreshLimitTime = CookModel.Instance.GetRefreshLimitTime();
		if (refreshLimitTime != null)
		{
			GetItem(12).SetUIActive(true);
			LguiUtil.Instance.SetLocalTextNew(GetText(13), "RefreshTime", new _003C_003Ez__ReadOnlySingleElementList<object>(refreshLimitTime));
		}
		else
		{
			GetItem(12).SetUIActive(false);
		}
	}

	private bool CheckIsLimitCountRefresh()
	{
		return CookModel.Instance.GetRefreshLimitTimeValue() <= 0.0;
	}

	private bool CheckHasItemTimeoutStateChanged()
	{
		return CookModel.Instance.CheckHasItemTimeoutStateChangedCore();
	}

	private bool CheckHasItemTimeOut()
	{
		if (CookModel.Instance.CurrentCookListType == ECookListType.Cooking)
		{
			List<ICookItemData> itemList = GetItemList();
			for (int i = 0; i < itemList.Count; i++)
			{
				ICookingData cookingData = (ICookingData)itemList[i];
				if (cookingData.ExistEndTime > 0.0 && !TimeUtil.Instance.IsInTimeSpan(cookingData.ExistStartTime, cookingData.ExistEndTime))
				{
					return true;
				}
			}
		}
		return false;
	}

	private CookMediumItemGrid OnGridProxyCreate()
	{
		CookMediumItemGrid cookMediumItemGrid = new CookMediumItemGrid();
		cookMediumItemGrid.BindOnExtendToggleStateChanged(OnCookItemClick);
		return cookMediumItemGrid;
	}

	private void SetCookLevelSprite()
	{
		string resourcePath = UiResourceConfig.Instance.GetResourcePath("SP_CookLevel");
		SetSpriteByPath(resourcePath, GetSprite(6), setSize: false);
	}

	private void OnShowRedDot()
	{
		UUIItem item = GetItem(7);
		RedDotController.Instance.BindRedDot(ERedDotName.CookerLevel, item);
	}

	public void DisableRedDot()
	{
		RedDotController.Instance.UnBindRedDot(ERedDotName.CookerLevel);
	}

	private void OnExecuteUiCameraSequenceEvent(string sequenceEventName)
	{
		if (!(sequenceEventName != "OnBlackScreen"))
		{
			ChildPopView?.PlayLevelSequenceByName("BlackScreenShow", blockClick: false);
			if (WaitUiBlendInCameraSequenceFinished != null && WaitUiBlendInCameraSequenceFinished.IsPending)
			{
				WaitUiBlendInCameraSequenceFinished.SetResult();
			}
			IsEnterSequenceCompleted = true;
		}
	}

	private void OnFilterRefresh(List<ICookItemData> list, bool isOutSideChange, EFilterSortType t)
	{
		CookItemScrollView.DeselectCurrentGridProxy();
		SelectedCookingIndex = 0;
		OnFilterSortRefresh(list);
	}

	private void OnSortRefresh(List<ICookItemData> list, bool isOutSideChange, EFilterSortType t)
	{
		OnFilterSortRefresh(list);
	}

	private void OnFilterSortRefresh(List<ICookItemData> list)
	{
		if (CookModel.Instance.CurrentCookListType == ECookListType.Cooking)
		{
			CookItemDataList = new List<ICookingData>();
			foreach (ICookItemData item2 in list)
			{
				if (item2 is ICookingData cookingData && (cookingData.IsUnLock || cookingData.ExistEndTime <= 0.0 || TimeUtil.Instance.IsInTimeSpan(cookingData.ExistStartTime, cookingData.ExistEndTime)))
				{
					CookItemDataList.Add(cookingData);
				}
			}
		}
		else
		{
			MachiningDataList = new List<IMachiningData>();
			foreach (ICookItemData item3 in list)
			{
				if (item3 is IMachiningData item)
				{
					MachiningDataList.Add(item);
				}
			}
		}
		RefreshItemScrollView(() =>
		{
			if (list.Count > 0)
			{
				SetSelectedCookItem(isNeedScroll: true);
			}
		});
		if (list.Count == 0)
		{
			GetItem(8).SetUIActive(true);
			CookTipsView.SetUiActive(visibility: false);
		}
		else
		{
			GetItem(8).SetUIActive(false);
			CookTipsView.SetUiActive(visibility: true);
		}
	}

	private void UpdateCookItemScroll()
	{
		if (CookModel.Instance.CurrentCookListType == ECookListType.Cooking)
		{
			FilterComponent.UpdateData(EFilterSortGroupId.CookList, GetItemList());
			int uniqueIdByGroupId = FilterComponent.GetUniqueIdByGroupId(EFilterSortGroupId.CookList);
			SortComponent.SetFilterUniqueId(uniqueIdByGroupId);
			SortComponent.SetResultDataDirty();
			SortComponent.UpdateData(EFilterSortGroupId.CookList, GetItemList());
			int uniqueIdByGroupId2 = SortComponent.GetUniqueIdByGroupId(EFilterSortGroupId.CookList);
			FilterComponent.SetSortUniqueId(uniqueIdByGroupId2);
		}
		else
		{
			FilterComponent.UpdateData(EFilterSortGroupId.CookMachiningList, GetItemList());
			int uniqueIdByGroupId3 = FilterComponent.GetUniqueIdByGroupId(EFilterSortGroupId.CookMachiningList);
			SortComponent.SetFilterUniqueId(uniqueIdByGroupId3);
			SortComponent.SetResultDataDirty();
			SortComponent.UpdateData(EFilterSortGroupId.CookMachiningList, GetItemList());
			int uniqueIdByGroupId4 = SortComponent.GetUniqueIdByGroupId(EFilterSortGroupId.CookMachiningList);
			FilterComponent.SetSortUniqueId(uniqueIdByGroupId4);
		}
	}

	private void OnCookSuccess()
	{
		UpdateTipsViewWithSavedData();
	}

	private void OnCookFail()
	{
		UpdateTipsViewWithSavedData();
	}

	private void OnMachiningSuccess()
	{
		UpdateTipsViewWithSavedData();
	}

	private void OnMachiningStudyFail()
	{
		UpdateTipsViewWithSavedData();
	}

	private void UpdateTipsViewWithSavedData(bool isNeedScroll = true)
	{
		RefreshItemScrollView(() =>
		{
			SetSelectedCookItem(isNeedScroll);
		});
		CookTipsView.RefreshTipsWithSavedData();
	}

	private void SwitchMainTitleByListType()
	{
		ChildPopView?.PopItem?.SetTitleVisible(bVisible: true);
		switch (CookModel.Instance.CurrentCookListType)
		{
		case ECookListType.Cooking:
			ChildPopView?.PopItem?.SetTitleText(TextConfig.Instance.GetTextContentIdById("MakingDishes") ?? "");
			break;
		case ECookListType.Machining:
			ChildPopView?.PopItem?.SetTitleText(TextConfig.Instance.GetTextContentIdById("MakingAccessory") ?? "");
			break;
		}
	}

	private List<ICookItemData> GetItemListByType(ECookListType type)
	{
		if (type == ECookListType.Cooking)
		{
			return CookModel.Instance.GetCookingDataList().ConvertAll((Converter<ICookingData, ICookItemData>)((ICookingData v) => v));
		}
		return CookModel.Instance.GetMachiningDataList().ConvertAll((Converter<IMachiningData, ICookItemData>)((IMachiningData v) => v));
	}

	private List<ICookItemData> GetItemList()
	{
		return GetItemListByType(CookModel.Instance.CurrentCookListType);
	}

	private void RefreshItemScrollView(Action refreshDoneCallback)
	{
		CookItemScrollView.DeselectCurrentGridProxy();
		if (CookModel.Instance.CurrentCookListType == ECookListType.Cooking)
		{
			CookItemScrollView.RefreshByData(CookItemDataList.ConvertAll((Converter<ICookingData, ICookItemData>)((ICookingData v) => v)), keepContentPosition: false, refreshDoneCallback);
		}
		else
		{
			CookItemScrollView.RefreshByData(MachiningDataList.ConvertAll((Converter<IMachiningData, ICookItemData>)((IMachiningData v) => v)), keepContentPosition: false, refreshDoneCallback);
		}
	}

	private void SetSelectedCookItem(bool isNeedScroll = false)
	{
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		_003C_003Ec__DisplayClass61_0 CS_0024_003C_003E8__locals8 = new _003C_003Ec__DisplayClass61_0();
		CS_0024_003C_003E8__locals8._003C_003E4__this = this;
		CS_0024_003C_003E8__locals8.index = 0;
		if (CookModel.Instance.CurrentCookListType == ECookListType.Cooking)
		{
			CS_0024_003C_003E8__locals8.index = SelectedCookingIndex;
			CookTipsView.RefreshTips(CookItemDataList[CS_0024_003C_003E8__locals8.index]);
		}
		else
		{
			CS_0024_003C_003E8__locals8.index = SelectedMachiningIndex;
			CookTipsView.RefreshTips(MachiningDataList[CS_0024_003C_003E8__locals8.index]);
		}
		CookItemScrollView.DeselectCurrentGridProxy();
		if (isNeedScroll)
		{
			UniTaskExtensions.Forget(Temp());
		}
		CookItemScrollView.SelectGridProxy(CS_0024_003C_003E8__locals8.index);
		[AsyncStateMachine(typeof(_003C_003Ec__DisplayClass61_0._003C_003CSetSelectedCookItem_003Eg__Temp_007C0_003Ed))]
		UniTask Temp()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003Ec__DisplayClass61_0._003C_003CSetSelectedCookItem_003Eg__Temp_007C0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = CS_0024_003C_003E8__locals8;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003Ec__DisplayClass61_0._003C_003CSetSelectedCookItem_003Eg__Temp_007C0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}
	}

	protected override void OnBeforeDestroy()
	{
		EventSystem.Instance.Remove(EEventName.OnExecuteUiCameraSequenceEvent, (Delegate)new Action<string>(OnExecuteUiCameraSequenceEvent));
		EventSystem.Instance.Remove(EEventName.CloseCookRole, (Action)CloseCookRole);
		CookController.Instance.TryRequestChangeEntityStateByEvent(ECookMechanismState.CloseUi, this);
		CookController.Instance.ClearCookDisplay();
		DisableRedDot();
		if (CookItemScrollView != null)
		{
			CookItemScrollView.ClearGridProxies();
			CookItemScrollView = null;
		}
		if (FilterComponent != null)
		{
			FilterComponent.Destroy();
			FilterComponent = null;
		}
		if (SortComponent != null)
		{
			SortComponent.Destroy();
		}
		if (MainTypeVertical != null)
		{
			MainTypeVertical.ClearChildren();
			MainTypeVertical = null;
		}
		StartLevelComponent.Clear();
		CookModel instance = CookModel.Instance;
		instance.CurrentCookRoleId = null;
		instance.ClearCookRoleItemDataList();
		WaitUiBlendInCameraSequenceFinished = null;
	}

	private void OnBeginPlayCookSuccessDisplay()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.Forget(Temp());
		[AsyncStateMachine(typeof(_003C_003COnBeginPlayCookSuccessDisplay_003Eg__Temp_007C63_0_003Ed))]
		UniTask Temp()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003COnBeginPlayCookSuccessDisplay_003Eg__Temp_007C63_0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = this;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003COnBeginPlayCookSuccessDisplay_003Eg__Temp_007C63_0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}
	}

	private void OnBeginPlayCookFailDisplay()
	{
		ChildPopView?.PopItem?.SetUiActive(visibility: false);
	}

	private void OnPlayCookSuccessDisplayFinished()
	{
		CookController.Instance.TryRequestChangeEntityStateByEvent(ECookMechanismState.CookDone, this);
	}

	private void OnCloseView(EUiViewName viewName, int viewId)
	{
		if (!(viewName != EUiViewName.CompositeRewardView))
		{
			ChildPopView?.PopItem?.SetActive(visibility: true);
			ChildPopView?.PlayLevelSequenceByName("Start", blockClick: false);
		}
	}

	private void CloseCookRole()
	{
		CookTipsView.RefreshCooking();
	}

	private void OnSkipSequence()
	{
		if (CookController.Instance.IsPlayingSuccessDisplay)
		{
			CookController.Instance.SkipCookSuccessDisplay();
		}
		else if (CookController.Instance.IsPlayingFailDisplay)
		{
			CookController.Instance.SkipCookFailDisplay();
		}
	}

	private void OnSkipSequenceForAction(string arg1, InputDistributeDefine.EActionType arg2, InputIdentification arg3)
	{
		OnSkipSequence();
	}

	private void OnSkipSequenceForTouch(string arg1, InputDistributeDefine.ITouchData arg2, InputIdentification arg3)
	{
		OnSkipSequence();
	}

	private void OnSwitchCallback(int mainType)
	{
		if (CookModel.Instance.CurrentCookListType != (ECookListType)mainType)
		{
			if (mainType == 0)
			{
				CookModel.Instance.CurrentCookListType = ECookListType.Cooking;
				EventSystem.Instance.Emit(EEventName.SwitchCookType);
				GetItem(3).SetUIActive(true);
				IsSwitchType = true;
				UpdateCookItemScroll();
			}
			else
			{
				CookModel.Instance.CurrentCookListType = ECookListType.Machining;
				EventSystem.Instance.Emit(EEventName.SwitchCookType);
				IsSwitchType = true;
				GetItem(3).SetUIActive(false);
				UpdateCookItemScroll();
			}
			SwitchMainTitleByListType();
			IsSwitchType = false;
		}
	}

	private void OnCookItemClick(MediumItemGridExtendCallback callbackParameter)
	{
		int num = 0;
		ICookItemData cookItemData = callbackParameter.Data as ICookItemData;
		CookItemScrollView.DeselectCurrentGridProxy();
		if (cookItemData.MainType == ECookListType.Cooking)
		{
			ICookingData cookingData = cookItemData as ICookingData;
			SelectedCookingIndex = CookItemDataList.IndexOf(cookingData);
			num = SelectedCookingIndex;
			CookTipsView.RefreshTips(cookingData);
		}
		else
		{
			IMachiningData machiningData = cookItemData as IMachiningData;
			SelectedMachiningIndex = MachiningDataList.IndexOf(machiningData);
			num = SelectedMachiningIndex;
			CookTipsView.RefreshTips(machiningData);
		}
		if (CookItemScrollView.IsGridDisplaying(num))
		{
			if (cookItemData.IsNew && !IsSwitchType)
			{
				NewFlagModel.Instance.RemoveNewFlag(ELocalStoragePlayerKey.CookerLevelKey, cookItemData.ItemId);
				cookItemData.IsNew = false;
			}
			CookItemScrollView.SelectGridProxy(num);
			CookItemScrollView.RefreshGridProxy(num);
			SwitchMainTitleByListType();
			IsSwitchType = false;
		}
	}

	public override UUIItem[]? GetGuideUiItemAndUiItemForShowEx(string[] configParams)
	{
		UUIItem guideUiItem = GetGuideUiItem(configParams[0]);
		if (guideUiItem != null)
		{
			return new UUIItem[2] { guideUiItem, guideUiItem };
		}
		int num = int.Parse(configParams[0]);
		LoopScrollView<CookMediumItemGrid, ICookItemData>? cookItemScrollView = CookItemScrollView;
		if (cookItemScrollView == null || !cookItemScrollView.DataInited)
		{
			return null;
		}
		if (num != 0)
		{
			UUIItem gridAndScrollToByJudge = CookItemScrollView.GetGridAndScrollToByJudge(num, (object tempItemId, ICookItemData picked) =>
			{
				if (picked.MainType != ECookListType.Cooking)
				{
					return false;
				}
				ICookingData cookingData = (ICookingData)picked;
				return cookingData.SubType == ESubCookDataType.CookMenu && (int)tempItemId == cookingData.DataId;
			});
			if (gridAndScrollToByJudge != null)
			{
				return new UUIItem[2] { gridAndScrollToByJudge, gridAndScrollToByJudge };
			}
		}
		else
		{
			UUIItem gridByDisplayIndex = CookItemScrollView.GetGridByDisplayIndex(0);
			if (gridByDisplayIndex != null)
			{
				return new UUIItem[2] { gridByDisplayIndex, gridByDisplayIndex };
			}
		}
		Log.Instance.Error((ELogModule)52, (ELogAuthor)16, "烹饪界面聚焦引导的额外参数配置错误", new ReadOnlySpan<(string, object)>(("configParams", (object)configParams)));
		return null;
	}
}
