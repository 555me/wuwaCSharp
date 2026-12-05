using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using CSharpScript.Game.Module.FilterSort.Sort.SortEntrance;
using CSharpScript.Game.Module.Interaction;
using CSharpScript.Game.Module.Manufacture.Common;
using CSharpScript.Game.Module.Manufacture.Compose.Item;
using CSharpScript.Game.Module.UiCamera;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Manufacture.Compose.View;

public class ComposeRootView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	private class EComposeRootDefine
	{
		public const int ComposeListTypeHorizontalLayout = 0;

		public const int ComposeListTypeHorizontalLayoutItem = 1;

		public const int ItemLoopScroll = 2;

		public const int FilterItem = 3;

		public const int IngredientDetail = 4;

		public const int ComposeLevelButton = 5;

		public const int ComposeLevelSprite = 6;

		public const int RedDotItem = 7;

		public const int NoItem = 8;

		public const int TxtConfirm = 9;

		public const int SortItem = 10;

		public const int PnlStar = 11;

		public const int PnlTime = 12;

		public const int TxtTime = 13;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003C_003COnBeginPlayCompositeWorkingDisplay_003Eg__Temp_007C35_0_003Ed : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ComposeRootView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ComposeRootView composeRootView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_007e;
				}
				if (composeRootView.ChildPopView != null)
				{
					UniTask val2 = composeRootView.ChildPopView.PlaySequenceAsync("Close", new CustomPromise<bool>(), blockClick: true);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003COnBeginPlayCompositeWorkingDisplay_003Eg__Temp_007C35_0_003Ed>(ref val, ref this);
						return;
					}
					goto IL_007e;
				}
				goto end_IL_000e;
				IL_007e:
				val.GetResult();
				composeRootView.ChildPopView.PopItem.SetActive(visibility: false);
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
	private struct _003C_003COnSecondTimerRefresh_003Eg__Temp_007C31_0_003Ed : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ComposeRootView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			//IL_001b: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ComposeRootView composeRootView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = ComposeController.Instance.SendSynthesisInfoRequestAsync();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003COnSecondTimerRefresh_003Eg__Temp_007C31_0_003Ed>(ref val2, ref this);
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
				composeRootView.OnCookResponse();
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
	private struct _003C_003COnSecondTimerRefresh_003Eg__Temp_007C31_1_003Ed : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ComposeRootView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			//IL_001b: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ComposeRootView composeRootView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = ComposeController.Instance.SendSynthesisInfoRequestAsync();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003COnSecondTimerRefresh_003Eg__Temp_007C31_1_003Ed>(ref val2, ref this);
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
				composeRootView.KeepSelectOnSort = false;
				composeRootView.SwitchComposeItemScroll();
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
	private struct _003COnBeforeShowAsyncImplement_003Ed__23 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ComposeRootView _003C_003E4__this;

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
			ComposeRootView composeRootView = _003C_003E4__this;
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
				if (UiCameraModel.Instance.IsPlayingBlendInSequence() && composeRootView.WaitUiBlendInCameraSequenceFinished != null)
				{
					UniTask promise = composeRootView.WaitUiBlendInCameraSequenceFinished.Promise;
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

		public ComposeRootView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ComposeRootView composeRootView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					composeRootView.ComposeDetailsInfoView = new ComposeIngredientsView();
					composeRootView.MainTypeHorizontal = new GenericLayout<MainTypeItem, EComposeListType>((UUILayoutBase)(object)composeRootView.GetHorizontalLayout(0), composeRootView.InitMainTypeItem);
					UniTask val = UniTask.WhenAll(new UniTask[3]
					{
						composeRootView.MainTypeHorizontal.RefreshByDataAsync(new _003C_003Ez__ReadOnlyArray<EComposeListType>(new EComposeListType[3]
						{
							EComposeListType.ReagentProduction,
							EComposeListType.Structure,
							EComposeListType.Purification
						})),
						composeRootView.ComposeDetailsInfoView.CreateByActorAsync(((UActorComponent)composeRootView.GetItem(4)).GetOwner()),
						ComposeController.Instance.SendSynthesisInfoRequestAsync()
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
				composeRootView.ComposeDetailsInfoView.SetActive(visibility: true);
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

	private const int TIMERGAP = 1000;

	private int SelectedReagentProductionIndex;

	private int SelectedStructureIndex;

	private int SelectedPurificationIndex;

	private ComposeIngredientsView? ComposeDetailsInfoView;

	private GenericLayout<MainTypeItem, EComposeListType>? MainTypeHorizontal;

	private LoopScrollView<ComposeMediumItemGrid, IBaseItemData>? ComposeItemScrollView;

	private FilterEntrance<IBaseItemData>? FilterComponent;

	private SortEntrance<IBaseItemData>? SortComponent;

	private List<IReagentProductionData> ReagentProductionDataList = new List<IReagentProductionData>();

	private List<IStructureData> StructureDataList = new List<IStructureData>();

	private List<IPurificationData> PurificationDataList = new List<IPurificationData>();

	private StarLevelComponent? StartLevelComponent;

	private bool KeepSelectOnSort;

	private bool IsEnterSequenceCompleted;

	private CustomPromise? WaitUiBlendInCameraSequenceFinished;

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
		span2[num] = (5, new Action(ShowComposeLevelView));
		BtnBindInfo = list2;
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
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Expected Obj, but got Unknown
		FilterComponent = new FilterEntrance<IBaseItemData>(GetItem(3), OnFilterSortRefresh);
		FilterComponent.SetActive(visibility: false);
		SortComponent = new SortEntrance<IBaseItemData>(GetItem(10), OnFilterSortRefresh);
		SortComponent.SetSortToggleState(isAscending: true);
		ComposeItemScrollView = new LoopScrollView<ComposeMediumItemGrid, IBaseItemData>(GetLoopScrollViewComponent(2), TWeakObjectPtr<AUIBaseActor>.op_Implicit(GetLoopScrollViewComponent(2).TemplateGrid), OnGridProxyCreate);
		LguiUtil.Instance.SetLocalText(GetText(9), "ComposeLevelButtonText");
		StartLevelComponent = new StarLevelComponent((UUILayoutBase)(object)GetHorizontalLayout(11));
		CommonManager.Instance.SetCurrentSystem(ESystemType.ComposeSystem);
		ComposeController.Instance.RegisterCurrentInteractionEntity();
		WaitUiBlendInCameraSequenceFinished = new CustomPromise();
		ComposeModel.Instance.CurrentInteractCreatureDataLongId = InteractionModel.Instance.InteractCreatureDataLongId;
		EventSystem.Instance.Add(EEventName.OnExecuteUiCameraSequenceEvent, (Delegate)new Action<string>(OnExecuteUiCameraSequenceEvent));
		if (!InteractionModel.Instance.CurrentInteractEntityId.HasValue)
		{
			Log.Instance.Info((ELogModule)176, (ELogAuthor)65, "[LevelEventOpenSystem] 打开合成界面时找不到交互对象，直接关闭界面", default(ReadOnlySpan<(string, object)>));
			CloseMe();
		}
	}

	protected override void OnBeforeShow()
	{
		ShowComposeMainView();
		ChildPopView?.PopItem.SetMaskResponsibleState(state: false);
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

	protected override void OnBeforeDestroy()
	{
		EventSystem.Instance.Remove(EEventName.OnExecuteUiCameraSequenceEvent, (Delegate)new Action<string>(OnExecuteUiCameraSequenceEvent));
		MainTypeHorizontal.ClearChildren();
		ComposeItemScrollView.ClearGridProxies();
		StartLevelComponent.Clear();
		ComposeModel instance = ComposeModel.Instance;
		NewFlagModel.Instance.SaveNewFlagConfig(ELocalStoragePlayerKey.ComposeLevelKey);
		ComposeController.Instance.PlayLeaveCompositeAudio();
		ComposeController.Instance.ClearCurrentInteractionEntityDisplay();
		instance.ClearComposeRoleItemDataList();
		instance.CurrentComposeRoleId = 0;
		instance.CurrentComposeListType = EComposeListType.ReagentProduction;
		RedDotController.Instance.UnBindRedDot(ERedDotName.ComposeReagentProduction);
		WaitUiBlendInCameraSequenceFinished = null;
	}

	private void RefreshPopItemVisible()
	{
		CommonPopViewBase popItem = ChildPopView.PopItem;
		if (popItem != null && !IsEnterSequenceCompleted)
		{
			bool flag = !UiCameraModel.Instance.IsPlayingBlendInSequence();
			if (popItem.GetActive() != flag)
			{
				popItem.SetActive(flag);
			}
		}
	}

	private void CheckShowTab()
	{
		ComposeModel.Instance.CurrentComposeViewType = EComposeViewType.ComposeMainType;
		List<MainTypeItem> layoutItemList = MainTypeHorizontal.GetLayoutItemList();
		bool flag = false;
		EComposeListType currentComposeListType = ComposeModel.Instance.CurrentComposeListType;
		for (int i = 0; i < layoutItemList.Count; i++)
		{
			MainTypeItem mainTypeItem = layoutItemList[i];
			EComposeListType mainType = mainTypeItem.GetMainType();
			if (GetItemListByType(currentComposeListType).Count > 0 || i == layoutItemList.Count - 1)
			{
				mainTypeItem.SetUiActive(visibility: true);
				if (currentComposeListType == mainType && !flag)
				{
					MainTypeHorizontal.SelectGridProxy(mainTypeItem.GridIndex);
					flag = true;
				}
			}
			else
			{
				mainTypeItem.SetUiActive(visibility: false);
			}
		}
	}

	private void ShowComposeMainView()
	{
		CheckShowTab();
		KeepSelectOnSort = true;
		SortComponent.SetResultDataDirty();
		SortComponent.UpdateData(EFilterSortGroupId.ReagentList, GetItemList());
		int uniqueIdByGroupId = SortComponent.GetUniqueIdByGroupId(EFilterSortGroupId.ReagentList);
		FilterComponent.SetSortUniqueId(uniqueIdByGroupId);
		FilterComponent.SetActive(visibility: true);
		FilterComponent.UpdateData(EFilterSortGroupId.ReagentList, GetItemList());
		int uniqueIdByGroupId2 = FilterComponent.GetUniqueIdByGroupId(EFilterSortGroupId.ReagentList);
		SortComponent.SetFilterUniqueId(uniqueIdByGroupId2);
		KeepSelectOnSort = false;
		SwitchComposeLevelShow();
		OnShowRedDot();
		SwitchMainTitleByListType();
		int value = CommonManager.Instance.GetComposeMaxLevel().Value;
		int value2 = CommonManager.Instance.GetCurrentRewardLevel().Value;
		StartLevelComponent.ShowLevel(value2, value);
		RefreshLimitTime();
	}

	protected override void OnAddEventListener()
	{
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Expected Obj, but got Unknown
		EventSystem.Instance.Add(EEventName.GetComposeData, (Action)ShowComposeMainView);
		EventSystem.Instance.Add(EEventName.OpenHelpRole, (Delegate)new Action<int>(ShowComposeRoleView));
		EventSystem.Instance.Add(EEventName.ComposeSuccess, (Action)OnCookResponse);
		EventSystem.Instance.Add(EEventName.ComposeFail, (Action)OnCookResponse);
		EventSystem.Instance.Add(EEventName.OnBeginPlayCompositeWorkingDisplay, (Action)OnBeginPlayCompositeWorkingDisplay);
		EventSystem.Instance.Add<EUiViewName, int>(EEventName.CloseView, OnCloseView);
		RefreshTimer = TimerSystem.Instance.Forever((TTimerAction)OnSecondTimerRefresh, 1000f, 1f, (Stat)null, (string)null, true);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.GetComposeData, (Action)ShowComposeMainView);
		EventSystem.Instance.Remove(EEventName.ComposeSuccess, (Action)OnCookResponse);
		EventSystem.Instance.Remove(EEventName.ComposeFail, (Action)OnCookResponse);
		EventSystem.Instance.Remove(EEventName.OpenHelpRole, (Delegate)new Action<int>(ShowComposeRoleView));
		EventSystem.Instance.Remove(EEventName.OnBeginPlayCompositeWorkingDisplay, (Action)OnBeginPlayCompositeWorkingDisplay);
		EventSystem.Instance.Remove(EEventName.CloseView, (Delegate)new Action<EUiViewName, int>(OnCloseView));
		if (RefreshTimer != null && TimerSystem.Instance.Has(RefreshTimer))
		{
			TimerSystem.Instance.Remove(RefreshTimer);
			RefreshTimer = null;
		}
	}

	private void OnSecondTimerRefresh(float delta)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		RefreshLimitTime();
		ComposeDetailsInfoView.OnSecondTimerRefresh();
		if (CheckIsLimitCountRefresh())
		{
			UniTaskExtensions.Forget(Temp());
		}
		else if (CheckHasItemTimeOut())
		{
			UniTaskExtensions.Forget(Temp2());
		}
		[AsyncStateMachine(typeof(_003C_003COnSecondTimerRefresh_003Eg__Temp_007C31_0_003Ed))]
		UniTask Temp()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003COnSecondTimerRefresh_003Eg__Temp_007C31_0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = this;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003COnSecondTimerRefresh_003Eg__Temp_007C31_0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}
		[AsyncStateMachine(typeof(_003C_003COnSecondTimerRefresh_003Eg__Temp_007C31_1_003Ed))]
		UniTask Temp2()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003COnSecondTimerRefresh_003Eg__Temp_007C31_1_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = this;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003COnSecondTimerRefresh_003Eg__Temp_007C31_1_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}
	}

	private void RefreshLimitTime()
	{
		string refreshLimitTime = ComposeModel.Instance.GetRefreshLimitTime();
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
		return ComposeModel.Instance.GetRefreshLimitTimeValue() <= 0.0;
	}

	private bool CheckHasItemTimeOut()
	{
		List<IBaseItemData> itemList = GetItemList();
		if (itemList == null)
		{
			return false;
		}
		foreach (IBaseItemData item in itemList)
		{
			if (item.ExistEndTime > 0.0 && !TimeUtil.Instance.IsInTimeSpan(item.ExistStartTime, item.ExistEndTime))
			{
				return true;
			}
		}
		return false;
	}

	private void OnBeginPlayCompositeWorkingDisplay()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.Forget(Temp());
		EventSystem.Instance.Emit(EEventName.HangPlotViewHud, p1: true);
		[AsyncStateMachine(typeof(_003C_003COnBeginPlayCompositeWorkingDisplay_003Eg__Temp_007C35_0_003Ed))]
		UniTask Temp()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003COnBeginPlayCompositeWorkingDisplay_003Eg__Temp_007C35_0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = this;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003COnBeginPlayCompositeWorkingDisplay_003Eg__Temp_007C35_0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}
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
			ComposeController.Instance.PlayCompositeEnterDisplay(OnPlayEnterDisplayFinished);
			IsEnterSequenceCompleted = true;
		}
	}

	private void OnPlayEnterDisplayFinished()
	{
		if (UiManager.Instance.IsViewShow(EUiViewName.ComposeCarryOnView))
		{
			ComposeController.Instance.PlayCompositeLoopDisplay();
		}
	}

	private void OnCloseView(EUiViewName viewName, int viewId)
	{
		if (!(viewName != EUiViewName.CompositeRewardView))
		{
			ChildPopView?.PopItem.SetActive(visibility: true);
			ChildPopView?.PlayLevelSequenceByName("Start", blockClick: false);
			EventSystem.Instance.Emit(EEventName.HangPlotViewHud, p1: false);
			PlayFlow composeSuccessFlow = ComposeModel.Instance.ComposeSuccessFlow;
			ComposeController.Instance.PlayCompositeFlow(composeSuccessFlow);
		}
	}

	private void SetSelectedComposeItem(bool isNeedScroll = false)
	{
		int num = 0;
		switch (ComposeModel.Instance.CurrentComposeListType)
		{
		case EComposeListType.ReagentProduction:
			num = SelectedReagentProductionIndex;
			ComposeDetailsInfoView.RefreshTips(ReagentProductionDataList[num]);
			break;
		case EComposeListType.Structure:
			num = SelectedStructureIndex;
			ComposeDetailsInfoView.RefreshTips(StructureDataList[num]);
			break;
		case EComposeListType.Purification:
			num = SelectedPurificationIndex;
			ComposeDetailsInfoView.RefreshTips(PurificationDataList[num]);
			break;
		}
		ComposeItemScrollView.DeselectCurrentGridProxy();
		if (isNeedScroll)
		{
			ComposeItemScrollView.ScrollToGridIndex(num);
		}
		ComposeItemScrollView.SelectGridProxy(num);
	}

	private ComposeMediumItemGrid OnGridProxyCreate()
	{
		ComposeMediumItemGrid composeMediumItemGrid = new ComposeMediumItemGrid();
		composeMediumItemGrid.BindOnExtendToggleStateChanged(OnComposeItemClick);
		return composeMediumItemGrid;
	}

	private void OnComposeItemClick(MediumItemGridExtendCallback callbackParameter)
	{
		IBaseItemData baseItemData = callbackParameter.Data as IBaseItemData;
		int gridIndex = 0;
		ComposeItemScrollView.DeselectCurrentGridProxy();
		switch (baseItemData.MainType)
		{
		case EComposeListType.ReagentProduction:
		{
			IReagentProductionData item3 = baseItemData as IReagentProductionData;
			SelectedReagentProductionIndex = ReagentProductionDataList.IndexOf(item3);
			gridIndex = SelectedReagentProductionIndex;
			break;
		}
		case EComposeListType.Structure:
		{
			IStructureData item2 = baseItemData as IStructureData;
			SelectedStructureIndex = StructureDataList.IndexOf(item2);
			gridIndex = SelectedStructureIndex;
			break;
		}
		case EComposeListType.Purification:
		{
			IPurificationData item = baseItemData as IPurificationData;
			SelectedPurificationIndex = PurificationDataList.IndexOf(item);
			gridIndex = SelectedPurificationIndex;
			break;
		}
		}
		if (ComposeItemScrollView.IsGridDisplaying(gridIndex))
		{
			if (baseItemData.IsNew)
			{
				NewFlagModel.Instance.RemoveNewFlag(ELocalStoragePlayerKey.ComposeLevelKey, baseItemData.ConfigId);
				baseItemData.IsNew = false;
			}
			ComposeItemScrollView.SelectGridProxy(gridIndex);
			ComposeItemScrollView.RefreshGridProxy(gridIndex);
			ComposeDetailsInfoView.RefreshTips(baseItemData);
		}
	}

	private MainTypeItem InitMainTypeItem()
	{
		MainTypeItem mainTypeItem = new MainTypeItem();
		mainTypeItem.SetMainTypeCallback(OnSwitchCallback);
		return mainTypeItem;
	}

	private void OnSwitchCallback(int mainType)
	{
		if (ComposeModel.Instance.CurrentComposeListType != (EComposeListType)mainType)
		{
			switch (mainType)
			{
			case 1:
				ComposeModel.Instance.CurrentComposeListType = EComposeListType.ReagentProduction;
				EventSystem.Instance.Emit(EEventName.SwitchComposeType);
				SwitchComposeLevelShow();
				SwitchComposeItemScroll();
				SwitchMainTitleByListType();
				break;
			case 2:
				ComposeModel.Instance.CurrentComposeListType = EComposeListType.Structure;
				EventSystem.Instance.Emit(EEventName.SwitchComposeType);
				SwitchComposeLevelShow();
				SwitchComposeItemScroll();
				SwitchMainTitleByListType();
				break;
			case 3:
				ComposeModel.Instance.CurrentComposeListType = EComposeListType.Purification;
				EventSystem.Instance.Emit(EEventName.SwitchComposeType);
				SwitchComposeLevelShow();
				SwitchComposeItemScroll();
				SwitchMainTitleByListType();
				break;
			}
		}
	}

	private void SwitchComposeLevelShow()
	{
		AActor owner = ((UActorComponent)GetButton(5)).GetOwner();
		((AUIBaseActor)((owner is AUIBaseActor) ? owner : null)).GetUIItem().SetUIActive(ComposeModel.Instance.CurrentComposeListType == EComposeListType.ReagentProduction);
		SetComposeLevelSprite();
	}

	private void SetComposeLevelSprite()
	{
		if (ComposeModel.Instance.CurrentComposeListType == EComposeListType.ReagentProduction)
		{
			string resourcePath = UiResourceConfig.Instance.GetResourcePath("SP_ReagentProductionLevel");
			SetSpriteByPath(resourcePath, GetSprite(6), setSize: false);
		}
	}

	private void SwitchComposeItemScroll()
	{
		switch (ComposeModel.Instance.CurrentComposeListType)
		{
		case EComposeListType.ReagentProduction:
		{
			FilterComponent.UpdateData(EFilterSortGroupId.ReagentList, GetItemList());
			int uniqueIdByGroupId3 = FilterComponent.GetUniqueIdByGroupId(EFilterSortGroupId.ReagentList);
			SortComponent.SetFilterUniqueId(uniqueIdByGroupId3);
			SortComponent.SetResultDataDirty();
			SortComponent.UpdateData(EFilterSortGroupId.ReagentList, GetItemList());
			int uniqueIdByGroupId4 = SortComponent.GetUniqueIdByGroupId(EFilterSortGroupId.ReagentList);
			FilterComponent.SetSortUniqueId(uniqueIdByGroupId4);
			break;
		}
		case EComposeListType.Structure:
		{
			FilterComponent.UpdateData(EFilterSortGroupId.StructureList, GetItemList());
			int uniqueIdByGroupId = FilterComponent.GetUniqueIdByGroupId(EFilterSortGroupId.StructureList);
			SortComponent.SetFilterUniqueId(uniqueIdByGroupId);
			SortComponent.SetResultDataDirty();
			SortComponent.UpdateData(EFilterSortGroupId.StructureList, GetItemList());
			int uniqueIdByGroupId2 = SortComponent.GetUniqueIdByGroupId(EFilterSortGroupId.StructureList);
			FilterComponent.SetSortUniqueId(uniqueIdByGroupId2);
			break;
		}
		case EComposeListType.Purification:
			SortComponent.SetResultDataDirty();
			SortComponent.UpdateData(EFilterSortGroupId.PurificationList, GetItemList());
			break;
		}
	}

	private List<IBaseItemData>? GetItemListByType(EComposeListType type)
	{
		List<IBaseItemData> list = null;
		return type switch
		{
			EComposeListType.ReagentProduction => ComposeModel.Instance.GetReagentProductionDataList()?.ConvertAll((Converter<IReagentProductionData, IBaseItemData>)((IReagentProductionData v) => v)), 
			EComposeListType.Structure => ComposeModel.Instance.GetStructureDataList()?.ConvertAll((Converter<IStructureData, IBaseItemData>)((IStructureData v) => v)), 
			EComposeListType.Purification => ComposeModel.Instance.GetPurificationDataList()?.ConvertAll((Converter<IPurificationData, IBaseItemData>)((IPurificationData v) => v)), 
			_ => null, 
		};
	}

	private List<IBaseItemData>? GetItemList()
	{
		return GetItemListByType(ComposeModel.Instance.CurrentComposeListType);
	}

	private void OnFilterSortRefresh(List<IBaseItemData> list, bool arg1, EFilterSortType arg2)
	{
		List<IBaseItemData> list2 = list.ConvertAll((IBaseItemData v) => v).FindAll((IBaseItemData value) => value.ExistStartTime <= 0.0 || TimeUtil.Instance.IsInTimeSpan(value.ExistStartTime, value.ExistEndTime));
		switch (ComposeModel.Instance.CurrentComposeListType)
		{
		case EComposeListType.ReagentProduction:
			SelectedReagentProductionIndex = (KeepSelectOnSort ? SelectedReagentProductionIndex : 0);
			ReagentProductionDataList = list2.ConvertAll((IBaseItemData v) => v as IReagentProductionData);
			break;
		case EComposeListType.Structure:
			SelectedStructureIndex = (KeepSelectOnSort ? SelectedStructureIndex : 0);
			StructureDataList = list2.ConvertAll((IBaseItemData v) => v as IStructureData);
			break;
		case EComposeListType.Purification:
			SelectedPurificationIndex = (KeepSelectOnSort ? SelectedPurificationIndex : 0);
			PurificationDataList = list2.ConvertAll((IBaseItemData v) => v as IPurificationData);
			break;
		}
		ComposeItemScrollView.DeselectCurrentGridProxy();
		RefreshItemScrollView();
		if (list2.Count == 0)
		{
			GetItem(8).SetUIActive(true);
			ComposeDetailsInfoView.SetActive(visibility: false);
		}
		else
		{
			GetItem(8).SetUIActive(false);
			ComposeDetailsInfoView.SetActive(visibility: true);
			SetSelectedComposeItem(!KeepSelectOnSort);
		}
	}

	private void OnCookResponse()
	{
		KeepSelectOnSort = true;
		SwitchComposeItemScroll();
		KeepSelectOnSort = false;
	}

	private void RefreshItemScrollView()
	{
		switch (ComposeModel.Instance.CurrentComposeListType)
		{
		case EComposeListType.ReagentProduction:
			ComposeItemScrollView.RefreshByData(ReagentProductionDataList.ConvertAll((Converter<IReagentProductionData, IBaseItemData>)((IReagentProductionData v) => v)));
			break;
		case EComposeListType.Structure:
			ComposeItemScrollView.RefreshByData(StructureDataList.ConvertAll((Converter<IStructureData, IBaseItemData>)((IStructureData v) => v)));
			break;
		case EComposeListType.Purification:
			ComposeItemScrollView.RefreshByData(PurificationDataList.ConvertAll((Converter<IPurificationData, IBaseItemData>)((IPurificationData v) => v)));
			break;
		}
	}

	private void OnShowRedDot()
	{
		RedDotController.Instance.BindRedDot(ERedDotName.ComposeReagentProduction, GetItem(7));
	}

	private void ShowComposeLevelView()
	{
		ComposeModel.Instance.CurrentComposeViewType = EComposeViewType.ComposeLevelType;
		UiManager.Instance.OpenView(EUiViewName.ComposeLevelView);
	}

	private void ShowComposeRoleView(int id)
	{
		ComposeModel.Instance.CurrentComposeViewType = EComposeViewType.ComposeRoleType;
		UiManager.Instance.OpenView(EUiViewName.ManufactureHelpRoleView, id);
	}

	private void SwitchMainTitleByListType()
	{
		ChildPopView?.PopItem.SetTitleVisible(bVisible: true);
		switch (ComposeModel.Instance.CurrentComposeListType)
		{
		case EComposeListType.ReagentProduction:
			ChildPopView?.PopItem.SetTitleText(TextConfig.Instance.GetTextContentIdById("ReagentProduction") ?? "");
			break;
		case EComposeListType.Structure:
			ChildPopView?.PopItem.SetTitleText(TextConfig.Instance.GetTextContentIdById("Structure") ?? "");
			break;
		case EComposeListType.Purification:
			ChildPopView?.PopItem.SetTitleText(TextConfig.Instance.GetTextContentIdById("Purification") ?? "");
			break;
		}
	}

	public override UUIItem[]? GetGuideUiItemAndUiItemForShowEx(string[] configParams)
	{
		LoopScrollView<ComposeMediumItemGrid, IBaseItemData>? composeItemScrollView = ComposeItemScrollView;
		if (composeItemScrollView == null || !composeItemScrollView.DataInited)
		{
			return null;
		}
		int displayIndex = int.Parse(configParams[0]);
		UUIItem gridByDisplayIndex = ComposeItemScrollView.GetGridByDisplayIndex(displayIndex);
		if (gridByDisplayIndex != null)
		{
			return new UUIItem[2] { gridByDisplayIndex, gridByDisplayIndex };
		}
		Log.Instance.Error((ELogModule)50, (ELogAuthor)54, "合成界面聚焦引导的额外参数配置错误", new ReadOnlySpan<(string, object)>(("configParams", (object)configParams)));
		return null;
	}
}
