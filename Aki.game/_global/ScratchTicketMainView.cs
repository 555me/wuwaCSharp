using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.ItemReward;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class ScratchTicketMainView(UiViewInfo info) : UiTickViewBase(info)
{
	private class EComponent
	{
		public const int TitleItem = 0;

		public const int FunctionItem = 1;

		public const int ScratchTicketRootItem = 2;

		public const int ScratchTicketConditionLayout = 3;

		public const int ScratchTicketTabLayout = 4;

		public const int ScratchTicketCellLayout = 5;

		public const int CaptionItem = 6;

		public const int RewardLayout = 7;

		public const int EmptyItem = 8;

		public const int RoundSprite = 9;

		public const int ScratchTicketConditionRoot = 10;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitCellLayout_003Ed__20 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ScratchTicketMainView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ScratchTicketMainView scratchTicketMainView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00dd;
				}
				int firstProgressRoundDataIndex = scratchTicketMainView.ScratchTicketData.GetFirstProgressRoundDataIndex();
				if (firstProgressRoundDataIndex >= 0)
				{
					List<ScratchTicketRoundData> roundDataList = scratchTicketMainView.ScratchTicketData.GetRoundDataList();
					scratchTicketMainView.CurSelectRoundTabItem = scratchTicketMainView.TabLayout.GetLayoutItemByKey(firstProgressRoundDataIndex);
					scratchTicketMainView.CurSelectRoundTabItem.SetSelect(state: true, isFireEvent: false);
					scratchTicketMainView.CurSelectRoundData = roundDataList[firstProgressRoundDataIndex];
					List<ScratchTicketCellData> cellDataList = scratchTicketMainView.CurSelectRoundData.GetCellDataList();
					UniTask val2 = scratchTicketMainView.CellLayout.RefreshByDataAsync(cellDataList);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitCellLayout_003Ed__20>(ref val, ref this);
						return;
					}
					goto IL_00dd;
				}
				goto end_IL_000e;
				IL_00dd:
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
	private struct _003CInitRoundDataList_003Ed__19 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ScratchTicketMainView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ScratchTicketMainView scratchTicketMainView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					scratchTicketMainView.TabLayout = new GenericLayout<ScratchTicketTabItem, ScratchTicketRoundData>((UUILayoutBase)(object)scratchTicketMainView.GetVerticalLayout(4), scratchTicketMainView.CreateRoundTabItem);
					List<ScratchTicketRoundData> roundDataList = scratchTicketMainView.ScratchTicketData.GetRoundDataList();
					UniTask val = scratchTicketMainView.TabLayout.RefreshByDataAsync(roundDataList);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitRoundDataList_003Ed__19>(ref val2, ref this);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ScratchTicketMainView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0160: Unknown result type (might be due to invalid IL or missing references)
			//IL_0165: Unknown result type (might be due to invalid IL or missing references)
			//IL_016c: Unknown result type (might be due to invalid IL or missing references)
			//IL_01dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_025b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0260: Unknown result type (might be due to invalid IL or missing references)
			//IL_0267: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_02bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0316: Unknown result type (might be due to invalid IL or missing references)
			//IL_031b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0322: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_01af: Unknown result type (might be due to invalid IL or missing references)
			//IL_021f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0224: Unknown result type (might be due to invalid IL or missing references)
			//IL_0228: Unknown result type (might be due to invalid IL or missing references)
			//IL_022d: Unknown result type (might be due to invalid IL or missing references)
			//IL_027e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0283: Unknown result type (might be due to invalid IL or missing references)
			//IL_0287: Unknown result type (might be due to invalid IL or missing references)
			//IL_028c: Unknown result type (might be due to invalid IL or missing references)
			//IL_02dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_02e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_02e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_02eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0241: Unknown result type (might be due to invalid IL or missing references)
			//IL_0242: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_0300: Unknown result type (might be due to invalid IL or missing references)
			//IL_0124: Unknown result type (might be due to invalid IL or missing references)
			//IL_0129: Unknown result type (might be due to invalid IL or missing references)
			//IL_012d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0132: Unknown result type (might be due to invalid IL or missing references)
			//IL_0146: Unknown result type (might be due to invalid IL or missing references)
			//IL_0147: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ScratchTicketMainView scratchTicketMainView = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				switch (num)
				{
				default:
					scratchTicketMainView.ScratchTicketData = scratchTicketMainView.OpenParam as ScratchTicketData;
					if (scratchTicketMainView.ScratchTicketData != null && scratchTicketMainView.ScratchTicketData != null)
					{
						scratchTicketMainView.ConditionLayout = new GenericLayout<ScratchTicketConditionItem, ScratchTicketConditionData>((UUILayoutBase)(object)scratchTicketMainView.GetVerticalLayout(3), scratchTicketMainView.CreateConditionItem);
						scratchTicketMainView.CellLayout = new GenericLayout<ScratchTicketCellItem, ScratchTicketCellData>((UUILayoutBase)(object)scratchTicketMainView.GetGridLayout(5), scratchTicketMainView.CreateCellItem);
						scratchTicketMainView.RewardLayout = new GenericLayout<ScratchTicketRewardItemGrid, TItem>((UUILayoutBase)(object)scratchTicketMainView.GetMultiTemplateLayout(7), scratchTicketMainView.CreateRewardGridItem);
						scratchTicketMainView.CaptionItem = new PopupCaptionItem(scratchTicketMainView.GetItem(6));
						scratchTicketMainView.CaptionItem.SetCloseCallBack(scratchTicketMainView.OnClickCloseBtn);
						scratchTicketMainView.CaptionItem.SetHelpCallBack(scratchTicketMainView.OnClickHelpBtn);
						val2 = scratchTicketMainView.CaptionItem.SetCurrencyItemList(new int[1] { scratchTicketMainView.ScratchTicketData.GetCostItemId() });
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__15>(ref val, ref this);
							return;
						}
						goto IL_017b;
					}
					Log.Instance.Error((ELogModule)247, (ELogAuthor)59, "ScratchTicketMainView无效输入", default(ReadOnlySpan<(string, object)>));
					goto end_IL_000e;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_017b;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01f8;
				case 2:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0276;
				case 3:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_02d5;
				case 4:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_01f8:
					val.GetResult();
					scratchTicketMainView.FunctionalItem = new ActivityFunctionalTypeA(null);
					val2 = scratchTicketMainView.FunctionalItem.CreateThenShowByActorAsync(((UActorComponent)scratchTicketMainView.GetItem(1)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__15>(ref val, ref this);
						return;
					}
					goto IL_0276;
					IL_02d5:
					val.GetResult();
					val2 = scratchTicketMainView.InitCellLayout();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 4);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__15>(ref val, ref this);
						return;
					}
					break;
					IL_0276:
					val.GetResult();
					val2 = scratchTicketMainView.InitRoundDataList();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 3);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__15>(ref val, ref this);
						return;
					}
					goto IL_02d5;
					IL_017b:
					val.GetResult();
					scratchTicketMainView.TitleItem = new ActivityTitleTypeA();
					val2 = scratchTicketMainView.TitleItem.CreateThenShowByActorAsync(((UActorComponent)scratchTicketMainView.GetItem(0)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__15>(ref val, ref this);
						return;
					}
					goto IL_01f8;
				}
				val.GetResult();
				scratchTicketMainView.RefreshTipPanel();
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

	private ActivityTitleTypeA? TitleItem;

	private PopupCaptionItem? CaptionItem;

	private ActivityFunctionalTypeA? FunctionalItem;

	private GenericLayout<ScratchTicketConditionItem, ScratchTicketConditionData>? ConditionLayout;

	private GenericLayout<ScratchTicketTabItem, ScratchTicketRoundData>? TabLayout;

	private GenericLayout<ScratchTicketCellItem, ScratchTicketCellData>? CellLayout;

	private GenericLayout<ScratchTicketRewardItemGrid, TItem>? RewardLayout;

	private ScratchTicketData? ScratchTicketData;

	private ScratchTicketTabItem? CurSelectRoundTabItem;

	private ScratchTicketRoundData? CurSelectRoundData;

	private TimerHandle? TimerHandle;

	private TimerHandle? RevealTimerHandle;

	private float TickTime = TimeUtil.Instance.InverseMillisecond;

	private readonly Func<ScratchTicketConditionItem> CreateConditionItem = () => new ScratchTicketConditionItem();

	protected override void OnRegisterComponent()
	{
		int num = 11;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (4, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (5, typeof(UUIGridLayout));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIMultiTemplateLayout));
		num2++;
		span[num2] = (9, typeof(UUISprite));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__15))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__15 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__15>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.OnActivitySequenceEmitEvent, (Delegate)new Action<string>(OnActivitySequenceEmitEvent));
		EventSystem.Instance.Add(EEventName.OnScratchTicketConditionRefresh, (Action)OnScratchTicketConditionRefresh);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnActivitySequenceEmitEvent, (Delegate)new Action<string>(OnActivitySequenceEmitEvent));
		EventSystem.Instance.Remove(EEventName.OnScratchTicketConditionRefresh, (Action)OnScratchTicketConditionRefresh);
	}

	public override UUIItem[]? GetGuideUiItemAndUiItemForShowEx(string[] configParams)
	{
		if (configParams.Length == 0 || !int.TryParse(configParams[0], out var result))
		{
			return null;
		}
		UUIItem val = CellLayout?.GetItemByIndex(result);
		if (val == null)
		{
			return null;
		}
		return new UUIItem[2] { val, val };
	}

	[AsyncStateMachine(typeof(_003CInitRoundDataList_003Ed__19))]
	private UniTask InitRoundDataList()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitRoundDataList_003Ed__19 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitRoundDataList_003Ed__19>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitCellLayout_003Ed__20))]
	private UniTask InitCellLayout()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitCellLayout_003Ed__20 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitCellLayout_003Ed__20>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void ReSelectRoundTab()
	{
		int firstProgressRoundDataIndex = ScratchTicketData.GetFirstProgressRoundDataIndex();
		if (firstProgressRoundDataIndex >= 0)
		{
			TabLayout.GetLayoutItemByKey(firstProgressRoundDataIndex).SetSelect(state: true, isFireEvent: true);
		}
	}

	private void RefreshCellLayout(ScratchTicketRoundData roundData)
	{
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Expected Obj, but got Unknown
		List<ScratchTicketRoundResult> diagonalResult = roundData.GetDiagonalResultList();
		if (diagonalResult.Count <= 0)
		{
			return;
		}
		UiLayer.Instance.SetShowMaskLayer(EUiViewName.ScratchTicketMainView, show: true);
		RefreshRoundReward(diagonalResult[0]);
		RefreshCellReward(diagonalResult[0].RewardList);
		int time = 1;
		TTimerAction val = (float _) =>
		{
			if (time >= diagonalResult.Count)
			{
				UiLayer.Instance.SetShowMaskLayer(EUiViewName.ScratchTicketMainView, show: false);
				ClearRevealTimer();
			}
			else
			{
				RefreshRoundReward(diagonalResult[time]);
				time++;
			}
		};
		RevealTimerHandle = TimerSystem.GameplayTimeInstance.Forever(val, 30f, 1f, (Stat)null, (string)null, true);
	}

	private void RefreshTipPanel()
	{
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		if (ScratchTicketData.GetScratchCardActivityConfig().HasValue)
		{
			Nullable localConfig = ScratchTicketData.LocalConfig;
			if (localConfig.HasValue)
			{
				TitleItem.SetActivityBaseData(ScratchTicketData);
				TitleItem.SetTitleByText(ScratchTicketData.GetTitle());
				RewardLayout.RefreshByData(CurSelectRoundData.GetRemainRewardList());
				RefreshTimerText();
				EScratchTicketRoundState roundState = CurSelectRoundData.GetRoundState();
				FunctionalItem.PanelLock.SetUiActive(roundState == EScratchTicketRoundState.Lock);
				FunctionalItem.PanelActivate.SetUiActive(roundState == EScratchTicketRoundState.Finish);
				FunctionalItem.FunctionButton.SetUiActive(visibility: false);
				FunctionalItem.PanelActivate.SetTextByTextId("ScratchCardActivity_CompleteDesc");
				ScratchCardRoundRe value = CurSelectRoundData.Config.Value;
				string togRoundIcon = value.TogRoundIcon;
				SetSpriteByPath(togRoundIcon, GetSprite(9), setSize: false);
				bool flag = ScratchTicketData.IsAllRoundFinish();
				CaptionItem.SetCurrencyItemVisible(!flag);
				GetItem(10).SetUIActive(!flag);
				GetItem(8).SetUIActive(flag);
				List<ScratchTicketConditionData> conditionDataList = ScratchTicketData.GetConditionDataList();
				ConditionLayout.RefreshByData(conditionDataList);
			}
		}
	}

	private void RefreshTimerText()
	{
		long endOpenTime = ScratchTicketData.EndOpenTime;
		double serverTime = TimeUtil.Instance.GetServerTime();
		double remainTime = Math.Max((double)endOpenTime - serverTime, 1.0);
		ICountDown remainTimeDataFormat = TimeUtil.Instance.GetRemainTimeDataFormat3(remainTime);
		string localTextNew = ConfigMultiTextLang.GetLocalTextNew("ScratchCardActivity_TimeDesc", (string)null);
		TitleItem.SetTimeTextByText(StringUtils.Format(localTextNew, new string[1] { remainTimeDataFormat.CountDownText }));
		if (CurSelectRoundData.GetRoundState() == EScratchTicketRoundState.Lock)
		{
			double num = (double)CurSelectRoundData.GetUnlockTime() * TimeUtil.Instance.Millisecond - serverTime;
			EScratchTicketRoundState preRoundState = CurSelectRoundData.GetPreRoundState();
			if (num > 0.0)
			{
				ICountDown remainTimeDataFormat2 = TimeUtil.Instance.GetRemainTimeDataFormat3(num);
				string textByText = StringUtils.Format(ConfigMultiTextLang.GetLocalTextNew("ScratchCardActivity_NoJoinTips01", (string)null), new string[1] { remainTimeDataFormat2.CountDownText });
				FunctionalItem.PanelLock.SetTextByText(textByText);
			}
			else if (preRoundState != EScratchTicketRoundState.Finish)
			{
				FunctionalItem.PanelLock.SetTextByTextId("ScratchCardActivity_NoJoinTips02");
			}
			else
			{
				FunctionalItem.PanelLock.SetTextByTextId("ScratchCardActivity_NoJoinTips03");
			}
		}
	}

	protected override void OnTick(float delta)
	{
		TickTime += delta;
		if (TickTime >= (float)TimeUtil.Instance.InverseMillisecond)
		{
			RefreshTimerText();
			TickTime %= TimeUtil.Instance.InverseMillisecond;
		}
	}

	protected override void OnBeforeHide()
	{
		UiLayer.Instance.SetShowMaskLayer(EUiViewName.ScratchTicketMainView, show: false);
		ClearTimer();
		ClearRevealTimer();
	}

	private void ClearTimer()
	{
		if (TimerSystem.GameplayTimeInstance.Has(TimerHandle))
		{
			TimerSystem.GameplayTimeInstance.Remove(TimerHandle);
			TimerHandle = null;
		}
	}

	private void ClearRevealTimer()
	{
		if (TimerSystem.GameplayTimeInstance.Has(RevealTimerHandle))
		{
			TimerSystem.GameplayTimeInstance.Remove(RevealTimerHandle);
			RevealTimerHandle = null;
		}
	}

	private void OnActivitySequenceEmitEvent(string param)
	{
		if (param == "Refresh")
		{
			RefreshCellLayout(CurSelectRoundData);
			PlayFirstTabSequence(CurSelectRoundData);
		}
	}

	private void OnScratchTicketConditionRefresh()
	{
		List<ScratchTicketRoundData> roundDataList = ScratchTicketData.GetRoundDataList();
		TabLayout.RefreshByData(roundDataList);
		RefreshTipPanel();
	}

	private void OnClickRoundTabItem(ScratchTicketRoundData data, ScratchTicketTabItem item)
	{
		if (CurSelectRoundTabItem != null)
		{
			CurSelectRoundTabItem.SetSelect(state: false, isFireEvent: false);
		}
		ScratchTicketRoundData curSelectRoundData = CurSelectRoundData;
		CurSelectRoundTabItem = item;
		CurSelectRoundTabItem.SetSelect(state: true, isFireEvent: false);
		CurSelectRoundData = data;
		PlayTabSequence(CurSelectRoundData, curSelectRoundData);
		RefreshCellLayout(CurSelectRoundData);
		RefreshTipPanel();
	}

	private void OnClickCellItem(ScratchTicketCellData data)
	{
		if (data.IsLock())
		{
			if (CurSelectRoundData == null || CurSelectRoundData.GetRoundState() != EScratchTicketRoundState.InProgress)
			{
				ScrollingTipsController.Instance.ShowTipsByTextId("ScratchCardActivity_ClickTips02");
				return;
			}
			if (ScratchTicketData.GetRemainCount() <= 0)
			{
				ScrollingTipsController.Instance.ShowTipsByTextId("ScratchCardActivity_ClickTips01");
				return;
			}
			int id = CurSelectRoundData.Id;
			ActivityScratchTicketController.Instance.SendScratchCardRewardRequest(id, data.Index, OnScratchRewardRefresh);
		}
	}

	private void OnScratchRewardRefresh(EScratchTicketRewardType rewardType, int roundId, List<ScratchTicketRoundResult> resultDataList, List<RewardItemData> rewardItemDataList)
	{
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Expected Obj, but got Unknown
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Expected Obj, but got Unknown
		if (roundId != CurSelectRoundData.Id || resultDataList.Count <= 0)
		{
			return;
		}
		if (resultDataList.Count == 1)
		{
			UiLayer.Instance.SetShowMaskLayer(EUiViewName.ScratchTicketMainView, show: true);
			TTimerAction val = (float _) =>
			{
				UiLayer.Instance.SetShowMaskLayer(EUiViewName.ScratchTicketMainView, show: false);
				ShowRewardTip(rewardType, rewardItemDataList);
			};
			RefreshRoundReward(resultDataList[0]);
			PlayShakeSequence();
			TimerSystem.GameplayTimeInstance.Delay(val, resultDataList[0].DelayInterval, (Stat)null, (string)null, true, 1f);
			return;
		}
		RefreshRoundReward(resultDataList[0]);
		float delayInterval = resultDataList[0].DelayInterval;
		int time = 1;
		float deltaTime = 0f;
		PlayShakeSequence();
		UiLayer.Instance.SetShowMaskLayer(EUiViewName.ScratchTicketMainView, show: true);
		TTimerAction val2 = (float delta) =>
		{
			deltaTime += delta;
			if (!(deltaTime < delayInterval))
			{
				deltaTime %= delayInterval;
				if (time >= resultDataList.Count)
				{
					UiLayer.Instance.SetShowMaskLayer(EUiViewName.ScratchTicketMainView, show: false);
					ShowRewardTip(rewardType, rewardItemDataList);
					ClearTimer();
				}
				else if (time == resultDataList.Count - 1)
				{
					RefreshRoundReward(resultDataList[time]);
					delayInterval = 700f;
				}
				else
				{
					RefreshRoundReward(resultDataList[time]);
					delayInterval = resultDataList[time].DelayInterval;
				}
				time++;
			}
		};
		TimerHandle = TimerSystem.GameplayTimeInstance.Forever(val2, 50f, 1f, (Stat)null, (string)null, true);
	}

	private void PlayShakeSequence()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Expected Obj, but got Unknown
		TimerSystem.GameplayTimeInstance.Delay((TTimerAction)((float _) =>
		{
			PlaySequence("Shake");
		}), 500f, (Stat)null, (string)null, true, 1f);
	}

	private void PlayTabSequence(ScratchTicketRoundData curRoundData, ScratchTicketRoundData lastRoundData)
	{
		int roundDataIndex = ScratchTicketData.GetRoundDataIndex(curRoundData);
		int roundDataIndex2 = ScratchTicketData.GetRoundDataIndex(lastRoundData);
		bool isReverse = roundDataIndex < roundDataIndex2;
		int num = Math.Min(roundDataIndex, roundDataIndex2);
		int num2 = Math.Max(roundDataIndex, roundDataIndex2);
		if (num2 == 1 && num == 0)
		{
			UiViewSequence.PlaySequencePurely("SwitchA", blockClick: true, isReverse);
		}
		if (num2 == 2 && num == 0)
		{
			UiViewSequence.PlaySequencePurely("SwitchB", blockClick: true, isReverse);
		}
		if (num2 == 2 && num == 1)
		{
			UiViewSequence.PlaySequencePurely("SwitchC", blockClick: true, isReverse);
		}
	}

	private void PlayFirstTabSequence(ScratchTicketRoundData curRoundData)
	{
		switch (ScratchTicketData.GetRoundDataIndex(curRoundData))
		{
		case 1:
			UiViewSequence.PlaySequencePurely("SwitchA", blockClick: true);
			break;
		case 2:
			UiViewSequence.PlaySequencePurely("SwitchB", blockClick: true);
			break;
		}
	}

	private void ShowRewardTip(EScratchTicketRewardType rewardType, List<RewardItemData> rewardItemDataList)
	{
		if (rewardType == EScratchTicketRewardType.Center)
		{
			ActivityScratchTicketController.Instance.ShowScratchTicketRewardTip(rewardItemDataList);
			OnScratchRewardRefreshUi();
		}
		else
		{
			ItemRewardController.Instance.OpenCommonRewardView(1009, rewardItemDataList, OnScratchRewardRefreshUi);
		}
	}

	private void OnScratchRewardRefreshUi()
	{
		if (CurSelectRoundData.GetRoundState() == EScratchTicketRoundState.Finish)
		{
			List<ScratchTicketRoundData> roundDataList = ScratchTicketData.GetRoundDataList();
			TabLayout.RefreshByData(roundDataList);
			ReSelectRoundTab();
		}
		else
		{
			RefreshTipPanel();
		}
	}

	private void RefreshRoundReward(IScratchTicketRoundResult roundData)
	{
		if (roundData.RewardList.Count > 0)
		{
			RefreshCellReward(roundData.RewardList);
		}
		if (roundData.SequenceName != "Empty")
		{
			UiViewSequence.PlaySequence(roundData.SequenceName);
		}
	}

	private void RefreshCellReward(List<ScratchTicketRewardResult> resultData)
	{
		foreach (ScratchTicketRewardResult resultDatum in resultData)
		{
			ScratchTicketCellItem layoutItemByKey = CellLayout.GetLayoutItemByKey(resultDatum.Index);
			ScratchTicketCellData cellDataByIndex = CurSelectRoundData.GetCellDataByIndex(resultDatum.Index);
			layoutItemByKey?.RefreshByResultData(cellDataByIndex, resultDatum);
		}
	}

	private void OnClickCloseBtn()
	{
		CloseMe();
	}

	private void OnClickHelpBtn()
	{
		HelpController.Instance.OpenHelpById(ScratchTicketData.GetHelpId());
	}

	private ScratchTicketTabItem CreateRoundTabItem()
	{
		ScratchTicketTabItem scratchTicketTabItem = new ScratchTicketTabItem();
		scratchTicketTabItem.SetClickToggleCallback(OnClickRoundTabItem);
		return scratchTicketTabItem;
	}

	private ScratchTicketCellItem CreateCellItem()
	{
		ScratchTicketCellItem scratchTicketCellItem = new ScratchTicketCellItem();
		scratchTicketCellItem.SetClickCallback(OnClickCellItem);
		return scratchTicketCellItem;
	}

	public ScratchTicketRewardItemGrid CreateRewardGridItem()
	{
		return new ScratchTicketRewardItemGrid();
	}
}
