using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using CSharpScript.Game.Module.Common.NumberSelect;
using CSharpScript.Game.Module.FilterSort.Sort.SortEntrance;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.Item;
using CSharpScript.Game.Module.Manufacture.Common;
using CSharpScript.Game.Module.Manufacture.Common.Item;
using CSharpScript.Game.Module.Manufacture.Compose.QuicklyPopup;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Manufacture.Compose.View;

public class ComposeCarryOnView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	public class EComponentDefine
	{
		public const int CaptionItem = 0;

		public const int LeftMultiTemplateScrollView = 1;

		public const int LeftScrollItem = 2;

		public const int SortItem = 3;

		public const int ComposeLevelBtn = 4;

		public const int DragRootItem = 5;

		public const int DragItemNameText = 6;

		public const int DragComponent = 7;

		public const int DragItem = 8;

		public const int ItemDesRootItem = 9;

		public const int ItemDesQualitySprint = 10;

		public const int ItemDesTexture = 11;

		public const int ItemDesNumText = 12;

		public const int ItemDesNameText = 13;

		public const int ItemDesSubTitleText = 14;

		public const int ItemDesMainText = 15;

		public const int BottomLockItem = 16;

		public const int BottomScrollView = 17;

		public const int BottomScrollItem = 18;

		public const int BottomAddItem = 19;

		public const int BottomDesText = 20;

		public const int BottomLeftText = 21;

		public const int BottomMidText = 22;

		public const int BottomTimeText = 23;

		public const int ConfirmBtn = 24;

		public const int LockItem = 25;

		public const int LeftPopItem = 26;

		public const int LeftPopItemCloseBtn = 27;

		public const int LeftPopItemScrollView = 28;

		public const int LeftPopItemScrollItem = 29;

		public const int MakeCountText = 30;

		public const int CostTxt = 31;

		public const int CostIconTexture = 32;

		public const int FilterItem = 33;

		public const int RedDotItem = 34;

		public const int ComposeLevelSprite = 35;

		public const int StarLayout = 36;

		public const int BottomTextRootItem = 37;

		public const int TxtActivate = 38;

		public const int DragLeftItem = 39;

		public const int DragRightItem = 40;

		public const int DragContentItem = 41;

		public const int SprCheck = 42;

		public const int TxtTips = 43;

		public const int PnlTitle = 44;

		public const int TxtTitle = 45;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003C_003COnClickConfirmBtn_003Eg__SendExchangeAsync_007C111_0_003Ed : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ComposeCarryOnView _003C_003E4__this;

		public int itemNum;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ComposeCarryOnView composeCarryOnView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = ComposeController.Instance.SendExchangeRequest(composeCarryOnView.ItemData.ConfigId, composeCarryOnView.CurrentSelectExchangeMaterialItem, composeCarryOnView.Count * itemNum);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003COnClickConfirmBtn_003Eg__SendExchangeAsync_007C111_0_003Ed>(ref val2, ref this);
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
				composeCarryOnView.IsRefreshByClick = false;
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
	private struct _003C_003COnClickConfirmBtn_003Eg__SendManufactureAsync_007C111_1_003Ed : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ComposeCarryOnView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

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
			ComposeCarryOnView composeCarryOnView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = ComposeController.Instance.SendManufacture(composeCarryOnView.ItemData.ConfigId, composeCarryOnView.Count);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003COnClickConfirmBtn_003Eg__SendManufactureAsync_007C111_1_003Ed>(ref val2, ref this);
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
				composeCarryOnView.IsRefreshByClick = false;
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
	private struct _003C_003COnSecondTimerRefresh_003Eg__Temp_007C100_0_003Ed : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ComposeCarryOnView _003C_003E4__this;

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
			ComposeCarryOnView composeCarryOnView = _003C_003E4__this;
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
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003COnSecondTimerRefresh_003Eg__Temp_007C100_0_003Ed>(ref val2, ref this);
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
				composeCarryOnView.OnCookResponse();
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
	private struct _003C_003COnSecondTimerRefresh_003Eg__Temp_007C100_1_003Ed : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ComposeCarryOnView _003C_003E4__this;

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
			ComposeCarryOnView composeCarryOnView = _003C_003E4__this;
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
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003COnSecondTimerRefresh_003Eg__Temp_007C100_1_003Ed>(ref val2, ref this);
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
				composeCarryOnView.SwitchComposeItemScroll();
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
	private sealed class _003C_003Ec__DisplayClass66_0
	{
		public ComposeCarryOnView _003C_003E4__this;

		public Action callback;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__41 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ComposeCarryOnView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private Awaiter<UCurveFloat> _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0170: Unknown result type (might be due to invalid IL or missing references)
			//IL_0175: Unknown result type (might be due to invalid IL or missing references)
			//IL_017d: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_03e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_03ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_03f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_0132: Unknown result type (might be due to invalid IL or missing references)
			//IL_0137: Unknown result type (might be due to invalid IL or missing references)
			//IL_013b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0140: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0155: Unknown result type (might be due to invalid IL or missing references)
			//IL_0157: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_03a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_03ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_03b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_03b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_03ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_03cc: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ComposeCarryOnView composeCarryOnView = _003C_003E4__this;
			try
			{
				UniTask val3;
				Awaiter val2;
				Awaiter<UCurveFloat> val;
				CommonTabComponentData<CommonTabItem> data;
				INumberSelectData data2;
				switch (num)
				{
				default:
					val3 = ComposeController.Instance.SendSynthesisInfoRequestAsync();
					val2 = val3.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__41>(ref val2, ref this);
						return;
					}
					goto IL_0083;
				case 0:
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0083;
				case 1:
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_018c;
				case 2:
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01fe;
				case 3:
					{
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_018c:
					val2.GetResult();
					val3 = composeCarryOnView.TabComponent.RefreshTabItemByLengthAsync(composeCarryOnView.TabList.Count);
					val2 = val3.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__41>(ref val2, ref this);
						return;
					}
					goto IL_01fe;
					IL_0083:
					val2.GetResult();
					composeCarryOnView.TabList = new List<EComposeListType>(5)
					{
						EComposeListType.Purification,
						EComposeListType.ReagentProduction,
						EComposeListType.Structure,
						EComposeListType.Exchange,
						EComposeListType.Collect
					};
					data = new CommonTabComponentData<CommonTabItem>(composeCarryOnView.TabItemProxyCreate, composeCarryOnView.ToggleCallBack, composeCarryOnView.GetCommonData);
					composeCarryOnView.TabComponent = new TabComponentWithCaptionItem<CommonTabItem>(composeCarryOnView.GetItem(0), data, composeCarryOnView.BackClick);
					composeCarryOnView.TabComponent.SetHelpButtonShowState(state: false);
					composeCarryOnView.TabComponent.SetCanChange(composeCarryOnView.CanToggleChange);
					val3 = composeCarryOnView.TabComponent.SetCurrencyItemList(new _003C_003Ez__ReadOnlySingleElementList<int>(2));
					val2 = val3.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__41>(ref val2, ref this);
						return;
					}
					goto IL_018c;
					IL_01fe:
					val2.GetResult();
					composeCarryOnView.NumberSelect = new NumberSelectComponent(composeCarryOnView.GetItem(19));
					data2 = new INumberSelectData
					{
						MaxNumber = 0,
						ValueChangeFunction = composeCarryOnView.SetSum
					};
					composeCarryOnView.NumberSelect.Init(data2);
					composeCarryOnView.NumberSelect.SetUiActive(visibility: true);
					composeCarryOnView.NumberSelect.SetNumberSelectTipsVisible(bVisible: false);
					composeCarryOnView.NumberSelect.SetAddReduceButtonActive(state: true);
					composeCarryOnView.MaterialScrollView = new GenericScrollViewNew<ManufactureMaterialItem, ISingleItemInfo>(composeCarryOnView.GetScrollViewWithScrollbar(17), composeCarryOnView.OnMaterialItemCreate);
					composeCarryOnView.ComposeScrollPanel = new ComposeCarryOnMultiTemplatePanel(composeCarryOnView.GetMultiTemplateScrollViewComponent(1));
					composeCarryOnView.ComposeScrollPanel.OnItemClick = composeCarryOnView.OnComposeItemClick;
					composeCarryOnView.FilterComponent = new FilterEntrance<IBaseItemData>(composeCarryOnView.GetItem(33), composeCarryOnView.OnFilterSortRefresh);
					composeCarryOnView.FilterComponent.SetActive(visibility: false);
					composeCarryOnView.SortComponent = new SortEntrance<IBaseItemData>(composeCarryOnView.GetItem(3), composeCarryOnView.OnFilterSortRefresh);
					composeCarryOnView.SortComponent.SetSortToggleState(isAscending: true);
					composeCarryOnView.StartLevelComponent = new StarLevelComponent((UUILayoutBase)(object)composeCarryOnView.GetHorizontalLayout(36));
					composeCarryOnView.UnlockMaterialComponent = new MediumItemGrid();
					composeCarryOnView.UnlockMaterialComponent.Initialize(((UActorComponent)composeCarryOnView.GetItem(16)).GetOwner());
					composeCarryOnView.UnlockMaterialComponent.BindOnCanExecuteChange((object? _, bool _, EToggleState _) => false);
					composeCarryOnView.UnlockMaterialComponent.BindOnExtendToggleClicked((MediumItemGridExtendCallback callbackParameter) =>
					{
						int itemId = (int)callbackParameter.Data;
						ItemController.Instance.OpenItemTipsByItemId(itemId);
					});
					val = new LoadAsyncPromise<UCurveFloat>(UiResourceConfig.Instance.GetResourcePath("ComposeCurve"), (EResourceLoadPriority)100).Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 3);
						_003C_003Eu__2 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<UCurveFloat>, _003COnBeforeStartAsync_003Ed__41>(ref val, ref this);
						return;
					}
					break;
				}
				UCurveFloat result = val.GetResult();
				composeCarryOnView.ItemCurve = result;
				UUIItem? item = composeCarryOnView.GetItem(7);
				AActor obj = ((item != null) ? ((UActorComponent)item).GetOwner() : null);
				composeCarryOnView.NoCircleExhibitionView = new NoCircleAttachView<IBaseItemData, ComposeCircleItem>((obj is AUIBaseActor) ? obj : null);
				UUIItem item2 = composeCarryOnView.GetItem(8);
				item2.SetUIActive(false);
				NoCircleAttachView<IBaseItemData, ComposeCircleItem>? noCircleExhibitionView = composeCarryOnView.NoCircleExhibitionView;
				AActor owner = ((UActorComponent)item2).GetOwner();
				noCircleExhibitionView.CreateItems((owner is AUIBaseActor) ? owner : null, 112f, composeCarryOnView.CreateCircleItem);
				composeCarryOnView.NoCircleExhibitionView.SetControllerItem(composeCarryOnView.GetItem(41));
				UUILoopScrollViewComponent? loopScrollViewComponent = composeCarryOnView.GetLoopScrollViewComponent(28);
				AActor owner2 = ((UActorComponent)composeCarryOnView.GetItem(29)).GetOwner();
				composeCarryOnView.ExchangeScrollView = new LoopScrollView<ComposeExchangeItem, ISingleItemInfo>(loopScrollViewComponent, (AUIBaseActor?)(object)((owner2 is AUIBaseActor) ? owner2 : null), composeCarryOnView.OnExchangeMaterialItemCreate);
				composeCarryOnView.LevelSequencePlayer = new LevelSequencePlayer(composeCarryOnView.RootItem);
				LguiUtil.Instance.SetLocalTextNew(composeCarryOnView.GetText(43), "ComposeExchangeTips");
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

	private const int GAP = 112;

	private const int TIMERGAP = 1000;

	[StaticVariableRuleIgnore]
	private static readonly Dictionary<EUiViewName, string> SkipViewPrefixMap = new Dictionary<EUiViewName, string>
	{
		{
			EUiViewName.RoleBreachView,
			"AutoSynthesis_ResonatorsAscendMaterial_Num"
		},
		{
			EUiViewName.WeaponRootView,
			"AutoSynthesis_WeaponAscendMaterial_Num"
		},
		{
			EUiViewName.RoleSkillTreeInfoView,
			"AutoSynthesis_ForteUpgradeMaterial_Num"
		}
	};

	private TabComponentWithCaptionItem<CommonTabItem>? TabComponent;

	private NumberSelectComponent? NumberSelect;

	private FilterEntrance<IBaseItemData>? FilterComponent;

	private SortEntrance<IBaseItemData>? SortComponent;

	private GenericScrollViewNew<ManufactureMaterialItem, ISingleItemInfo>? MaterialScrollView;

	private ComposeCarryOnMultiTemplatePanel? ComposeScrollPanel;

	private StarLevelComponent? StartLevelComponent;

	private MediumItemGrid? UnlockMaterialComponent;

	private NoCircleAttachView<IBaseItemData, ComposeCircleItem>? NoCircleExhibitionView;

	private LoopScrollView<ComposeExchangeItem, ISingleItemInfo>? ExchangeScrollView;

	private UUIExtendToggle? CurrentSelectExchangeScrollToggle;

	private LevelSequencePlayer? LevelSequencePlayer;

	private IBaseItemData? ItemData;

	private bool HasCoin;

	private int SingleNeedCoinCount;

	private int Count = 1;

	private int SelectedItemId;

	private List<IReagentProductionData> ReagentProductionDataList = new List<IReagentProductionData>();

	private List<IStructureData> StructureDataList = new List<IStructureData>();

	private List<IPurificationData> PurificationDataList = new List<IPurificationData>();

	private List<ICollectData> CollectDataList = new List<ICollectData>();

	private List<IExchangeData> ExchangeDataList = new List<IExchangeData>();

	private List<EComposeListType> TabList = new List<EComposeListType>();

	private bool BottomTextNeedShow;

	private UCurveFloat? ItemCurve;

	private bool IsRefreshByClick;

	private int CurrentSelectExchangeMaterialItem;

	private TimerHandle? RefreshTimer;

	private ISelectedData? TipsItemData;

	private int TargetItem;

	private double LastClickTime;

	private List<IBaseItemData> DragList = new List<IBaseItemData>();

	private EUiViewName? SkipSourceView;

	protected override void OnRegisterComponent()
	{
		int num = 46;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIMultiTemplateScrollViewComponent));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIText));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUISprite));
		num2++;
		span[num2] = (11, typeof(UUITexture));
		num2++;
		span[num2] = (12, typeof(UUIText));
		num2++;
		span[num2] = (13, typeof(UUIText));
		num2++;
		span[num2] = (14, typeof(UUIText));
		num2++;
		span[num2] = (15, typeof(UUIText));
		num2++;
		span[num2] = (16, typeof(UUIItem));
		num2++;
		span[num2] = (17, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (18, typeof(UUIItem));
		num2++;
		span[num2] = (19, typeof(UUIItem));
		num2++;
		span[num2] = (20, typeof(UUIText));
		num2++;
		span[num2] = (21, typeof(UUIText));
		num2++;
		span[num2] = (22, typeof(UUIText));
		num2++;
		span[num2] = (23, typeof(UUIText));
		num2++;
		span[num2] = (24, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (25, typeof(UUIItem));
		num2++;
		span[num2] = (26, typeof(UUIItem));
		num2++;
		span[num2] = (27, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (28, typeof(UUILoopScrollViewComponent));
		num2++;
		span[num2] = (29, typeof(UUIItem));
		num2++;
		span[num2] = (30, typeof(UUIText));
		num2++;
		span[num2] = (31, typeof(UUIText));
		num2++;
		span[num2] = (32, typeof(UUITexture));
		num2++;
		span[num2] = (33, typeof(UUIItem));
		num2++;
		span[num2] = (34, typeof(UUIItem));
		num2++;
		span[num2] = (35, typeof(UUISprite));
		num2++;
		span[num2] = (36, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (37, typeof(UUIItem));
		num2++;
		span[num2] = (38, typeof(UUIText));
		num2++;
		span[num2] = (39, typeof(UUIItem));
		num2++;
		span[num2] = (40, typeof(UUIItem));
		num2++;
		span[num2] = (41, typeof(UUIItem));
		num2++;
		span[num2] = (42, typeof(UUISprite));
		num2++;
		span[num2] = (43, typeof(UUIText));
		num2++;
		span[num2] = (44, typeof(UUIItem));
		num2++;
		span[num2] = (45, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 3;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (4, new Action(OnClickComposeLevelBtn));
		num++;
		span2[num] = (24, new Action(OnClickConfirmBtn));
		num++;
		span2[num] = (27, new Action(OnClickLeftPopItemCloseBtn));
		BtnBindInfo = list2;
	}

	protected override void OnAddEventListener()
	{
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Expected Obj, but got Unknown
		EventSystem.Instance.Add(EEventName.ComposeSuccess, (Action)OnCookResponse);
		EventSystem.Instance.Add(EEventName.ComposeFail, (Action)OnCookResponse);
		EventSystem.Instance.Add<EUiViewName, int>(EEventName.CloseView, OnCloseView);
		EventSystem.Instance.Add<EComposeListType, int>(EEventName.ComposeSwitchType, ComposeSwitchType);
		EventSystem.Instance.Add(EEventName.UpgradeComposeLevel, (Action)SwitchComposeLevelShow);
		EventSystem.Instance.Add<int, int>(EEventName.OnCommonItemCountAnyChange, OnCommonItemCountAnyChange);
		RefreshTimer = TimerSystem.Instance.Forever((TTimerAction)OnSecondTimerRefresh, 1000f, 1f, (Stat)null, (string)null, true);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.ComposeSuccess, (Action)OnCookResponse);
		EventSystem.Instance.Remove(EEventName.ComposeFail, (Action)OnCookResponse);
		EventSystem.Instance.Remove(EEventName.CloseView, (Delegate)new Action<EUiViewName, int>(OnCloseView));
		EventSystem.Instance.Remove(EEventName.ComposeSwitchType, (Delegate)new Action<EComposeListType, int>(ComposeSwitchType));
		EventSystem.Instance.Remove(EEventName.UpgradeComposeLevel, (Action)SwitchComposeLevelShow);
		EventSystem.Instance.Remove(EEventName.OnCommonItemCountAnyChange, (Delegate)new Action<int, int>(OnCommonItemCountAnyChange));
		if (RefreshTimer != null && TimerSystem.Instance.Has(RefreshTimer))
		{
			TimerSystem.Instance.Remove(RefreshTimer);
			RefreshTimer = null;
		}
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__41))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__41 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__41>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		CommonManager.Instance.SetCurrentSystem(ESystemType.ComposeSystem);
	}

	protected override void OnBeforeShow()
	{
		ComposeViewOpenData composeViewOpenData = OpenParam as ComposeViewOpenData;
		TipsItemData = composeViewOpenData?.SelectData;
		SkipSourceView = composeViewOpenData?.SkipSourceView;
		TargetItem = TipsItemData?.ItemId ?? 0;
		ShowComposeMainView((composeViewOpenData != null) ? TabList.IndexOf(composeViewOpenData.Type) : 0);
		TargetItem = 0;
	}

	protected override void OnBeforeDestroy()
	{
		ComposeModel.Instance.CurrentComposeListType = EComposeListType.Purification;
	}

	public override UUIItem[]? GetGuideUiItemAndUiItemForShowEx(string[] configParams)
	{
		if (configParams.Length < 1)
		{
			return null;
		}
		int item = int.Parse(configParams[0]);
		int num = TabList.IndexOf((EComposeListType)item);
		if (num < 0)
		{
			return null;
		}
		UUIItem val = TabComponent?.GetTabItemByIndex(num)?.GetRootItem();
		if (val == null)
		{
			return null;
		}
		return new UUIItem[2] { val, val };
	}

	private void SetSum(int sum)
	{
		Count = sum;
		RefreshMaterialNeedNum();
		bool flag = ComposeModel.Instance.CurrentComposeListType == EComposeListType.Collect;
		LguiUtil.Instance.SetLocalTextNew(GetText(30), flag ? "GatherCraft_Quantity_Text" : "Text_ItemSelectSynthesisQuantityTip_text", new _003C_003Ez__ReadOnlySingleElementList<object>(Count));
		if (ItemData != null && ItemData.MainType == EComposeListType.ReagentProduction)
		{
			int maxCreateCount = ComposeController.Instance.GetMaxCreateCount(ItemData.ConfigId, ItemData);
			NumberSelect.SetAddButtonInteractive(sum < maxCreateCount);
			NumberSelect.SetReduceButtonInteractive(sum > 1);
			RefreshProficiency(isVisible: true);
		}
	}

	private bool CanToggleChange(int arg1, bool? arg2)
	{
		if (NoCircleExhibitionView.MovingState())
		{
			return false;
		}
		if (Info.Instance.IsInGamepad())
		{
			return true;
		}
		int? intConfig = ConfigCommonParamById.GetIntConfig("panel_interval_time");
		if (LastClickTime == 0.0 || Time.Instance.Now - LastClickTime >= (double)intConfig.Value)
		{
			return true;
		}
		return false;
	}

	private void RefreshProficiency(bool isVisible)
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		if (!isVisible)
		{
			((UUIItem)GetText(14)).SetUIActive(false);
			return;
		}
		((UUIItem)GetText(14)).SetUIActive(true);
		IReagentProductionData reagentProductionData = ItemData as IReagentProductionData;
		Nullable synthesisFormulaById = ComposeConfig.Instance.GetSynthesisFormulaById(reagentProductionData.ConfigId);
		SynthesisFormula value = synthesisFormulaById.Value;
		int proficiency = value.Proficiency;
		value = synthesisFormulaById.Value;
		int maxProficiencyCount = value.MaxProficiencyCount;
		SetExpNum(reagentProductionData.ComposeCount, proficiency, maxProficiencyCount, Count);
	}

	private void RefreshMaterialNeedNum()
	{
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Expected Obj, but got Unknown
		RefreshCost(HasCoin, SingleNeedCoinCount * Count);
		if (ItemData != null && ComposeModel.Instance.IsInPurificationList())
		{
			List<IComposeItemData> list = ComposeModel.Instance.CalculateNeedComposeMaterialList(ItemData.ConfigId, Count);
			List<SingleItemInfo> list2 = new List<SingleItemInfo>(list.Count);
			foreach (IComposeItemData item in list)
			{
				list2.Add(new SingleItemInfo
				{
					ItemId = item.ItemId,
					ItemNum = item.RequiredNum
				});
			}
			ComposeModel.Instance.SetCurrentComposeMaterialList(list2);
			List<IComposeItemData> uiList = new List<IComposeItemData>(list.Count);
			for (int num = list.Count - 1; num >= 0; num--)
			{
				uiList.Add(list[num]);
			}
			List<ISingleItemInfo> list3 = new List<ISingleItemInfo>(uiList.Count);
			foreach (IComposeItemData item2 in uiList)
			{
				list3.Add(new ISingleItemInfo
				{
					Proto_ItemId = item2.ItemId,
					Proto_ItemNum = item2.RequiredNum,
					Proto_IsUnlock = true
				});
			}
			MaterialScrollView?.RefreshByData(list3, () =>
			{
				List<ManufactureMaterialItem> list5 = MaterialScrollView?.GetScrollItemList();
				if (list5 != null)
				{
					for (int i = 0; i < list5.Count; i++)
					{
						list5[i].SetNeedNum(uiList[i].RequiredNum);
					}
				}
			});
			return;
		}
		List<ManufactureMaterialItem> list4 = MaterialScrollView?.GetScrollItemList();
		if (list4 == null)
		{
			return;
		}
		foreach (ManufactureMaterialItem item3 in list4)
		{
			item3.SetUiActive(visibility: true);
			item3.SetTimes(Count);
		}
	}

	private void RefreshCost(bool hasCoin, int count)
	{
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		if (!hasCoin)
		{
			UUITexture? texture = GetTexture(32);
			if (texture != null)
			{
				((UUIItem)texture).SetUIActive(false);
			}
			((UUIItem)GetText(31)).SetUIActive(false);
			return;
		}
		UUITexture? texture2 = GetTexture(32);
		if (texture2 != null)
		{
			((UUIItem)texture2).SetUIActive(true);
		}
		((UUIItem)GetText(31)).SetUIActive(true);
		int itemCountByConfigId = InventoryModel.Instance.GetItemCountByConfigId(ComposeController.Instance.ComposeCoinId);
		Nullable config = CSharpScript.Game.Module.Item.ItemConfig.Instance.GetConfig(ComposeController.Instance.ComposeCoinId);
		if (itemCountByConfigId < count)
		{
			GetText(31).SetText(StringUtils.Format("<color=#c25757>{0}</color>", new string[1] { count.ToString() }), true);
		}
		else
		{
			GetText(31).SetText(count.ToString(), true);
		}
		ItemInfo value = config.Value;
		SetTextureByPath(value.IconSmall, GetTexture(32));
	}

	private void SetExpNum(int count, int single, int sum, int times)
	{
		int num = single * sum;
		int num2 = count * single;
		int num3 = num - num2;
		string text = StringUtils.Format(TextConfig.Instance.GetTextById("CumulativeProficiency"), new string[2]
		{
			num2.ToString(),
			num.ToString()
		});
		if (num3 > 0)
		{
			int val = Math.Min(num3, single * times);
			string text2 = StringUtils.Format(TextConfig.Instance.GetTextById("AddProficiency"), new string[1] { $"+{Math.Min(val, num3)}" });
			_003C_003Ey__InlineArray5<string> buffer = default;
			buffer[0] = text2;
			buffer[1] = " ";
			buffer[2] = "(";
			buffer[3] = text;
			buffer[4] = ")";
			string text3 = string.Concat((ReadOnlySpan<string?>)buffer);
			GetText(14).SetText(text3, true);
		}
		else
		{
			string text4 = StringUtils.Format(TextConfig.Instance.GetTextById("AddProficiency"), new string[1] { "" });
			_003C_003Ey__InlineArray5<string> buffer2 = default;
			buffer2[0] = text4;
			buffer2[1] = " ";
			buffer2[2] = "(";
			buffer2[3] = text;
			buffer2[4] = ")";
			string text5 = string.Concat((ReadOnlySpan<string?>)buffer2);
			GetText(14).SetText(text5, true);
		}
	}

	private ManufactureMaterialItem OnMaterialItemCreate()
	{
		ManufactureMaterialItem manufactureMaterialItem = new ManufactureMaterialItem();
		manufactureMaterialItem.BindOnCanExecuteChange((object? _, bool _, EToggleState _) => false);
		manufactureMaterialItem.BindOnExtendToggleClicked((MediumItemGridExtendCallback callbackParameter) =>
		{
			ISingleItemInfo singleItemInfo = callbackParameter.Data as ISingleItemInfo;
			if (ItemData.MainType == EComposeListType.Exchange)
			{
				OpenLeftPopView();
			}
			else
			{
				ItemController.Instance.OpenItemTipsByItemId(singleItemInfo.Proto_ItemId);
			}
		});
		manufactureMaterialItem.BindEmptySlotButtonCallback((MediumItemGridButtonCallback _) =>
		{
			OpenLeftPopView();
		});
		return manufactureMaterialItem;
	}

	private ComposeExchangeItem OnExchangeMaterialItemCreate()
	{
		ComposeExchangeItem composeExchangeItem = new ComposeExchangeItem();
		composeExchangeItem.BindOnExtendToggleClicked((MediumItemGridExtendCallback callbackParameter) =>
		{
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			ISingleItemInfo singleItemInfo = callbackParameter.Data as ISingleItemInfo;
			UUIExtendToggle? currentSelectExchangeScrollToggle = CurrentSelectExchangeScrollToggle;
			if (currentSelectExchangeScrollToggle != null)
			{
				currentSelectExchangeScrollToggle.SetToggleState((EToggleState)0, false, false, false);
			}
			CurrentSelectExchangeScrollToggle = callbackParameter.MediumItemGrid.GetItemGridExtendToggle();
			int exchangeCountByTargetId = ComposeModel.Instance.GetExchangeCountByTargetId(ItemData.ConfigId);
			if (singleItemInfo.Proto_ItemNum < exchangeCountByTargetId)
			{
				ItemController.Instance.OpenItemTipsByItemId(singleItemInfo.Proto_ItemId);
			}
			else
			{
				CurrentSelectExchangeMaterialItem = singleItemInfo.Proto_ItemId;
				RefreshExchangeMaterialBySelect();
			}
		});
		return composeExchangeItem;
	}

	private void OnFilterSortRefresh(List<IBaseItemData> list, bool arg1, EFilterSortType arg2)
	{
		List<IBaseItemData> list2 = new List<IBaseItemData>(list.Count);
		foreach (IBaseItemData item in list)
		{
			if (item.ExistStartTime <= 0.0 || TimeUtil.Instance.IsInTimeSpan(item.ExistStartTime, item.ExistEndTime))
			{
				list2.Add(item);
			}
		}
		SelectedItemId = 0;
		switch (ComposeModel.Instance.CurrentComposeListType)
		{
		case EComposeListType.ReagentProduction:
			ReagentProductionDataList = list2.ConvertAll((IBaseItemData data) => (IReagentProductionData)data);
			break;
		case EComposeListType.Structure:
			StructureDataList = list2.ConvertAll((IBaseItemData data) => (IStructureData)data);
			break;
		case EComposeListType.Purification:
			PurificationDataList = list2.ConvertAll((IBaseItemData data) => (IPurificationData)data);
			break;
		case EComposeListType.Collect:
			CollectDataList = list2.ConvertAll((IBaseItemData data) => (ICollectData)data);
			break;
		case EComposeListType.Exchange:
			ExchangeDataList = list2.ConvertAll((IBaseItemData data) => (IExchangeData)data);
			break;
		}
		ComposeScrollPanel.DeselectCurrentGridProxy();
		RefreshItemScrollView();
		if (list2.Count != 0)
		{
			SetSelectedComposeItem(isNeedScroll: true);
		}
	}

	private void RefreshItemScrollView()
	{
		switch (ComposeModel.Instance.CurrentComposeListType)
		{
		case EComposeListType.ReagentProduction:
			ComposeScrollPanel.RefreshByData(ReagentProductionDataList.ConvertAll((Converter<IReagentProductionData, IBaseItemData>)((IReagentProductionData v) => v)));
			break;
		case EComposeListType.Structure:
			ComposeScrollPanel.RefreshByData(StructureDataList.ConvertAll((Converter<IStructureData, IBaseItemData>)((IStructureData v) => v)));
			break;
		case EComposeListType.Purification:
			ComposeScrollPanel.RefreshByData(PurificationDataList.ConvertAll((Converter<IPurificationData, IBaseItemData>)((IPurificationData v) => v)));
			break;
		case EComposeListType.Collect:
			ComposeScrollPanel.RefreshByData(CollectDataList.ConvertAll((Converter<ICollectData, IBaseItemData>)((ICollectData v) => v)));
			break;
		case EComposeListType.Exchange:
			ComposeScrollPanel.RefreshByExchangeData(ExchangeDataList, scrollToTop: true, useExternalSort: true);
			break;
		}
	}

	private void ShowComposeMainView(int selectNumber = 0)
	{
		if (selectNumber == 0)
		{
			EFilterSortGroupId groupId = EFilterSortGroupId.PurificationList;
			SortComponent.SetResultDataDirty();
			SortComponent.UpdateData(groupId, GetItemList());
			int uniqueIdByGroupId = SortComponent.GetUniqueIdByGroupId(groupId);
			FilterComponent.SetSortUniqueId(uniqueIdByGroupId);
			FilterComponent.SetActive(visibility: true);
			FilterComponent.UpdateData(groupId, GetItemList());
			int uniqueIdByGroupId2 = FilterComponent.GetUniqueIdByGroupId(groupId);
			SortComponent.SetFilterUniqueId(uniqueIdByGroupId2);
		}
		TabComponent?.SelectToggleByIndex(selectNumber, bIgnored: true);
		OnShowRedDot();
		SwitchComposeLevelShow();
	}

	private List<IBaseItemData>? GetItemList()
	{
		return GetItemListByType(ComposeModel.Instance.CurrentComposeListType);
	}

	private List<IBaseItemData>? GetItemListByType(EComposeListType type)
	{
		List<IBaseItemData> list = null;
		return type switch
		{
			EComposeListType.ReagentProduction => ComposeModel.Instance.GetReagentProductionDataList()?.ConvertAll((Converter<IReagentProductionData, IBaseItemData>)((IReagentProductionData v) => v)), 
			EComposeListType.Structure => ComposeModel.Instance.GetStructureDataList()?.ConvertAll((Converter<IStructureData, IBaseItemData>)((IStructureData v) => v)), 
			EComposeListType.Purification => ComposeModel.Instance.GetPurificationDataList()?.ConvertAll((Converter<IPurificationData, IBaseItemData>)((IPurificationData v) => v)), 
			EComposeListType.Collect => ComposeModel.Instance.GetCollectDataList()?.ConvertAll((Converter<ICollectData, IBaseItemData>)((ICollectData v) => v)), 
			EComposeListType.Exchange => ComposeModel.Instance.GetExchangeDataList()?.ConvertAll((Converter<IExchangeData, IBaseItemData>)((IExchangeData v) => v)), 
			_ => null, 
		};
	}

	private void SwitchComposeLevelShow()
	{
		AActor owner = ((UActorComponent)GetButton(4)).GetOwner();
		((AUIBaseActor)((owner is AUIBaseActor) ? owner : null)).GetUIItem().SetUIActive(ComposeModel.Instance.CurrentComposeListType == EComposeListType.ReagentProduction);
		int? composeMaxLevel = CommonManager.Instance.GetComposeMaxLevel();
		int? currentRewardLevel = CommonManager.Instance.GetCurrentRewardLevel();
		StartLevelComponent.ShowLevel(currentRewardLevel.Value, composeMaxLevel.Value);
		SetComposeLevelSprite();
	}

	private void OnCommonItemCountAnyChange(int i, int i1)
	{
		if (ComposeModel.Instance.CurrentComposeListType != EComposeListType.Exchange)
		{
			TargetItem = SelectedItemId;
			SwitchComposeLevelShow();
			SwitchComposeItemScroll();
			TargetItem = 0;
		}
	}

	private void SetComposeLevelSprite()
	{
		if (ComposeModel.Instance.CurrentComposeListType == EComposeListType.ReagentProduction)
		{
			string resourcePath = UiResourceConfig.Instance.GetResourcePath("SP_ReagentProductionLevel");
			SetSpriteByPath(resourcePath, GetSprite(35), setSize: false);
		}
	}

	private void OnShowRedDot()
	{
		RedDotController.Instance.BindRedDot(ERedDotName.ComposeReagentProduction, GetItem(34));
	}

	private void RefreshLimitTime()
	{
		if (ItemData.ExistEndTime <= 0.0 && ItemData.TotalMakeCountInLimitTime <= 0)
		{
			UUIText? text = GetText(23);
			if (text != null)
			{
				((UUIItem)text).SetUIActive(false);
			}
			return;
		}
		BottomTextNeedShow = true;
		UUIText? text2 = GetText(23);
		if (text2 != null)
		{
			((UUIItem)text2).SetUIActive(true);
		}
		if (ItemData.IsLimitForever)
		{
			ICountDown remainTimeDataFormat = TimeUtil.Instance.GetRemainTimeDataFormat(ItemData.ExistEndTime - TimeUtil.Instance.GetServerTime());
			LguiUtil.Instance.SetLocalTextNew(GetText(23), "RemainingTime", new _003C_003Ez__ReadOnlySingleElementList<object>(remainTimeDataFormat));
		}
		else
		{
			string refreshLimitTime = ComposeModel.Instance.GetRefreshLimitTime();
			LguiUtil.Instance.SetLocalTextNew(GetText(23), "RefreshTime", new _003C_003Ez__ReadOnlySingleElementList<object>(refreshLimitTime));
		}
	}

	private void RefreshMaterial()
	{
		//IL_028a: Unknown result type (might be due to invalid IL or missing references)
		//IL_028f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0201: Unknown result type (might be due to invalid IL or missing references)
		//IL_020e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0220: Expected Obj, but got Unknown
		Count = 1;
		int maxCreateCount = ComposeController.Instance.GetMaxCreateCount(ItemData.ConfigId, ItemData);
		NumberSelect.ResetLimitMaxValue();
		NumberSelect.Refresh(maxCreateCount);
		NumberSelect.SetMaxBtnShowState(maxCreateCount > 1);
		SynthesisFormula val;
		if (TipsItemData != null)
		{
			Nullable synthesisFormulaById = ComposeConfig.Instance.GetSynthesisFormulaById(ItemData.ConfigId);
			int? num;
			if (!synthesisFormulaById.HasValue)
			{
				num = null;
			}
			else
			{
				val = synthesisFormulaById.GetValueOrDefault();
				num = val.ItemId;
			}
			if (num == TipsItemData.ItemId)
			{
				int num2 = TipsItemData.Count - TipsItemData.SelectedCount;
				if (num2 > 0)
				{
					if (num2 <= maxCreateCount)
					{
						NumberSelect.ChangeValue(num2);
					}
					else if (maxCreateCount >= 1)
					{
						NumberSelect.ChangeValue(maxCreateCount);
					}
				}
			}
		}
		NumberSelect.SetAddReduceButtonActive(state: true);
		NumberSelect.SetReduceButtonInteractive(Count > 1);
		NumberSelect.SetUiActive(ItemData.IsUnlock > 0);
		((UUIItem)GetText(30)).SetUIActive(ItemData.IsUnlock > 0);
		if (ItemData.IsUnlock > 0)
		{
			UnlockMaterialComponent.SetUiActive(visibility: false);
			MaterialScrollView.SetActive(bActive: true);
			List<ISingleItemInfo> composeMaterialList = ComposeModel.Instance.GetComposeMaterialList(ItemData.ConfigId);
			(bool hasCoin, int coinCount, List<ISingleItemInfo> list) tuple = FilterMaterialList(composeMaterialList);
			bool item = tuple.hasCoin;
			int item2 = tuple.coinCount;
			List<ISingleItemInfo> item3 = tuple.list;
			HasCoin = item;
			SingleNeedCoinCount = item2;
			composeMaterialList = item3;
			if (ComposeModel.Instance.IsInPurificationList())
			{
				ComposeModel.Instance.SetCurrentComposeMaterialList(new List<SingleItemInfo>());
				composeMaterialList.Reverse();
				foreach (ISingleItemInfo item4 in composeMaterialList)
				{
					ComposeModel.Instance.GetCurrentComposeMaterialList().Add(new SingleItemInfo
					{
						ItemId = item4.Proto_ItemId,
						ItemNum = item4.Proto_ItemNum
					});
				}
			}
			MaterialScrollView.RefreshByData(composeMaterialList, RefreshMaterialNeedNum);
		}
		else
		{
			UnlockMaterialComponent.SetUiActive(visibility: true);
			MaterialScrollView.SetActive(bActive: false);
			Nullable synthesisFormulaById2 = ComposeConfig.Instance.GetSynthesisFormulaById(ItemData.ConfigId);
			InventoryConfig instance = InventoryConfig.Instance;
			val = synthesisFormulaById2.Value;
			Nullable itemConfig = instance.GetItemConfig(val.FormulaItemId);
			if (itemConfig.HasValue)
			{
				PropMediumItemGrid propMediumItemGrid = new PropMediumItemGrid();
				val = synthesisFormulaById2.Value;
				propMediumItemGrid.Data = val.FormulaItemId;
				val = synthesisFormulaById2.Value;
				propMediumItemGrid.ItemConfigId = val.FormulaItemId;
				ItemInfo value = itemConfig.Value;
				propMediumItemGrid.BottomTextId = value.Name;
				propMediumItemGrid.IsProhibit = true;
				propMediumItemGrid.IsOmitBottomText = true;
				PropMediumItemGrid parameters = propMediumItemGrid;
				UnlockMaterialComponent.Apply(parameters);
			}
		}
	}

	private void RefreshExchangeMaterial()
	{
		Count = 1;
		NumberSelect.SetAddReduceButtonActive(state: true);
		NumberSelect.SetReduceButtonInteractive(state: true);
		NumberSelect.SetUiActive(visibility: false);
		NumberSelect.SetMaxBtnShowState(state: true);
		((UUIItem)GetText(30)).SetUIActive(true);
		UnlockMaterialComponent.SetUiActive(visibility: false);
		MaterialScrollView.SetActive(bActive: true);
		HasCoin = false;
		SingleNeedCoinCount = 0;
		CurrentSelectExchangeMaterialItem = 0;
		MaterialScrollView?.RefreshByData(new _003C_003Ez__ReadOnlySingleElementList<ISingleItemInfo>(new ISingleItemInfo
		{
			Proto_ItemId = 0,
			Proto_ItemNum = 0,
			Proto_IsUnlock = true,
			IsEmpty = true
		}));
		NumberSelect.Refresh(0);
	}

	private void RefreshExchangeMaterialBySelect(Action? callback = null)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		_003C_003Ec__DisplayClass66_0 obj = new _003C_003Ec__DisplayClass66_0();
		obj._003C_003E4__this = this;
		obj.callback = callback;
		int exchangeCountByTargetId = ComposeModel.Instance.GetExchangeCountByTargetId(ItemData.ConfigId);
		UniTaskExtensions.Forget(RefreshDataAsync(exchangeCountByTargetId));
		NumberSelect?.SetUiActive(visibility: true);
		int itemCountByConfigId = InventoryModel.Instance.GetItemCountByConfigId(CurrentSelectExchangeMaterialItem);
		NumberSelect?.Refresh(itemCountByConfigId / exchangeCountByTargetId);
		UUIText? text = GetText(43);
		if (text != null)
		{
			((UUIItem)text).SetUIActive(false);
		}
		[AsyncStateMachine(typeof(_003C_003Ec__DisplayClass66_0._003C_003CRefreshExchangeMaterialBySelect_003Eg__RefreshDataAsync_007C0_003Ed))]
		UniTask RefreshDataAsync(int itemNum)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			_003C_003Ec__DisplayClass66_0._003C_003CRefreshExchangeMaterialBySelect_003Eg__RefreshDataAsync_007C0_003Ed obj2 = default;
			obj2._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj2._003C_003E4__this = obj;
			obj2.itemNum = itemNum;
			obj2._003C_003E1__state = -1;
			obj2._003C_003Et__builder.Start<_003C_003Ec__DisplayClass66_0._003C_003CRefreshExchangeMaterialBySelect_003Eg__RefreshDataAsync_007C0_003Ed>(ref obj2);
			return obj2._003C_003Et__builder.Task;
		}
	}

	private (bool hasCoin, int coinCount, List<ISingleItemInfo> list) FilterMaterialList(List<ISingleItemInfo> list)
	{
		bool item = false;
		int item2 = 0;
		List<ISingleItemInfo> list2 = new List<ISingleItemInfo>(list.Count);
		foreach (ISingleItemInfo item3 in list)
		{
			if (item3.Proto_ItemId != ComposeController.Instance.ComposeCoinId)
			{
				list2.Add(item3);
				continue;
			}
			item = true;
			item2 = item3.Proto_ItemNum;
		}
		return (hasCoin: item, coinCount: item2, list: list2);
	}

	private void SetSelectedComposeItem(bool isNeedScroll = false)
	{
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		//IL_015f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
		int num = 0;
		if (TargetItem != 0)
		{
			IsRefreshByClick = true;
		}
		SynthesisFormula value;
		switch (ComposeModel.Instance.CurrentComposeListType)
		{
		case EComposeListType.ReagentProduction:
		{
			num = ((TargetItem != 0) ? GetTargetItemIndex(ReagentProductionDataList) : GetKeepSelectItemIndex(ReagentProductionDataList));
			IReagentProductionData reagentProductionData = ReagentProductionDataList[num];
			RefreshTips(reagentProductionData);
			value = ComposeConfig.Instance.GetSynthesisFormulaById(reagentProductionData.ConfigId).Value;
			SelectedItemId = value.ItemId;
			break;
		}
		case EComposeListType.Structure:
		{
			num = ((TargetItem != 0) ? GetTargetItemIndex(StructureDataList) : GetKeepSelectItemIndex(StructureDataList));
			IStructureData structureData = StructureDataList[num];
			RefreshTips(structureData);
			value = ComposeConfig.Instance.GetSynthesisFormulaById(structureData.ConfigId).Value;
			SelectedItemId = value.ItemId;
			break;
		}
		case EComposeListType.Purification:
		{
			num = ((TargetItem != 0) ? GetTargetItemIndex(PurificationDataList) : GetKeepSelectItemIndex(PurificationDataList));
			IPurificationData purificationData = PurificationDataList[num];
			RefreshTips(purificationData);
			value = ComposeConfig.Instance.GetSynthesisFormulaById(purificationData.ConfigId).Value;
			SelectedItemId = value.ItemId;
			break;
		}
		case EComposeListType.Collect:
		{
			num = ((TargetItem != 0) ? GetTargetItemIndex(CollectDataList) : GetKeepSelectItemIndex(CollectDataList));
			ICollectData collectData = CollectDataList[num];
			RefreshTips(collectData);
			value = ComposeConfig.Instance.GetSynthesisFormulaById(collectData.ConfigId).Value;
			SelectedItemId = value.ItemId;
			break;
		}
		case EComposeListType.Exchange:
		{
			num = ((TargetItem != 0) ? GetExchangeTargetItemIndex(ExchangeDataList) : GetExchangeKeepSelectItemIndex(ExchangeDataList));
			IExchangeData exchangeData = ExchangeDataList[num];
			RefreshTips(exchangeData);
			SelectedItemId = exchangeData.ConfigId;
			break;
		}
		}
		int num3;
		if (ComposeModel.Instance.CurrentComposeListType == EComposeListType.Exchange)
		{
			int num2 = ((num >= 0 && num < ExchangeDataList.Count) ? ExchangeDataList[num].ConfigId : 0);
			num3 = ((num2 > 0) ? ComposeScrollPanel.GetGridIndexByConfigId(num2) : (-1));
		}
		else
		{
			num3 = ComposeScrollPanel.GetGridIndexByItemIndex(num);
		}
		ComposeScrollPanel.DeselectCurrentGridProxy();
		if (isNeedScroll && num3 >= 0)
		{
			int scrollAnchorGridIndex = ComposeScrollPanel.GetScrollAnchorGridIndex(num3);
			ComposeScrollPanel.ScrollToGridIndex(scrollAnchorGridIndex);
		}
		if (num3 >= 0)
		{
			ComposeScrollPanel.SelectGridProxy(num3);
		}
	}

	private int GetExchangeTargetItemIndex(IReadOnlyList<IBaseItemData> itemList)
	{
		int num = NoLinq.FindIndex<IBaseItemData>(itemList, (Predicate<IBaseItemData>)((IBaseItemData data) => data.ConfigId == TargetItem));
		if (num < 0)
		{
			return 0;
		}
		return num;
	}

	private int GetExchangeKeepSelectItemIndex(IReadOnlyList<IBaseItemData> itemList)
	{
		int num = NoLinq.FindIndex<IBaseItemData>(itemList, (Predicate<IBaseItemData>)((IBaseItemData data) => data.ConfigId == SelectedItemId));
		if (num >= 0)
		{
			return num;
		}
		int firstConfigId = ComposeScrollPanel.GetFirstItemConfigId();
		if (firstConfigId > 0)
		{
			int num2 = NoLinq.FindIndex<IBaseItemData>(itemList, (Predicate<IBaseItemData>)((IBaseItemData data) => data.ConfigId == firstConfigId));
			if (num2 >= 0)
			{
				return num2;
			}
		}
		return 0;
	}

	private int GetTargetItemIndex(IReadOnlyList<IBaseItemData> itemList)
	{
		int num = NoLinq.FindIndex<IBaseItemData>(itemList, (Predicate<IBaseItemData>)((IBaseItemData data) =>
		{
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			Nullable synthesisFormulaById = ComposeConfig.Instance.GetSynthesisFormulaById(data.ConfigId);
			int? num2;
			if (!synthesisFormulaById.HasValue)
			{
				num2 = null;
			}
			else
			{
				SynthesisFormula valueOrDefault = synthesisFormulaById.GetValueOrDefault();
				num2 = valueOrDefault.ItemId;
			}
			return num2 == TargetItem;
		}));
		if (num < 0)
		{
			return 0;
		}
		return num;
	}

	private int GetKeepSelectItemIndex(IReadOnlyList<IBaseItemData> itemList)
	{
		int num = NoLinq.FindIndex<IBaseItemData>(itemList, (Predicate<IBaseItemData>)((IBaseItemData data) =>
		{
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			Nullable synthesisFormulaById = ComposeConfig.Instance.GetSynthesisFormulaById(data.ConfigId);
			int? num2;
			if (!synthesisFormulaById.HasValue)
			{
				num2 = null;
			}
			else
			{
				SynthesisFormula valueOrDefault = synthesisFormulaById.GetValueOrDefault();
				num2 = valueOrDefault.ItemId;
			}
			return num2 == SelectedItemId;
		}));
		if (num < 0)
		{
			return 0;
		}
		return num;
	}

	private void OnComposeItemClick(MediumItemGridExtendCallback callbackParameter)
	{
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		IBaseItemData baseItemData = callbackParameter.Data as IBaseItemData;
		if (baseItemData == ItemData)
		{
			return;
		}
		IsRefreshByClick = true;
		int itemIndex = 0;
		ComposeScrollPanel.DeselectCurrentGridProxy();
		SynthesisFormula value;
		switch (baseItemData.MainType)
		{
		case EComposeListType.ReagentProduction:
			value = ComposeConfig.Instance.GetSynthesisFormulaById(baseItemData.ConfigId).Value;
			SelectedItemId = value.ItemId;
			itemIndex = ReagentProductionDataList.IndexOf((IReagentProductionData)baseItemData);
			break;
		case EComposeListType.Structure:
			value = ComposeConfig.Instance.GetSynthesisFormulaById(baseItemData.ConfigId).Value;
			SelectedItemId = value.ItemId;
			itemIndex = StructureDataList.IndexOf((IStructureData)baseItemData);
			break;
		case EComposeListType.Purification:
			value = ComposeConfig.Instance.GetSynthesisFormulaById(baseItemData.ConfigId).Value;
			SelectedItemId = value.ItemId;
			itemIndex = PurificationDataList.IndexOf((IPurificationData)baseItemData);
			break;
		case EComposeListType.Collect:
			value = ComposeConfig.Instance.GetSynthesisFormulaById(baseItemData.ConfigId).Value;
			SelectedItemId = value.ItemId;
			itemIndex = CollectDataList.IndexOf((ICollectData)baseItemData);
			break;
		case EComposeListType.Exchange:
			SelectedItemId = baseItemData.ConfigId;
			itemIndex = ExchangeDataList.IndexOf((IExchangeData)baseItemData);
			break;
		}
		int num = ((baseItemData.MainType == EComposeListType.Exchange) ? ComposeScrollPanel.GetGridIndexByConfigId(baseItemData.ConfigId) : ComposeScrollPanel.GetGridIndexByItemIndex(itemIndex));
		if (num < 0 || !ComposeScrollPanel.IsGridDisplaying(num))
		{
			IsRefreshByClick = false;
			return;
		}
		if (baseItemData.IsNew)
		{
			NewFlagModel.Instance.RemoveNewFlag(ELocalStoragePlayerKey.ComposeLevelKey, baseItemData.ConfigId);
			baseItemData.IsNew = false;
		}
		ComposeScrollPanel.SelectGridProxy(num);
		ComposeScrollPanel.RefreshGridProxy(num);
		RefreshTips(baseItemData);
	}

	private void BackClick()
	{
		CloseMe();
	}

	private CommonTabItem TabItemProxyCreate(UUIItem? uiItem, int? index)
	{
		return new CommonTabItem();
	}

	private void ToggleCallBack(int index)
	{
		LastClickTime = Time.Instance.Now;
		EComposeListType eComposeListType = TabList[index];
		if (ComposeModel.Instance.CurrentComposeListType != eComposeListType)
		{
			ComposeModel.Instance.CurrentComposeListType = eComposeListType;
			SwitchComposeLevelShow();
			SwitchComposeItemScroll();
			LevelSequencePlayer?.PlayLevelSequenceByName("Switch", blockClick: true);
			if (eComposeListType != EComposeListType.Exchange)
			{
				EventSystem.Instance.Emit(EEventName.FinishGuideStepByEvent, "ComposeCarryOnView");
			}
		}
	}

	private void SwitchComposeItemScroll()
	{
		FilterComponent.SetActive(visibility: false);
		SortComponent.SetActive(visibility: false);
		switch (ComposeModel.Instance.CurrentComposeListType)
		{
		case EComposeListType.ReagentProduction:
		{
			FilterComponent.UpdateData(EFilterSortGroupId.ReagentList, GetItemList());
			int uniqueIdByGroupId5 = FilterComponent.GetUniqueIdByGroupId(EFilterSortGroupId.ReagentList);
			SortComponent.SetFilterUniqueId(uniqueIdByGroupId5);
			SortComponent.SetResultDataDirty();
			SortComponent.UpdateData(EFilterSortGroupId.ReagentList, GetItemList());
			int uniqueIdByGroupId6 = SortComponent.GetUniqueIdByGroupId(EFilterSortGroupId.ReagentList);
			FilterComponent.SetSortUniqueId(uniqueIdByGroupId6);
			break;
		}
		case EComposeListType.Structure:
		{
			FilterComponent.UpdateData(EFilterSortGroupId.StructureList, GetItemList());
			int uniqueIdByGroupId3 = FilterComponent.GetUniqueIdByGroupId(EFilterSortGroupId.StructureList);
			SortComponent.SetFilterUniqueId(uniqueIdByGroupId3);
			SortComponent.SetResultDataDirty();
			SortComponent.UpdateData(EFilterSortGroupId.StructureList, GetItemList());
			int uniqueIdByGroupId4 = SortComponent.GetUniqueIdByGroupId(EFilterSortGroupId.StructureList);
			FilterComponent.SetSortUniqueId(uniqueIdByGroupId4);
			break;
		}
		case EComposeListType.Purification:
			SortComponent.SetResultDataDirty();
			SortComponent.UpdateData(EFilterSortGroupId.PurificationList, GetItemList());
			break;
		case EComposeListType.Exchange:
		{
			FilterComponent.UpdateData(EFilterSortGroupId.ComposeExchange, GetItemList());
			int uniqueIdByGroupId = FilterComponent.GetUniqueIdByGroupId(EFilterSortGroupId.ComposeExchange);
			SortComponent.SetFilterUniqueId(uniqueIdByGroupId);
			SortComponent.SetResultDataDirty();
			SortComponent.UpdateData(EFilterSortGroupId.ComposeExchange, GetItemList());
			int uniqueIdByGroupId2 = SortComponent.GetUniqueIdByGroupId(EFilterSortGroupId.ComposeExchange);
			FilterComponent.SetSortUniqueId(uniqueIdByGroupId2);
			break;
		}
		case EComposeListType.Collect:
			OnFilterSortRefresh(GetItemList(), arg1: false, EFilterSortType.Filter);
			break;
		}
	}

	public void RefreshTips(IBaseItemData data, bool refreshDrag = true)
	{
		if (ItemData != null && ItemData.ConfigId != data.ConfigId)
		{
			ComposeModel.Instance.CurrentComposeRoleId = 0;
		}
		ItemData = data;
		BottomTextNeedShow = false;
		switch (ItemData.MainType)
		{
		case EComposeListType.ReagentProduction:
			RefreshReagentProduction();
			break;
		case EComposeListType.Structure:
			RefreshStructure();
			break;
		case EComposeListType.Purification:
			RefreshPurification(refreshDrag);
			break;
		case EComposeListType.Collect:
			RefreshCollect(refreshDrag);
			break;
		case EComposeListType.Exchange:
			RefreshExchange(refreshDrag);
			break;
		}
		CheckCanInteractConfirm();
		RefreshLimitTime();
		RefreshLimitCount();
		RefreshBottomMiddleTips();
		RefreshBottomText();
		IsRefreshByClick = false;
	}

	private void CheckCanInteractConfirm()
	{
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		ComposeModel instance = ComposeModel.Instance;
		bool flag = true;
		bool flag2 = true;
		bool isCoinEnough = true;
		bool flag3 = true;
		if (ItemData.MainType != EComposeListType.Exchange)
		{
			flag = instance.CheckComposeMaterialEnough(ItemData.ConfigId);
			flag2 = instance.CheckUnlock(ItemData);
			isCoinEnough = instance.CheckCoinEnough(ItemData.ConfigId);
			flag3 = instance.CheckLimitCount(ItemData);
		}
		GetText(38).SetText(GetDisableText(flag2, flag, isCoinEnough, flag3), true);
		GetItem(25).SetUIActive(!(flag2 & flag & flag3));
		((ULGUIBehaviour)GetButton(24)).RootUIComp.Get().SetUIActive(flag2 & flag & flag3);
	}

	public void RefreshReagentProduction()
	{
		RefreshTopB();
		RefreshProficiency(isVisible: true);
		RefreshMaterial();
	}

	public void RefreshStructure()
	{
		RefreshTopB();
		RefreshProficiency(isVisible: false);
		RefreshMaterial();
	}

	public void RefreshPurification(bool refreshDrag = true)
	{
		RefreshTopA(refreshDrag);
		if (ItemData.IsUnlock <= 0)
		{
			NumberSelect.Refresh(0);
		}
		RefreshMaterial();
		RefreshDragAbout();
	}

	public void RefreshCollect(bool refreshDrag = true)
	{
		RefreshTopA(refreshDrag);
		if (ItemData.IsUnlock <= 0)
		{
			NumberSelect.Refresh(0);
		}
		RefreshMaterial();
		RefreshDragAbout();
	}

	public void RefreshExchange(bool refreshDrag = true)
	{
		RefreshTopA(refreshDrag);
		if (ItemData.IsUnlock <= 0)
		{
			NumberSelect.Refresh(0);
		}
		RefreshExchangeMaterial();
		RefreshDragAbout();
	}

	private void RefreshTopA(bool refreshDrag = true)
	{
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		UUIItem? item = GetItem(5);
		if (item != null)
		{
			item.SetUIActive(true);
		}
		UUIItem? item2 = GetItem(9);
		if (item2 != null)
		{
			item2.SetUIActive(false);
		}
		int num;
		if (ItemData.MainType != EComposeListType.Exchange)
		{
			Nullable synthesisFormulaById = ComposeConfig.Instance.GetSynthesisFormulaById(ItemData.ConfigId);
			if (!synthesisFormulaById.HasValue)
			{
				num = 0;
			}
			else
			{
				SynthesisFormula valueOrDefault = synthesisFormulaById.GetValueOrDefault();
				num = valueOrDefault.ItemId;
			}
		}
		else
		{
			num = ItemData.ConfigId;
		}
		int itemId = num;
		string itemName = CSharpScript.Game.Module.Item.ItemConfig.Instance.GetItemName(itemId);
		GetText(6).SetText(itemName, true);
		if (!refreshDrag)
		{
			return;
		}
		List<IBaseItemData> list = ((!IsSingleDirectionExchange(ItemData)) ? ComposeModel.Instance.GetSameGroupItem(ItemData) : new List<IBaseItemData> { ItemData });
		int attachTo = 0;
		for (int i = 0; i < list.Count; i++)
		{
			if (ItemData == list[i])
			{
				attachTo = i;
				break;
			}
		}
		NoCircleExhibitionView?.ReloadView(list.Count, list.ToArray(), attachTo);
		DragList = list;
	}

	private bool IsSingleDirectionExchange(IBaseItemData? data)
	{
		if (data is IExchangeData exchangeData && data.MainType == EComposeListType.Exchange)
		{
			return exchangeData.IsSingleDirection;
		}
		return false;
	}

	private void RefreshTopB()
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		UUIItem? item = GetItem(9);
		if (item != null)
		{
			item.SetUIActive(true);
		}
		UUIItem? item2 = GetItem(5);
		if (item2 != null)
		{
			item2.SetUIActive(false);
		}
		Nullable synthesisFormulaById = ComposeConfig.Instance.GetSynthesisFormulaById(ItemData.ConfigId);
		CSharpScript.Game.Module.Item.ItemConfig instance = CSharpScript.Game.Module.Item.ItemConfig.Instance;
		SynthesisFormula value = synthesisFormulaById.Value;
		string itemName = instance.GetItemName(value.ItemId);
		GetText(13).SetText(itemName, true);
		InventoryModel instance2 = InventoryModel.Instance;
		value = synthesisFormulaById.Value;
		int commonItemCount = instance2.GetCommonItemCount(value.ItemId);
		LguiUtil.Instance.SetLocalText(GetText(12), "ItemTipsHaveNum", new _003C_003Ez__ReadOnlySingleElementList<object>(commonItemCount));
		CSharpScript.Game.Module.Item.ItemConfig instance3 = CSharpScript.Game.Module.Item.ItemConfig.Instance;
		value = synthesisFormulaById.Value;
		Nullable config = instance3.GetConfig(value.ItemId);
		if (config.HasValue)
		{
			ItemInfo value2 = config.Value;
			SetTextureByPath(value2.Icon, GetTexture(11));
			CSharpScript.Game.Module.Item.ItemConfig instance4 = CSharpScript.Game.Module.Item.ItemConfig.Instance;
			value = synthesisFormulaById.Value;
			string itemAttributeDesc = instance4.GetItemAttributeDesc(value.ItemId);
			UUIText? text = GetText(15);
			if (text != null)
			{
				text.SetText(itemAttributeDesc ?? "", true);
			}
			CSharpScript.Game.Module.Item.ItemConfig instance5 = CSharpScript.Game.Module.Item.ItemConfig.Instance;
			value2 = config.Value;
			Nullable qualityConfig = instance5.GetQualityConfig(value2.QualityId);
			if (qualityConfig.HasValue)
			{
				QualityInfo value3 = qualityConfig.Value;
				SetSpriteByPath(value3.ComposeQualityBg, GetSprite(10), setSize: false);
			}
		}
	}

	private string GetDisableText(bool isUnlock, bool isMatEnough, bool isCoinEnough, bool isMakeCountEnough)
	{
		if (!isUnlock)
		{
			return ConfigMultiTextLang.GetLocalTextNew("GenericPrompt_Unlocked_TipsText", (string)null);
		}
		if (!isMatEnough)
		{
			string localTextNew = ConfigMultiTextLang.GetLocalTextNew("LackMakeMaterial", (string)null);
			if (!isCoinEnough)
			{
				return StringUtils.Format(localTextNew, new string[1] { CSharpScript.Game.Module.Item.ItemConfig.Instance.GetItemName(ComposeController.Instance.ComposeCoinId) });
			}
			return StringUtils.Format(localTextNew, new string[1] { ConfigMultiTextLang.GetLocalTextNew("Material_Text", (string)null) });
		}
		if (!isMakeCountEnough)
		{
			string refreshLimitTime = ComposeModel.Instance.GetRefreshLimitTime();
			if (refreshLimitTime != null)
			{
				return StringUtils.Format(ConfigMultiTextLang.GetLocalTextNew("LackMakeCount", (string)null), new string[1] { refreshLimitTime });
			}
			return ConfigMultiTextLang.GetLocalTextNew("LackMakeCountWithoutTime", (string)null);
		}
		return "";
	}

	private void RefreshLimitCount()
	{
		IBaseItemData itemData = ItemData;
		if (itemData.TotalMakeCountInLimitTime <= 0)
		{
			NumberSelect.ResetLimitMaxValue();
			((UUIItem)GetText(21)).SetUIActive(false);
			return;
		}
		BottomTextNeedShow = true;
		int num = itemData.TotalMakeCountInLimitTime - itemData.MadeCountInLimitTime;
		NumberSelect.SetLimitMaxValue(Math.Max(1, num));
		((UUIItem)GetText(21)).SetUIActive(true);
		string text = num.ToString();
		if (num == 0)
		{
			text = StringUtils.Format("<color=#c25757>{0}</color>", new string[1] { num.ToString() });
		}
		LguiUtil.Instance.SetLocalTextNew(GetText(21), "MakeLimit", new _003C_003Ez__ReadOnlyArray<object>(new object[2] { text, itemData.TotalMakeCountInLimitTime }));
	}

	private bool ShouldShowBottomMiddleTips()
	{
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		if (TipsItemData == null || TipsItemData.Count <= 0)
		{
			return false;
		}
		if (ItemData.MainType == EComposeListType.Exchange)
		{
			return ItemData.ConfigId == TipsItemData.ItemId;
		}
		Nullable synthesisFormulaById = ComposeConfig.Instance.GetSynthesisFormulaById(ItemData.ConfigId);
		int? num;
		if (!synthesisFormulaById.HasValue)
		{
			num = null;
		}
		else
		{
			SynthesisFormula valueOrDefault = synthesisFormulaById.GetValueOrDefault();
			num = valueOrDefault.ItemId;
		}
		return num == TipsItemData.ItemId;
	}

	private void RefreshBottomMiddleTips()
	{
		if (ShouldShowBottomMiddleTips())
		{
			BottomTextNeedShow = true;
			UUIText? text = GetText(22);
			if (text != null)
			{
				((UUIItem)text).SetUIActive(true);
			}
			int commonItemCount = InventoryModel.Instance.GetCommonItemCount(TipsItemData.ItemId);
			int count = TipsItemData.Count;
			string text2 = "";
			text2 = ((commonItemCount >= count) ? StringUtils.Format("<color=#36cd33>{0}</color>", new string[1] { commonItemCount.ToString() }) : StringUtils.Format("<color=#c25757>{0}</color>", new string[1] { commonItemCount.ToString() }));
			UUISprite? sprite = GetSprite(42);
			if (sprite != null)
			{
				((UUIItem)sprite).SetUIActive(commonItemCount >= count);
			}
			string text3 = null;
			text3 = ((!SkipSourceView.HasValue) ? "ComposeNeedTips" : SkipViewPrefixMap.GetValueOrDefault(SkipSourceView.Value, "ComposeNeedTips"));
			LguiUtil.Instance.SetLocalTextNew(GetText(22), text3, new _003C_003Ez__ReadOnlyArray<object>(new object[2]
			{
				text2,
				count.ToString()
			}));
		}
		else
		{
			UUIText? text4 = GetText(22);
			if (text4 != null)
			{
				((UUIItem)text4).SetUIActive(false);
			}
		}
		UUIText? text5 = GetText(43);
		if (text5 != null)
		{
			((UUIItem)text5).SetUIActive(ItemData.MainType == EComposeListType.Exchange && CurrentSelectExchangeMaterialItem == 0 && !IsSingleDirectionExchange(ItemData));
		}
	}

	private void RefreshBottomText()
	{
		GetItem(37).SetUIActive(BottomTextNeedShow);
	}

	private void MoveDragGrid(IBaseItemData? data, EComposeListType type, bool? isFormClick = false)
	{
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		if (data == null || ItemData == data || IsRefreshByClick || ComposeModel.Instance.CurrentComposeListType != type)
		{
			return;
		}
		ComposeModel.Instance.CurrentComposeRoleId = 0;
		ItemData = data;
		BottomTextNeedShow = false;
		SynthesisFormula valueOrDefault;
		if (ItemData.MainType == EComposeListType.Purification)
		{
			Nullable synthesisFormulaById = ComposeConfig.Instance.GetSynthesisFormulaById(data.ConfigId);
			int selectedItemId;
			if (!synthesisFormulaById.HasValue)
			{
				selectedItemId = 0;
			}
			else
			{
				valueOrDefault = synthesisFormulaById.GetValueOrDefault();
				selectedItemId = valueOrDefault.ItemId;
			}
			SelectedItemId = selectedItemId;
			RefreshPurification(refreshDrag: false);
		}
		if (ItemData.MainType == EComposeListType.Collect)
		{
			Nullable synthesisFormulaById = ComposeConfig.Instance.GetSynthesisFormulaById(data.ConfigId);
			int selectedItemId2;
			if (!synthesisFormulaById.HasValue)
			{
				selectedItemId2 = 0;
			}
			else
			{
				valueOrDefault = synthesisFormulaById.GetValueOrDefault();
				selectedItemId2 = valueOrDefault.ItemId;
			}
			SelectedItemId = selectedItemId2;
			RefreshCollect(refreshDrag: false);
		}
		if (ItemData.MainType == EComposeListType.Exchange)
		{
			SelectedItemId = data.ConfigId;
			RefreshExchange(refreshDrag: false);
			RefreshExchangeView();
		}
		CheckCanInteractConfirm();
		RefreshLimitTime();
		RefreshLimitCount();
		RefreshBottomMiddleTips();
		RefreshBottomText();
		SelectComposeItem();
		if (isFormClick == true)
		{
			NoCircleExhibitionViewAttachTo();
		}
	}

	private void RefreshDragAbout()
	{
		UUIItem? item = GetItem(39);
		if (item != null)
		{
			item.SetUIActive(true);
		}
		UUIItem? item2 = GetItem(40);
		if (item2 != null)
		{
			item2.SetUIActive(true);
		}
		if (ItemData?.ConfigId == DragList[0].ConfigId)
		{
			UUIItem? item3 = GetItem(39);
			if (item3 != null)
			{
				item3.SetUIActive(false);
			}
		}
		if (ItemData?.ConfigId == DragList[DragList.Count - 1].ConfigId)
		{
			UUIItem? item4 = GetItem(40);
			if (item4 != null)
			{
				item4.SetUIActive(false);
			}
		}
	}

	private void NoCircleExhibitionViewAttachTo()
	{
		int showItemIndex = 0;
		for (int i = 0; i < DragList.Count; i++)
		{
			if (ItemData == DragList[i])
			{
				showItemIndex = i;
				break;
			}
		}
		NoCircleExhibitionView?.AttachToIndex(showItemIndex);
	}

	private void SelectComposeItem()
	{
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		int num = 0;
		switch (ComposeModel.Instance.CurrentComposeListType)
		{
		case EComposeListType.ReagentProduction:
			num = GetScrollItemIndex(ReagentProductionDataList);
			break;
		case EComposeListType.Purification:
			num = GetScrollItemIndex(PurificationDataList);
			break;
		case EComposeListType.Collect:
			num = GetScrollItemIndex(CollectDataList);
			break;
		case EComposeListType.Structure:
			num = GetScrollItemIndex(StructureDataList);
			break;
		case EComposeListType.Exchange:
			num = GetScrollItemIndex(ExchangeDataList);
			break;
		}
		int num3;
		if (ComposeModel.Instance.CurrentComposeListType == EComposeListType.Exchange)
		{
			int num2 = ((num >= 0 && num < ExchangeDataList.Count) ? ExchangeDataList[num].ConfigId : 0);
			num3 = ((num2 > 0) ? ComposeScrollPanel.GetGridIndexByConfigId(num2) : (-1));
		}
		else
		{
			num3 = ComposeScrollPanel.GetGridIndexByItemIndex(num);
		}
		if (num3 >= 0)
		{
			ComposeScrollPanel.ScrollToGridIndex(num3);
			ComposeScrollPanel.SelectGridProxy(num3);
			UUIExtendToggle val = ComposeScrollPanel.GetGridProxy(num3)?.GetInnerGrid().GetItemGridExtendToggle();
			if (val != null)
			{
				UiNavigationNewController.Instance.SetNavigationFocusForViewSameGroup(TWeakObjectPtr<UUIItem>.op_Implicit(((ULGUIBehaviour)val).RootUIComp));
			}
		}
	}

	private int GetScrollItemIndex(IReadOnlyList<IBaseItemData> dataList)
	{
		int num = NoLinq.IndexOf<IBaseItemData>(dataList, ItemData);
		if (num < 0)
		{
			for (int i = 0; i < dataList.Count; i++)
			{
				if (dataList[i].ConfigId == ItemData.ConfigId)
				{
					return i;
				}
			}
		}
		return num;
	}

	private void OpenLeftPopView()
	{
		UUIItem? item = GetItem(26);
		if (item != null)
		{
			item.SetUIActive(true);
		}
		TabComponent?.SetCloseBtnShowState(state: false);
		MaterialScrollView?.GetScrollItemByIndex(0)?.SetComposeChangeAble(false);
		RefreshExchangeView();
		LevelSequencePlayer?.PlayLevelSequenceByName("PopupShow", blockClick: true);
		EventSystem.Instance.Emit(EEventName.FinishGuideStepByEvent, "ComposeCarryOnView");
	}

	private void RefreshExchangeView()
	{
		if (!GetItem(26).bIsUIActive)
		{
			return;
		}
		List<ISingleItemInfo> exchangeMaterialListByGroupId = ComposeModel.Instance.GetExchangeMaterialListByGroupId((ItemData as IExchangeData).ExchangeGroupId);
		ComposeModel.Instance.CurrentExchangeConsume = ComposeModel.Instance.GetExchangeCountByTargetId(ItemData.ConfigId);
		List<ISingleItemInfo> list = new List<ISingleItemInfo>(exchangeMaterialListByGroupId.Count);
		foreach (ISingleItemInfo item in exchangeMaterialListByGroupId)
		{
			if (item.Proto_ItemId != ItemData.ConfigId)
			{
				list.Add(item);
			}
		}
		list.Sort((ISingleItemInfo a, ISingleItemInfo b) => (a.Proto_ItemNum != b.Proto_ItemNum) ? (b.Proto_ItemNum - a.Proto_ItemNum) : (a.Proto_ItemId - b.Proto_ItemId));
		ExchangeScrollView?.RefreshByData(list);
	}

	private void OnSecondTimerRefresh(float _)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		RefreshItemLimitTime();
		if (CheckIsLimitCountRefresh())
		{
			UniTaskExtensions.Forget(Temp());
		}
		else if (CheckHasItemTimeOut())
		{
			UniTaskExtensions.Forget(Temp2());
		}
		[AsyncStateMachine(typeof(_003C_003COnSecondTimerRefresh_003Eg__Temp_007C100_0_003Ed))]
		UniTask Temp()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003COnSecondTimerRefresh_003Eg__Temp_007C100_0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = this;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003COnSecondTimerRefresh_003Eg__Temp_007C100_0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}
		[AsyncStateMachine(typeof(_003C_003COnSecondTimerRefresh_003Eg__Temp_007C100_1_003Ed))]
		UniTask Temp2()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003COnSecondTimerRefresh_003Eg__Temp_007C100_1_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = this;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003COnSecondTimerRefresh_003Eg__Temp_007C100_1_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}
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

	private void OnCookResponse()
	{
		TargetItem = SelectedItemId;
		SwitchComposeItemScroll();
		RefreshExchangeView();
		TargetItem = 0;
	}

	private bool CheckIsLimitCountRefresh()
	{
		return ComposeModel.Instance.GetRefreshLimitTimeValue() <= 0.0;
	}

	private void RefreshItemLimitTime()
	{
		if (ItemData != null && ItemData.ExistEndTime > 0.0)
		{
			RefreshLimitTime();
			RefreshBottomText();
		}
	}

	private void OnCloseView(EUiViewName viewName, int viewId)
	{
		if (!(viewName != EUiViewName.CompositeRewardView))
		{
			ChildPopView?.PopItem.SetActive(visibility: true);
			ChildPopView?.PlayLevelSequenceByName("Start", blockClick: false);
			EventSystem.Instance.Emit(EEventName.HangPlotViewHud, p1: false);
		}
	}

	private void ComposeSwitchType(EComposeListType type, int itemId)
	{
		if (ComposeModel.Instance.CurrentComposeListType != type)
		{
			ComposeModel.Instance.CurrentComposeListType = type;
			TargetItem = itemId;
			SwitchComposeLevelShow();
			SwitchComposeItemScroll();
			int index = TabList.IndexOf(type);
			TabComponent?.SelectToggleByIndex(index, bIgnored: true);
			SelectedItemId = TargetItem;
			TargetItem = 0;
			OnClickLeftPopItemCloseBtn();
		}
	}

	private CommonTabData GetCommonData(int index)
	{
		return new CommonTabData(UiResourceConfig.Instance.GetResourcePath(ComposeDefine.ComposeTypeSprite[TabList[index]]), new CommonTabTitleData(ComposeDefine.ComposeTypeName[TabList[index]]));
	}

	private ComposeCircleItem CreateCircleItem(AActor actor, int index, int showNum)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		ComposeCircleItem composeCircleItem = new ComposeCircleItem();
		composeCircleItem.CreateByActorAsync(actor);
		composeCircleItem.ButtonFunction = MoveDragGrid;
		composeCircleItem.CheckToggleCanClick = CheckToggleCanClick;
		composeCircleItem.ItemCurve = ItemCurve;
		return composeCircleItem;
	}

	private bool CheckToggleCanClick()
	{
		if (NoCircleExhibitionView.MovingState())
		{
			return false;
		}
		return true;
	}

	private void OnClickComposeLevelBtn()
	{
		ComposeModel.Instance.CurrentComposeViewType = EComposeViewType.ComposeLevelType;
		UiManager.Instance.OpenView(EUiViewName.ComposeLevelView);
	}

	private void OnClickConfirmBtn()
	{
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		int exchangeCountByTargetId = ComposeModel.Instance.GetExchangeCountByTargetId(ItemData.ConfigId);
		if (((UUISelectableComponent)GetButton(24)).IsSelfInteractive)
		{
			IsRefreshByClick = true;
			if (ItemData.MainType == EComposeListType.Exchange)
			{
				if (CurrentSelectExchangeMaterialItem == 0)
				{
					IsRefreshByClick = false;
					ScrollingTipsController.Instance.ShowTipsByTextId("ComposeExchangeNotFindItemTips");
				}
				else
				{
					UniTaskExtensions.Forget(SendExchangeAsync(exchangeCountByTargetId));
				}
			}
			else
			{
				UniTaskExtensions.Forget(SendManufactureAsync());
			}
		}
		else
		{
			ComposeController.Instance.PlayCompositeFailDisplay(() =>
			{
				ComposeController.Instance.PlayCompositeLoopDisplay();
			});
		}
		[AsyncStateMachine(typeof(_003C_003COnClickConfirmBtn_003Eg__SendExchangeAsync_007C111_0_003Ed))]
		UniTask SendExchangeAsync(int itemNum)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			_003C_003COnClickConfirmBtn_003Eg__SendExchangeAsync_007C111_0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = this;
			obj.itemNum = itemNum;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003COnClickConfirmBtn_003Eg__SendExchangeAsync_007C111_0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}
		[AsyncStateMachine(typeof(_003C_003COnClickConfirmBtn_003Eg__SendManufactureAsync_007C111_1_003Ed))]
		UniTask SendManufactureAsync()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003COnClickConfirmBtn_003Eg__SendManufactureAsync_007C111_1_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = this;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003COnClickConfirmBtn_003Eg__SendManufactureAsync_007C111_1_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}
	}

	private void OnClickLeftPopItemCloseBtn()
	{
		UUIItem? item = GetItem(26);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		TabComponent?.SetCloseBtnShowState(state: true);
		if (CurrentSelectExchangeMaterialItem != 0)
		{
			MaterialScrollView?.GetScrollItemByIndex(0)?.SetComposeChangeAble(true);
		}
		LevelSequencePlayer?.PlayLevelSequenceByName("PopupHide", blockClick: true);
	}
}
