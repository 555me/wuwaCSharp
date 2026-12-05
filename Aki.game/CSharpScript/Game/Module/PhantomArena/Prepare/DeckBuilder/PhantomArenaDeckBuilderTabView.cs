using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Common.InputView.Controller;
using CSharpScript.Game.Module.PhantomArena.Common.CardItem.Item;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.PhantomArena.Prepare.DeckBuilder;

public class PhantomArenaDeckBuilderTabView : PhantomArenaChildViewBase
{
	private static class EComponent
	{
		public const int ElementTabLoopScrollView = 0;

		public const int ElementTabItem = 1;

		public const int CardLayout = 2;

		public const int CardItem = 3;

		public const int FilterItem = 4;

		public const int CardEmptyItem = 5;

		public const int PageText = 6;

		public const int PrePageBtn = 7;

		public const int NextPageBtn = 8;

		public const int SortItem = 9;

		public const int QuicklyBuildBtn = 10;

		public const int SaveBtn = 11;

		public const int DeckSlotsPanelItem = 12;

		public const int RenameBtn = 13;

		public const int DeleteBtn = 14;

		public const int TextFullTip = 15;

		public const int ItemFullTip = 16;

		public const int LongPressItem = 17;

		public const int SpriteLongPressBar = 18;

		public const int ItemDetailTipPanel = 19;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003C_003COnChangeNameBtnClick_003Eg__inputCallBack_007C84_0_003Ed : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<ErrorCode> _003C_003Et__builder;

		public PhantomArenaDeckBuilderTabView _003C_003E4__this;

		public string input;

		private Awaiter<ErrorCode> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_011f: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomArenaDeckBuilderTabView phantomArenaDeckBuilderTabView = _003C_003E4__this;
			ErrorCode result;
			try
			{
				Awaiter<ErrorCode> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00c3;
				}
				int num2 = phantomArenaDeckBuilderTabView.DeckInfo?.GetDeckServerId() ?? (-1);
				if (num2 >= 0)
				{
					val = PhantomArenaController.Instance.CardGroupNameRequest(input, num2, phantomArenaDeckBuilderTabView.ActivityId).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<ErrorCode>, _003C_003COnChangeNameBtnClick_003Eg__inputCallBack_007C84_0_003Ed>(ref val, ref this);
						return;
					}
					goto IL_00c3;
				}
				phantomArenaDeckBuilderTabView.DeckInfo?.SetDeckName(input);
				phantomArenaDeckBuilderTabView.DeckSlotsPanel?.RefreshNameText();
				result = (ErrorCode)0;
				goto end_IL_000e;
				IL_00c3:
				ErrorCode result2 = val.GetResult();
				if ((int)result2 == 0)
				{
					phantomArenaDeckBuilderTabView.DeckInfo?.SetDeckName(input);
					phantomArenaDeckBuilderTabView.DeckSlotsPanel?.RefreshNameText();
				}
				result = result2;
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result);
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
	private struct _003COnBeforeShowAsyncImplement_003Ed__31 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomArenaDeckBuilderTabView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_019f: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_0166: Unknown result type (might be due to invalid IL or missing references)
			//IL_016b: Unknown result type (might be due to invalid IL or missing references)
			//IL_016f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0174: Unknown result type (might be due to invalid IL or missing references)
			//IL_0188: Unknown result type (might be due to invalid IL or missing references)
			//IL_0189: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomArenaDeckBuilderTabView phantomArenaDeckBuilderTabView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01ba;
				}
				phantomArenaDeckBuilderTabView.ViewModel?.SetViewTitle("PhantomArenaDeckOverviewTabView_Name");
				phantomArenaDeckBuilderTabView.ViewModel?.SetViewHelpId(336);
				phantomArenaDeckBuilderTabView.ViewModel?.SetViewHelpBtnActive(obj: true);
				phantomArenaDeckBuilderTabView.ViewModel?.SetViewIcon("SP_IconSoundRemnantArena3");
				phantomArenaDeckBuilderTabView.DeckInfo = phantomArenaDeckBuilderTabView.ViewModel?.GetCurEditDeck();
				if (phantomArenaDeckBuilderTabView.DeckInfo != null)
				{
					phantomArenaDeckBuilderTabView.SetMainViewOverrideCloseFunc();
					phantomArenaDeckBuilderTabView.ShowLockedSwitchItem = phantomArenaDeckBuilderTabView.ViewModel?.GetSwitchItem();
					phantomArenaDeckBuilderTabView.ShowLockedSwitchItem?.SetActive(visibility: true);
					phantomArenaDeckBuilderTabView.ShowLockedSwitchItem?.SetToggleState(bOpen: false);
					phantomArenaDeckBuilderTabView.ShowLockedSwitchItem?.SetOnStateChangedCallback(phantomArenaDeckBuilderTabView.OnShowLockedToggleChange);
					phantomArenaDeckBuilderTabView.DeckSlotsPanel?.SetMaskAreaEnabled(EPhantomArenaDeckSlotType.Core, enabled: false);
					phantomArenaDeckBuilderTabView.DeckSlotsPanel?.SetMaskAreaEnabled(EPhantomArenaDeckSlotType.Normal, enabled: false);
					phantomArenaDeckBuilderTabView.UpdateLibraryCardDataList();
					phantomArenaDeckBuilderTabView.SelectElementTabByIndex(0);
					phantomArenaDeckBuilderTabView.UpdateAllPageCardDataList();
					phantomArenaDeckBuilderTabView.UpdateCurPageCardDataList();
					phantomArenaDeckBuilderTabView.RefreshPageText();
					UniTask val2 = phantomArenaDeckBuilderTabView.RefreshCardLayoutAsync(playGridAnim: false);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeShowAsyncImplement_003Ed__31>(ref val, ref this);
						return;
					}
					goto IL_01ba;
				}
				Log.Instance.Error((ELogModule)269, (ELogAuthor)44, "当前编辑卡组不存在", default(ReadOnlySpan<(string, object)>));
				goto end_IL_000e;
				IL_01ba:
				val.GetResult();
				phantomArenaDeckBuilderTabView.RefreshDeckSlotsPanel();
				phantomArenaDeckBuilderTabView.RefreshElementTab();
				phantomArenaDeckBuilderTabView.RefreshFullTip();
				phantomArenaDeckBuilderTabView.RefreshCardFilterEntrance();
				phantomArenaDeckBuilderTabView.RefreshSlotSortEntrance();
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
	private struct _003COnBeforeStartAsync_003Ed__28 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomArenaDeckBuilderTabView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0187: Unknown result type (might be due to invalid IL or missing references)
			//IL_018c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0193: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0104: Unknown result type (might be due to invalid IL or missing references)
			//IL_0109: Unknown result type (might be due to invalid IL or missing references)
			//IL_0125: Unknown result type (might be due to invalid IL or missing references)
			//IL_012a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0145: Unknown result type (might be due to invalid IL or missing references)
			//IL_014a: Unknown result type (might be due to invalid IL or missing references)
			//IL_014f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0154: Unknown result type (might be due to invalid IL or missing references)
			//IL_0157: Unknown result type (might be due to invalid IL or missing references)
			//IL_015c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0170: Unknown result type (might be due to invalid IL or missing references)
			//IL_0171: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomArenaDeckBuilderTabView phantomArenaDeckBuilderTabView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					phantomArenaDeckBuilderTabView.CurSelectedElementTabIndex = 0;
					phantomArenaDeckBuilderTabView.IncludeLockedCard = false;
					phantomArenaDeckBuilderTabView.TabDataList = phantomArenaDeckBuilderTabView.CreateElementTabItemDataList();
					UUILoopScrollViewComponent? loopScrollViewComponent = phantomArenaDeckBuilderTabView.GetLoopScrollViewComponent(0);
					AActor owner = ((UActorComponent)phantomArenaDeckBuilderTabView.GetItem(1)).GetOwner();
					phantomArenaDeckBuilderTabView.ElementTabScrollView = new LoopScrollView<DeckBuilderElementTabItem, ICardTabItemData>(loopScrollViewComponent, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null), phantomArenaDeckBuilderTabView.CreateElementTabItem);
					phantomArenaDeckBuilderTabView.CardLayout = new GenericLayout<DeckBuilderCardItem, DeckBuilderCardItemData>(phantomArenaDeckBuilderTabView.GetLayoutBase(2), phantomArenaDeckBuilderTabView.CreateCardItem, null, isRefreshAsync: true, isGridShowWhenCreate: false);
					phantomArenaDeckBuilderTabView.CardFilterEntrance = new DeckBuilderSortFilterEntrance(isFilterOrSort: true);
					phantomArenaDeckBuilderTabView.SlotSortEntrance = new DeckBuilderSortFilterEntrance(isFilterOrSort: false);
					phantomArenaDeckBuilderTabView.DeckSlotsPanel = new DeckBuilderDeckSlotsPanel();
					phantomArenaDeckBuilderTabView.CardDetailTip = new DeckBuilderCardDetailTip();
					UniTask val = UniTask.WhenAll(new UniTask[5]
					{
						phantomArenaDeckBuilderTabView.ElementTabScrollView.RefreshByDataAsync(phantomArenaDeckBuilderTabView.TabDataList),
						phantomArenaDeckBuilderTabView.CardFilterEntrance.CreateThenShowByActorAsync(((UActorComponent)phantomArenaDeckBuilderTabView.GetItem(4)).GetOwner()),
						phantomArenaDeckBuilderTabView.SlotSortEntrance.CreateThenShowByActorAsync(((UActorComponent)phantomArenaDeckBuilderTabView.GetItem(9)).GetOwner()),
						phantomArenaDeckBuilderTabView.DeckSlotsPanel.CreateThenShowByActorAsync(((UActorComponent)phantomArenaDeckBuilderTabView.GetItem(12)).GetOwner()),
						phantomArenaDeckBuilderTabView.CardDetailTip.CreateByResourceIdAsync("NewPnlCardTips", phantomArenaDeckBuilderTabView.GetItem(19))
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__28>(ref val2, ref this);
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
				phantomArenaDeckBuilderTabView.CardFilterEntrance.OnResultCallBack = phantomArenaDeckBuilderTabView.OnCostFilterResult;
				phantomArenaDeckBuilderTabView.SlotSortEntrance.OnResultCallBack = phantomArenaDeckBuilderTabView.OnSlotSortResult;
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
	private struct _003COnPlayingShowSequenceAsync_003Ed__32 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomArenaDeckBuilderTabView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomArenaDeckBuilderTabView phantomArenaDeckBuilderTabView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num != 0)
				{
					phantomArenaDeckBuilderTabView.CardLayout?.PlayGridAnim();
					val = UniTask.CompletedTask.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnPlayingShowSequenceAsync_003Ed__32>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnPlayingStartSequenceAsync_003Ed__33 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomArenaDeckBuilderTabView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomArenaDeckBuilderTabView phantomArenaDeckBuilderTabView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num != 0)
				{
					phantomArenaDeckBuilderTabView.CardLayout?.PlayGridAnim();
					val = UniTask.CompletedTask.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnPlayingStartSequenceAsync_003Ed__33>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRefreshCardLayoutAsync_003Ed__42 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomArenaDeckBuilderTabView _003C_003E4__this;

		public bool playGridAnim;

		private bool _003CisCardEmpty_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomArenaDeckBuilderTabView phantomArenaDeckBuilderTabView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					_003CisCardEmpty_003E5__2 = phantomArenaDeckBuilderTabView.CurPageCardDataList.Count == 0;
					UniTask val = phantomArenaDeckBuilderTabView.CardLayout.RefreshByDataAsync(phantomArenaDeckBuilderTabView.CurPageCardDataList, playGridAnim);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshCardLayoutAsync_003Ed__42>(ref val2, ref this);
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
				UUIItem? item = phantomArenaDeckBuilderTabView.GetItem(5);
				if (item != null)
				{
					item.SetUIActive(_003CisCardEmpty_003E5__2);
				}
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

	protected Dictionary<int, DeckBuilderCardItemData> LibraryCardDataMap = new Dictionary<int, DeckBuilderCardItemData>();

	protected List<DeckBuilderCardItemData> LibraryCardDataList = new List<DeckBuilderCardItemData>();

	protected List<DeckBuilderCardItemData> AllPageCardDataList = new List<DeckBuilderCardItemData>();

	protected List<DeckBuilderCardItemData> CurPageCardDataList = new List<DeckBuilderCardItemData>();

	protected int CurSelectedCardIndex = -1;

	protected int CurPage;

	protected int MinPage;

	protected int MaxPage;

	protected readonly int MaxCardCountPerPage = 8;

	protected List<ICardTabItemData> TabDataList = new List<ICardTabItemData>();

	protected int CurSelectedElementTabIndex = -1;

	protected int CurCostFilter = 1;

	protected bool IncludeLockedCard;

	protected int CurSlotSortType = 1;

	protected bool IsAscending = true;

	protected DeckInfo DeckInfo;

	private LoopScrollView<DeckBuilderElementTabItem, ICardTabItemData> ElementTabScrollView;

	protected GenericLayout<DeckBuilderCardItem, DeckBuilderCardItemData> CardLayout;

	protected PhantomArenaMainViewSwitchItem ShowLockedSwitchItem;

	protected DeckBuilderSortFilterEntrance SlotSortEntrance;

	protected DeckBuilderSortFilterEntrance CardFilterEntrance;

	protected DeckBuilderDeckSlotsPanel DeckSlotsPanel;

	private DeckBuilderCardDetailTip CardDetailTip;

	public new IPhantomArenaDeckBuilderTabViewModel ViewModel
	{
		get
		{
			return base.ViewModel as IPhantomArenaDeckBuilderTabViewModel;
		}
		set
		{
			base.ViewModel = value;
		}
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUILoopScrollViewComponent)),
			(1, typeof(UUIItem)),
			(2, typeof(UUILayoutBase)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIText)),
			(7, typeof(UUIButtonComponent)),
			(8, typeof(UUIButtonComponent)),
			(9, typeof(UUIItem)),
			(10, typeof(UUIButtonComponent)),
			(11, typeof(UUIButtonComponent)),
			(12, typeof(UUIItem)),
			(13, typeof(UUIButtonComponent)),
			(14, typeof(UUIButtonComponent)),
			(15, typeof(UUIText)),
			(16, typeof(UUIItem)),
			(17, typeof(UUIItem)),
			(18, typeof(UUISprite)),
			(19, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(7, new Action(OnPrePageBtnClick)),
			(8, new Action(OnNextPageBtnClick)),
			(10, new Action(OnQuicklyBuildBtnClick)),
			(11, new Action(OnSaveBtnClick)),
			(13, new Action(OnChangeNameBtnClick)),
			(14, new Action(OnDeckDeleteBtnClick))
		};
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__28))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__28 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__28>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.OnPhantomArenaCardUnlock, (Delegate)new Action<int>(OnPhantomArenaCardUnlock));
		EventSystem.Instance.Add(EEventName.OnPhantomArenaCardOutlookUnlock, (Delegate)new Action<int>(OnPhantomArenaCardOutlookUnlock));
		EventSystem.Instance.Add(EEventName.GamepadTriggerCardInfo, (Delegate)new Action<UUIItem>(OnGamepadTriggerCardInfo));
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnPhantomArenaCardUnlock, (Delegate)new Action<int>(OnPhantomArenaCardUnlock));
		EventSystem.Instance.Remove(EEventName.OnPhantomArenaCardOutlookUnlock, (Delegate)new Action<int>(OnPhantomArenaCardOutlookUnlock));
		EventSystem.Instance.Remove(EEventName.GamepadTriggerCardInfo, (Delegate)new Action<UUIItem>(OnGamepadTriggerCardInfo));
	}

	[AsyncStateMachine(typeof(_003COnBeforeShowAsyncImplement_003Ed__31))]
	protected override UniTask OnBeforeShowAsyncImplement()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeShowAsyncImplement_003Ed__31 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeShowAsyncImplement_003Ed__31>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003COnPlayingShowSequenceAsync_003Ed__32))]
	protected override UniTask OnPlayingShowSequenceAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnPlayingShowSequenceAsync_003Ed__32 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnPlayingShowSequenceAsync_003Ed__32>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003COnPlayingStartSequenceAsync_003Ed__33))]
	protected override UniTask OnPlayingStartSequenceAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnPlayingStartSequenceAsync_003Ed__33 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnPlayingStartSequenceAsync_003Ed__33>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeHide()
	{
		ResetMainViewOverrideCloseFunc();
		ShowLockedSwitchItem?.SetActive(visibility: false);
		ShowLockedSwitchItem?.SetOnStateChangedCallback(null);
	}

	private List<ICardTabItemData> CreateElementTabItemDataList()
	{
		List<ECardTabType> list = new List<ECardTabType>
		{
			ECardTabType.All,
			ECardTabType.Ice,
			ECardTabType.Fire,
			ECardTabType.Thunder,
			ECardTabType.Wind,
			ECardTabType.Light,
			ECardTabType.Dark
		};
		List<ICardTabItemData> list2 = new List<ICardTabItemData>();
		foreach (ECardTabType item2 in list)
		{
			ICardTabItemData item = CreateElementTabItemData(item2);
			list2.Add(item);
		}
		return list2;
	}

	private ICardTabItemData CreateElementTabItemData(ECardTabType tabType)
	{
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		if (tabType == ECardTabType.All)
		{
			return new CardTabItemData
			{
				TabType = ECardTabType.All,
				ElementConfigId = null,
				TabTexturePath = "/Game/Aki/UI/UIResources/Common/Image/IconElementRound/T_IconElementAll.T_IconElementAll",
				TabElementColor = "FFFFFFFF",
				ShowRedDot = false,
				IsDisable = false,
				IsArrivedMax = false
			};
		}
		ECardElement eCardElement = PhantomArenaDefine.cardTabTypeToElementConfigId[tabType];
		PhantomBattleCardElement phantomBattleElementConfig = PhantomArenaConfig.Instance.GetPhantomBattleElementConfig((int)eCardElement);
		return new CardTabItemData
		{
			TabType = tabType,
			ElementConfigId = eCardElement,
			TabTexturePath = phantomBattleElementConfig.TabIcon,
			TabElementColor = phantomBattleElementConfig.TabElementColor,
			ShowRedDot = false,
			IsDisable = false,
			IsArrivedMax = false
		};
	}

	private void UpdateLibraryCardDataList()
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		LibraryCardDataList.Clear();
		LibraryCardDataMap.Clear();
		foreach (PhantomBattleCard item in PhantomArenaConfig.Instance.GetPhantomBattleCardByActivityId(ActivityId))
		{
			PhantomBattleCard current = item;
			if (!current.IsNpcCard)
			{
				int id = current.Id;
				int element = current.Element;
				Dictionary<int, int> dictionary = current.InitAttack();
				int cardGroupNum = current.CardGroupNum;
				int leftCount = cardGroupNum - DeckInfo.GetCardCount(id);
				DeckBuilderCardItemData deckBuilderCardItemData = new DeckBuilderCardItemData
				{
					CardId = id,
					CardFaceTexturePath = current.CardFaceTexture,
					Cost = current.Cost,
					Element = element,
					Attack = (dictionary.ContainsKey(0) ? dictionary[0] : 0),
					Life = (dictionary.ContainsKey(1) ? dictionary[1] : 0),
					IsLocked = !PhantomArenaModel.Instance.IsCardUnlock(id),
					LeftCount = leftCount,
					MaxCount = cardGroupNum,
					AddCardToDeck = AddCardToDeck,
					DeckInfo = DeckInfo,
					OpenCardInfoView = OpenCardInfoView,
					CardSpineData = PhantomArenaModel.Instance.CreateCardSpineData(id),
					OutlookUnlocked = PhantomArenaModel.Instance.IsCardOutlookUnlock(id),
					CardFaceType = PhantomArenaModel.Instance.GetCardFaceType(id),
					Disabled = false,
					IsAllInDeck = false,
					CardType = (ECardType)current.Type
				};
				UpdateStateContextInCardData(deckBuilderCardItemData);
				LibraryCardDataList.Add(deckBuilderCardItemData);
				LibraryCardDataMap[id] = deckBuilderCardItemData;
			}
		}
		LibraryCardDataList.Sort((DeckBuilderCardItemData a, DeckBuilderCardItemData b) => PhantomArenaDefine.deckBuilderCardItemDataSortFunc(a, b));
	}

	private void UpdateAllPageCardDataList()
	{
		CardFilterContext filterContext = new CardFilterContext
		{
			CostFilter = (ECardCostFilter)CurCostFilter,
			ElementFilter = TabDataList[CurSelectedElementTabIndex].TabType,
			IncludeLocked = IncludeLockedCard
		};
		AllPageCardDataList = PhantomArenaModel.Instance.FilterCardList(LibraryCardDataList, filterContext);
		int maxPage = (int)Math.Ceiling((double)AllPageCardDataList.Count / (double)MaxCardCountPerPage);
		MaxPage = maxPage;
		MinPage = Math.Min(MaxPage, 1);
		CurPage = MinPage;
	}

	private void UpdateCurPageCardDataList()
	{
		int num = (CurPage - 1) * MaxCardCountPerPage;
		int num2 = CurPage * MaxCardCountPerPage;
		List<DeckBuilderCardItemData> list = new List<DeckBuilderCardItemData>();
		for (int i = num; i < num2 && i < AllPageCardDataList.Count; i++)
		{
			list.Add(AllPageCardDataList[i]);
		}
		CurPageCardDataList = list;
	}

	private void RefreshPageText()
	{
		UUIText? text = GetText(6);
		if (text != null)
		{
			text.SetText($"{CurPage}/{MaxPage}", true);
		}
	}

	private void RefreshCardLayout()
	{
		bool uIActive = CurPageCardDataList.Count == 0;
		CardLayout?.RefreshByData(CurPageCardDataList, null, playGridAnim: true);
		UUIItem? item = GetItem(5);
		if (item != null)
		{
			item.SetUIActive(uIActive);
		}
	}

	[AsyncStateMachine(typeof(_003CRefreshCardLayoutAsync_003Ed__42))]
	private UniTask RefreshCardLayoutAsync(bool playGridAnim)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshCardLayoutAsync_003Ed__42 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.playGridAnim = playGridAnim;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshCardLayoutAsync_003Ed__42>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void RefreshAllCardLeftCount()
	{
		foreach (DeckBuilderCardItemData libraryCardData in LibraryCardDataList)
		{
			libraryCardData.LeftCount = libraryCardData.MaxCount - DeckInfo.GetCardCount(libraryCardData.CardId);
			CardLayout?.GetLayoutItemByKey(libraryCardData.CardId)?.RefreshLeftCount();
		}
	}

	private void UpdateStateContextInCardData(DeckBuilderCardItemData data)
	{
		data.IsAllInDeck = data.LeftCount == 0;
		AddCardContext context = new AddCardContext
		{
			CardId = data.CardId,
			Cost = data.Cost,
			Element = data.Element,
			MaxCount = data.MaxCount,
			AddCount = 1,
			CardType = data.CardType
		};
		data.Disabled = DeckInfo.CheckCanAddCard(context) != EAddCardResult.Success;
	}

	private void RefreshAllCardAvailable()
	{
		foreach (DeckBuilderCardItemData libraryCardData in LibraryCardDataList)
		{
			UpdateStateContextInCardData(libraryCardData);
			DeckBuilderCardItem deckBuilderCardItem = CardLayout?.GetLayoutItemByKey(libraryCardData.CardId);
			if (deckBuilderCardItem != null)
			{
				deckBuilderCardItem.RefreshAllInDeckComponent();
				deckBuilderCardItem.RefreshDisabledComponent();
			}
		}
	}

	private void RefreshDeckSlotsPanel(bool needRequestCheckCardSkillUnlock = true)
	{
		DeckBuilderDeckSlotsPanelData data = new DeckBuilderDeckSlotsPanelData
		{
			DeckInfo = DeckInfo,
			SlotLongPressStartTime = PhantomArenaConfig.Instance.GetSlotLongPressStartTime(ActivityId),
			SlotLongPressEndTime = PhantomArenaConfig.Instance.GetSlotLongPressEndTime(ActivityId),
			OnCoreSlotItemSortClick = OnCoreSlotItemClick,
			OnCoreSlotItemLongPress = OnSlotItemLongPress,
			CanCoreSlotItemToggleChange = CanCoreSlotItemToggleChange,
			OnNormalSlotItemSortClick = OnNormalSlotItemClick,
			OnNormalSlotItemLongPress = OnSlotItemLongPress,
			CanNormalSlotItemToggleChange = CanNormalSlotItemToggleChange,
			CanFieldSlotItemToggleChange = CanFieldSlotItemToggleChange,
			OnSlotItemLongPressEnd = OnSlotItemLongPressEnd,
			OnSlotCardPointEnterCallback = OnSlotCardPointEnterCallback,
			OnSlotCardPointExitCallback = OnSlotCardPointExitCallback,
			SortContext = new CardSlotSortContext
			{
				SortType = (ECardSlotSortType)CurSlotSortType,
				IsAscending = IsAscending
			},
			ShowLocked = false,
			ShowOutlook = true,
			IsNeedFieldCard = false,
			IsNeedRequestCheckCardSkillUnlock = needRequestCheckCardSkillUnlock
		};
		DeckSlotsPanel?.RefreshByData(data);
	}

	public void RefreshElementTab()
	{
		List<ECardElement> elementList = DeckInfo.GetElementList();
		foreach (ICardTabItemData tabData in TabDataList)
		{
			if (tabData.TabType == ECardTabType.All)
			{
				tabData.IsArrivedMax = DeckInfo.IsDeckFull();
				continue;
			}
			ECardElement tabElement = PhantomArenaDefine.cardTabTypeToElementConfigId[tabData.TabType];
			bool flag = DeckInfo.CheckCanAddElement(tabElement);
			tabData.IsDisable = !flag;
			tabData.ShowRedDot = elementList.FindIndex((ECardElement element) => element == tabElement) != -1;
		}
		ElementTabScrollView?.RefreshAllGridProxies();
	}

	public void RefreshFullTip()
	{
		ECardTabType tabType = TabDataList[CurSelectedElementTabIndex].TabType;
		ECardElement? eCardElement = (PhantomArenaDefine.cardTabTypeToElementConfigId.ContainsKey(tabType) ? new ECardElement?(PhantomArenaDefine.cardTabTypeToElementConfigId[tabType]) : ((ECardElement?)null));
		bool flag = DeckInfo.IsDeckFull();
		bool flag2 = eCardElement.HasValue && !DeckInfo.CheckCanAddElement(eCardElement.Value);
		UUIItem? item = GetItem(16);
		if (item != null)
		{
			item.SetUIActive(flag | flag2);
		}
		string textStringId = (flag2 ? "PrefabTextItem_3954833905_Text" : "PrefabTextItem_3799404500_Text");
		LguiUtil.Instance.SetLocalTextNew(GetText(15), textStringId);
	}

	private void OpenCardInfoView(int cardId)
	{
		DeckBuilderCardInfoViewData param = new DeckBuilderCardInfoViewData
		{
			CurCardId = cardId,
			CardList = AllPageCardDataList.ToArray(),
			DeckInfo = DeckInfo,
			AddCardToDeck = AddCardToDeck,
			RemoveCardFromDeck = RemoveCardSlotByCardId,
			CurCardIndex = AllPageCardDataList.FindIndex((DeckBuilderCardItemData data) => data.CardId == cardId),
			CurrencyId = PhantomArenaModel.Instance.GetDustItemId(ActivityId),
			SelectedTabIndex = 0,
			NeedOutlookTab = true
		};
		UiManager.Instance.OpenView(EUiViewName.DeckBuilderCardInfoView, param);
	}

	protected void AddCardToDeck(int cardId, int addCount = 1)
	{
		if (DeckInfo == null)
		{
			return;
		}
		DeckBuilderCardItemData deckBuilderCardItemData = AllPageCardDataList.Find((DeckBuilderCardItemData cardData) => cardData.CardId == cardId);
		if (deckBuilderCardItemData == null)
		{
			return;
		}
		if (deckBuilderCardItemData.IsLocked)
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("PhantomBattle_1071");
			return;
		}
		int cardCount = DeckInfo.GetCardCount(deckBuilderCardItemData.CardId);
		AddCardContext context = new AddCardContext
		{
			CardId = deckBuilderCardItemData.CardId,
			Cost = deckBuilderCardItemData.Cost,
			Element = deckBuilderCardItemData.Element,
			MaxCount = deckBuilderCardItemData.MaxCount,
			AddCount = addCount,
			CardType = deckBuilderCardItemData.CardType
		};
		EAddCardResult eAddCardResult = DeckInfo.AddCard(context);
		if (eAddCardResult == EAddCardResult.Success)
		{
			PhantomArenaController.Instance.RequestCheckCardSkillUnlock(DeckInfo, RefreshFieldCardEffectUnlock);
			DeckBuilderCardItemData deckBuilderCardItemData2 = LibraryCardDataMap[deckBuilderCardItemData.CardId];
			int cardCount2 = DeckInfo.GetCardCount(deckBuilderCardItemData.CardId);
			deckBuilderCardItemData2.LeftCount = deckBuilderCardItemData2.MaxCount - cardCount2;
			CardLayout?.GetLayoutItemByKey(deckBuilderCardItemData2.CardId)?.RefreshLeftCount();
			int? needPlayAddAnimCard = ((cardCount == 0) ? new int?(deckBuilderCardItemData.CardId) : ((int?)null));
			if (deckBuilderCardItemData2.Cost == PhantomArenaConfig.Instance.GetPhantomArenaCardCoreCost())
			{
				DeckSlotsPanel?.RefreshCoreCardSlot(needPlayAddAnimCard);
				DeckSlotsPanel?.SwitchMaskState(EPhantomArenaDeckSlotType.Core);
			}
			else
			{
				DeckSlotsPanel?.RefreshNormalCardSlot(needPlayAddAnimCard, keepContentPosition: true, deckBuilderCardItemData.CardId);
				DeckSlotsPanel?.SwitchMaskState(EPhantomArenaDeckSlotType.Normal);
			}
			DeckSlotsPanel?.RefreshCardSlotElements();
			RefreshAllCardAvailable();
			RefreshElementTab();
			RefreshFullTip();
		}
		else
		{
			string text = (PhantomArenaDefine.addCardFailedResultToTipTextId.ContainsKey(eAddCardResult) ? PhantomArenaDefine.addCardFailedResultToTipTextId[eAddCardResult] : null);
			if (text != null)
			{
				ScrollingTipsController.Instance.ShowTipsByTextId(text);
			}
		}
	}

	protected void RemoveCardSlotByCardId(int cardId, int removeCount = 1)
	{
		if (DeckInfo == null)
		{
			return;
		}
		RemoveCardContext context = new RemoveCardContext
		{
			CardId = cardId,
			RemoveCount = removeCount
		};
		if (DeckInfo.RemoveCard(context))
		{
			PhantomArenaController.Instance.RequestCheckCardSkillUnlock(DeckInfo, RefreshFieldCardEffectUnlock);
			DeckBuilderCardItemData deckBuilderCardItemData = LibraryCardDataMap[cardId];
			int cardCount = DeckInfo.GetCardCount(cardId);
			deckBuilderCardItemData.LeftCount = deckBuilderCardItemData.MaxCount - cardCount;
			CardLayout?.GetLayoutItemByKey(deckBuilderCardItemData.CardId)?.RefreshLeftCount();
			if (deckBuilderCardItemData.Cost == PhantomArenaConfig.Instance.GetPhantomArenaCardCoreCost())
			{
				DeckSlotsPanel?.RefreshCoreCardSlot();
			}
			else if (deckBuilderCardItemData.CardType == ECardType.Field)
			{
				DeckSlotsPanel?.RefreshFieldCardSlot();
			}
			else
			{
				DeckSlotsPanel?.RefreshNormalCardSlot(null, keepContentPosition: true);
			}
			DeckSlotsPanel?.RefreshCardSlotElements();
			RefreshElementTab();
			RefreshAllCardAvailable();
			RefreshFullTip();
		}
		else
		{
			Log.Instance.Error((ELogModule)269, (ELogAuthor)44, "移除卡牌异常", default(ReadOnlySpan<(string, object)>));
		}
	}

	protected void RemoveCardSlotByElements(HashSet<ECardElement> elements)
	{
		if (DeckInfo != null)
		{
			if (DeckInfo.RemoveCardByElements(elements))
			{
				RefreshAllCardLeftCount();
				RefreshAllCardAvailable();
				DeckSlotsPanel?.RefreshCardSlot();
				DeckSlotsPanel?.RefreshCardSlotElements();
				RefreshElementTab();
				RefreshFullTip();
			}
			else
			{
				Log.Instance.Error((ELogModule)269, (ELogAuthor)44, "移除卡牌异常", default(ReadOnlySpan<(string, object)>));
			}
		}
	}

	protected void RemoveAllCardSlot()
	{
		if (DeckInfo != null)
		{
			if (DeckInfo.RemoveAllCard())
			{
				RefreshAllCardLeftCount();
				RefreshAllCardAvailable();
				DeckSlotsPanel?.RefreshCardSlot();
				DeckSlotsPanel?.RefreshCardSlotElements();
				RefreshElementTab();
				RefreshFullTip();
			}
			else
			{
				Log.Instance.Error((ELogModule)269, (ELogAuthor)44, "移除卡牌异常", default(ReadOnlySpan<(string, object)>));
			}
		}
	}

	private void OnElementTabSelect(int gridIndex)
	{
		SelectElementTabByIndex(gridIndex);
		UpdateAllPageCardDataList();
		UpdateCurPageCardDataList();
		RefreshPageText();
		RefreshCardLayout();
		RefreshFullTip();
	}

	private void RefreshFieldCardEffectUnlock(PhantomBattleCheckCardSkillUnlockResponse info)
	{
		DeckSlotsPanel?.RefreshFieldCardEffectUnlock(info);
	}

	private void SelectElementTabByIndex(int tabIndex)
	{
		CurSelectedElementTabIndex = tabIndex;
		ElementTabScrollView?.SelectGridProxy(tabIndex);
	}

	private DeckBuilderElementTabItem CreateElementTabItem()
	{
		return new DeckBuilderElementTabItem
		{
			OnToggleSelect = OnElementTabSelect
		};
	}

	private DeckBuilderCardItem CreateCardItem()
	{
		return new DeckBuilderCardItem
		{
			IsNewPhantomArenaActivity = PhantomArenaModel.Instance.IsNewPhantomArenaActivity(ActivityId)
		};
	}

	private void OnNormalSlotItemClick(DeckBuilderCardSlotItem item)
	{
		DeckCardSlotInfo data = item.GetData();
		if (data != null)
		{
			RemoveCardSlotByCardId(data.CardId);
		}
	}

	private void OnSlotItemLongPressComplete(DeckBuilderCardSlotItem item)
	{
		DeckCardSlotInfo data = item.GetData();
		if (data != null)
		{
			DeckBuilderCardInfoViewData param = new DeckBuilderCardInfoViewData
			{
				CurCardId = data.CardId,
				DeckInfo = DeckInfo,
				AddCardToDeck = AddCardToDeck,
				RemoveCardFromDeck = RemoveCardSlotByCardId,
				CurrencyId = PhantomArenaModel.Instance.GetDustItemId(ActivityId),
				NeedOutlookTab = true
			};
			UiManager.Instance.OpenView(EUiViewName.DeckBuilderCardInfoView, param);
		}
	}

	private void OnSlotItemLongPress(DeckBuilderCardSlotItem item, float progress)
	{
		if (progress == -1f)
		{
			OnSlotItemLongPressComplete(item);
			return;
		}
		UUIItem item2 = GetItem(17);
		if (item2 != null && !item2.bIsUIActive)
		{
			RefreshLongPressItemPosition();
			item2.SetUIActive(true);
		}
		UUISprite? sprite = GetSprite(18);
		if (sprite != null)
		{
			sprite.SetFillAmount(progress);
		}
		if (progress >= 1f)
		{
			OnSlotItemLongPressComplete(item);
		}
	}

	private void RefreshLongPressItemPosition()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		Nullable pointerEventDataPosition = LguiEventSystemManager.Instance.GetPointerEventDataPosition(0);
		Vector2D val = Vector2D.Create((double)pointerEventDataPosition.Value.X, (double)pointerEventDataPosition.Value.Y);
		ULGUICanvasScaler canvasScaler = UiLayer.Instance.UiRootItem.GetCanvasScaler();
		FVector2D val2 = val.ToUeVector2D(false);
		val.FromUeVector2D((IVector2D)(object)canvasScaler.ConvertPositionFromViewportToLGUICanvas(ref val2));
		float cardSlotItemLongPressOffsetX = PhantomArenaConfig.Instance.GetCardSlotItemLongPressOffsetX();
		float cardSlotItemLongPressOffsetY = PhantomArenaConfig.Instance.GetCardSlotItemLongPressOffsetY();
		float num = (float)val.X + cardSlotItemLongPressOffsetX;
		float num2 = (float)val.Y + cardSlotItemLongPressOffsetY;
		UUIItem? item = GetItem(17);
		if (item != null)
		{
			FVector val3 = new FVector(num, num2, 0f);
			item.SetLGUISpaceAbsolutePosition(ref val3);
		}
	}

	private void OnSlotItemLongPressEnd()
	{
		UUIItem? item = GetItem(17);
		if (item != null)
		{
			item.SetUIActive(false);
		}
	}

	private bool CanNormalSlotItemToggleChange(DeckBuilderCardSlotItem item)
	{
		return false;
	}

	private bool CanFieldSlotItemToggleChange(DeckBuilderCardSlotItem item)
	{
		return false;
	}

	private void OnCoreSlotItemClick(DeckBuilderCardSlotItem item)
	{
		DeckCardSlotInfo data = item.GetData();
		if (data != null)
		{
			RemoveCardSlotByCardId(data.CardId);
		}
	}

	private bool CanCoreSlotItemToggleChange(DeckBuilderCardSlotItem item)
	{
		return false;
	}

	private void OnPrePageBtnClick()
	{
		if (MaxPage != 0)
		{
			if (CurPage == MinPage)
			{
				CurPage = MaxPage;
			}
			else
			{
				CurPage--;
			}
			UpdateCurPageCardDataList();
			RefreshPageText();
			RefreshCardLayout();
		}
	}

	private void OnNextPageBtnClick()
	{
		if (MaxPage != 0)
		{
			if (CurPage == MaxPage)
			{
				CurPage = MinPage;
			}
			else
			{
				CurPage++;
			}
			UpdateCurPageCardDataList();
			RefreshPageText();
			RefreshCardLayout();
		}
	}

	private void OnDeckDeleteBtnClick()
	{
		if (DeckInfo == null || DeckInfo.GetTotalCardCount() == 0)
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("PhantomBattle_Delect_Empty");
			return;
		}
		HashSet<ECardElement> enabledElementSet = new HashSet<ECardElement>(DeckInfo.GetElementSetWithPhysical());
		DeckBuilderCardDeleteViewData param = new DeckBuilderCardDeleteViewData
		{
			EnabledElementSet = enabledElementSet,
			DeleteFunc = RemoveCardSlotByElements
		};
		UiManager.Instance.OpenView(EUiViewName.DeckBuilderCardDeleteView, param);
	}

	private void OnShowLockedToggleChange(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)state == 1)
		{
			IncludeLockedCard = true;
		}
		else
		{
			IncludeLockedCard = false;
		}
		UpdateAllPageCardDataList();
		UpdateCurPageCardDataList();
		RefreshPageText();
		RefreshCardLayout();
	}

	private void OnCostFilterResult(int configId, bool _)
	{
		CurCostFilter = configId;
		UpdateAllPageCardDataList();
		UpdateCurPageCardDataList();
		RefreshPageText();
		RefreshCardLayout();
	}

	private void OnSlotSortResult(int configId, bool isAscending)
	{
		CurSlotSortType = configId;
		IsAscending = isAscending;
		DeckSlotsPanel?.RefreshBySortContext(new CardSlotSortContext
		{
			SortType = (ECardSlotSortType)configId,
			IsAscending = isAscending
		});
	}

	private void RefreshCardFilterEntrance()
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<PhantomBattleCardFilter> allPhantomBattleCardFilter = PhantomArenaConfig.Instance.GetAllPhantomBattleCardFilter();
		List<IDeckBuilderSortFilterItemData> list = new List<IDeckBuilderSortFilterItemData>();
		foreach (PhantomBattleCardFilter item2 in allPhantomBattleCardFilter)
		{
			PhantomBattleCardFilter current = item2;
			DeckBuilderSortFilterItemData item = new DeckBuilderSortFilterItemData
			{
				ConfigId = current.Id,
				Name = current.Name
			};
			list.Add(item);
		}
		CardFilterEntrance?.UpdateDataList(list.ToArray());
		int gridIndex = ListExtensions.IndexOf<PhantomBattleCardFilter>(allPhantomBattleCardFilter, (Func<PhantomBattleCardFilter, bool>)((PhantomBattleCardFilter config) => config.Id == CurCostFilter));
		CardFilterEntrance?.SelectItemByIndex(gridIndex, bTriggerCallBack: false);
	}

	private void RefreshSlotSortEntrance()
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<PhantomBattleCardSlotSort> allPhantomBattleCardSlotSort = PhantomArenaConfig.Instance.GetAllPhantomBattleCardSlotSort();
		List<IDeckBuilderSortFilterItemData> list = new List<IDeckBuilderSortFilterItemData>();
		foreach (PhantomBattleCardSlotSort item2 in allPhantomBattleCardSlotSort)
		{
			PhantomBattleCardSlotSort current = item2;
			DeckBuilderSortFilterItemData item = new DeckBuilderSortFilterItemData
			{
				ConfigId = current.Id,
				Name = current.Name
			};
			list.Add(item);
		}
		SlotSortEntrance?.UpdateDataList(list.ToArray());
		int gridIndex = ListExtensions.IndexOf<PhantomBattleCardSlotSort>(allPhantomBattleCardSlotSort, (Func<PhantomBattleCardSlotSort, bool>)((PhantomBattleCardSlotSort config) => config.Id == CurSlotSortType));
		SlotSortEntrance?.SelectItemByIndex(gridIndex, bTriggerCallBack: false);
		SlotSortEntrance?.ChangeSortAscending(IsAscending, bRefreshToggle: true, bTriggerCallBack: false);
	}

	private void OnPhantomArenaCardUnlock(int cardId)
	{
		if (LibraryCardDataMap.TryGetValue(cardId, out DeckBuilderCardItemData value))
		{
			value.IsLocked = false;
			UpdateStateContextInCardData(value);
			CardLayout?.GetLayoutItemByKey(cardId)?.Refresh(value);
		}
	}

	private void OnPhantomArenaCardOutlookUnlock(int cardId)
	{
		if (LibraryCardDataMap.TryGetValue(cardId, out DeckBuilderCardItemData value))
		{
			value.OutlookUnlocked = true;
			UpdateStateContextInCardData(value);
			CardLayout?.GetLayoutItemByKey(cardId)?.Refresh(value);
			DeckSlotsPanel?.RefreshOutlookByCardId(cardId);
		}
	}

	private void OnGamepadTriggerCardInfo(UUIItem uiItem)
	{
		DeckSlotsPanel?.GamepadTriggerDeckBuilderCardInfoView(uiItem);
	}

	private void OnSaveBtnClick()
	{
		if (DeckInfo != null)
		{
			SaveDeckInternal();
		}
	}

	private void SaveDeckInternal()
	{
		if (DeckInfo == null)
		{
			return;
		}
		if (DeckInfo.GetDeckServerId() < 0)
		{
			PhantomArenaController.Instance.CardGroupAddRequest(DeckInfo.GetName(), DeckInfo.CoverToCardIdList().ToArray(), ActivityId, (int _) =>
			{
				ViewModel?.UpdateEditableDeckList();
				if (DeckInfo != null)
				{
					ViewModel?.ReportDeckCreate(DeckInfo);
				}
				CloseMe();
			});
			return;
		}
		int deckServerId = DeckInfo.GetDeckServerId();
		List<int> list = DeckInfo.CoverToCardIdList();
		PhantomArenaController.Instance.CardGroupUpdateRequest(deckServerId, list.ToArray(), ActivityId, (int _) =>
		{
			ViewModel?.UpdateEditableDeckList();
			if (DeckInfo != null)
			{
				ViewModel?.ReportDeckCover(DeckInfo);
			}
			CloseMe();
		});
	}

	private void OnCloseBtnClick()
	{
		if (ViewModel != null)
		{
			if (ViewModel?.CheckCurEditDeckHasChange() == true)
			{
				ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.PhantomArenaExitDeckBuilderViewConfirm);
				confirmBoxDataNew.FunctionMap[1] = CloseMe;
				confirmBoxDataNew.FunctionMap[2] = OnSaveBtnClick;
				confirmBoxDataNew.IsEscViewTriggerCallBack = false;
				bool isNew = PhantomArenaModel.Instance.IsNewPhantomArenaActivity(ActivityId);
				PhantomArenaController.Instance.OpenPhantomArenaConfirmBoxView(confirmBoxDataNew, isNew);
			}
			else
			{
				CloseMe();
			}
		}
	}

	private void SetMainViewOverrideCloseFunc()
	{
		if (ViewModel != null)
		{
			ViewModel.SetOverrideCloseFunc(OnCloseBtnClick);
		}
	}

	private void ResetMainViewOverrideCloseFunc()
	{
		if (ViewModel != null)
		{
			ViewModel.ResetOverrideCloseFunc();
		}
	}

	private void OnChangeNameBtnClick()
	{
		string bottomText = StringUtils.Format(ConfigMultiTextLang.GetLocalTextNew("PhantomBattle_1077", (string)null), Array.Empty<string>());
		CommonInputViewController.Instance.OpenSetPhantomArenaDeckName(bottomText, inputCallBack, DeckInfo?.GetName() ?? "");
		[AsyncStateMachine(typeof(_003C_003COnChangeNameBtnClick_003Eg__inputCallBack_007C84_0_003Ed))]
		UniTask<ErrorCode> inputCallBack(string input)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			_003C_003COnChangeNameBtnClick_003Eg__inputCallBack_007C84_0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<ErrorCode>.Create();
			obj._003C_003E4__this = this;
			obj.input = input;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003COnChangeNameBtnClick_003Eg__inputCallBack_007C84_0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}
	}

	private void OnSlotCardPointEnterCallback(int cardId)
	{
		if (CardDetailTip != null)
		{
			CardDetailTip.IsMouseInSlotItem = true;
			CardDetailTip.RefreshCard(cardId);
			CardDetailTip.SetUiActive(visibility: true);
		}
	}

	private void OnSlotCardPointExitCallback()
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Expected Obj, but got Unknown
		if (CardDetailTip == null)
		{
			return;
		}
		CardDetailTip.IsMouseInSlotItem = false;
		TimerSystem.GameplayTimeInstance.Delay((TTimerAction)((float _) =>
		{
			if (CardDetailTip != null)
			{
				CardDetailTip.AddTimer();
			}
		}), 500f, (Stat)null, (string)null, true, 1f);
	}

	private void OnQuicklyBuildBtnClick()
	{
		DeckBuilderQuicklyBuildViewData param = new DeckBuilderQuicklyBuildViewData
		{
			ActivityId = ActivityId,
			ConfirmCallback = (DeckInfo deckInfo) =>
			{
				bool flag = false;
				foreach (DeckCardSlotInfo cardSlot in deckInfo.GetCardSlotList())
				{
					if (!PhantomArenaModel.Instance.IsCardUnlock(cardSlot.CardId))
					{
						flag = true;
						break;
					}
				}
				if (flag)
				{
					ScrollingTipsController.Instance.ShowTipsByTextId("PhantomBattle_1080");
				}
				ReplaceDeck(deckInfo);
				ViewModel?.RecordQuicklyBuildClick(deckInfo.GetDeckConfigId());
			}
		};
		UiManager.Instance.OpenView(EUiViewName.DeckBuilderQuicklyBuildView, param);
	}

	private void ReplaceDeck(DeckInfo newDeckInfo)
	{
		DeckInfo?.RemoveAllCard();
		foreach (DeckCardSlotInfo cardSlot in newDeckInfo.GetCardSlotList())
		{
			if (PhantomArenaModel.Instance.IsCardUnlock(cardSlot.CardId))
			{
				AddCardContext context = new AddCardContext
				{
					CardId = cardSlot.CardId,
					Cost = cardSlot.Cost,
					Element = cardSlot.Element,
					MaxCount = cardSlot.Count,
					AddCount = cardSlot.Count,
					CardType = cardSlot.CardType
				};
				DeckInfo?.AddCard(context);
			}
		}
		if (DeckInfo != null)
		{
			PhantomArenaController.Instance.RequestCheckCardSkillUnlock(DeckInfo, RefreshFieldCardEffectUnlock);
		}
		RefreshAllCardLeftCount();
		RefreshAllCardAvailable();
		RefreshDeckSlotsPanel(needRequestCheckCardSkillUnlock: false);
		RefreshElementTab();
		RefreshFullTip();
	}

	protected override void OnBeforeDestroy()
	{
		ViewModel?.EndEditDeck();
	}

	public override UUIItem[] GetGuideUiItemAndUiItemForShowEx(string[] configParams)
	{
		if (configParams == null || configParams.Length == 0)
		{
			return null;
		}
		switch (configParams[0])
		{
		case "Card":
		{
			int index2 = int.Parse(configParams[1]);
			UUIItem val = CardLayout?.GetLayoutItemByIndex(index2)?.GetRootItem();
			if (val == null)
			{
				return null;
			}
			return new UUIItem[2] { val, val };
		}
		case "CardDetail":
		case "New:CardDetail":
		{
			int index = int.Parse(configParams[1]);
			return CardLayout?.GetLayoutItemByIndex(index)?.GetGuideUiItemAndUiItemForShowEx(configParams);
		}
		case "CardInGroup":
			return DeckSlotsPanel?.GetGuideUiItemAndUiItemForShowEx(configParams);
		default:
			return null;
		}
	}
}
