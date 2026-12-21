using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Common.NumberSelect;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.Reward;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class DiceGamePrepareWarView : UiViewBase
{
	private class EComponents
	{
		public const int UiItem_Caption3 = 0;

		public const int UiItem_PrepareInfo = 1;

		public const int UiItem_PrepareInfo1 = 2;

		public const int PnlTabHor = 3;

		public const int TogTopTabItemE = 4;

		public const int PnlReward = 5;

		public const int PnlItemHor = 6;

		public const int UiItem_ItemBaseB2 = 7;

		public const int PnlExchange = 8;

		public const int PnlLock = 9;

		public const int UiItem_DiceCost = 10;

		public const int UiItem_DiceCost1 = 11;

		public const int UiItem_NumControl = 12;

		public const int PnlDone = 13;

		public const int TxtTips = 14;

		public const int PnlAactivedB2 = 15;

		public const int BtnConfirmB3 = 16;

		public const int BtnWeather = 17;

		public const int TxtWeather = 18;

		public const int PnlWeather = 19;

		public const int PnlChallenge = 20;

		public const int TxtTipsLock = 21;

		public const int TxtTipsDone = 22;

		public const int TxtTipsChallenge = 23;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CEnterConfirmedAsync_003Ed__73 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DiceGamePrepareWarView _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGamePrepareWarView diceGamePrepareWarView = _003C_003E4__this;
			try
			{
				if (num == 0)
				{
					goto IL_0071;
				}
				DiceGameEntryContext diceGameEntryContext = default;
				if (!diceGamePrepareWarView._enterPending)
				{
					diceGamePrepareWarView.Prepare.UpdateActivity(DiceGameModel.Instance.GetViewData(diceGamePrepareWarView.Prepare.ActivityId));
					diceGameEntryContext = diceGamePrepareWarView.Prepare.CreateEntryContext();
					if (diceGameEntryContext != null)
					{
						diceGamePrepareWarView._enterPending = true;
						diceGamePrepareWarView.EnterFailure = string.Empty;
						diceGamePrepareWarView.Refresh();
						goto IL_0071;
					}
					diceGamePrepareWarView.Refresh();
				}
				goto end_IL_000e;
				IL_0071:
				try
				{
					Awaiter<bool> val;
					if (num != 0)
					{
						val = DiceGameEntryController.EnterAsync(diceGameEntryContext).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CEnterConfirmedAsync_003Ed__73>(ref val, ref this);
							return;
						}
					}
					else
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
					}
					if (!val.GetResult() && diceGamePrepareWarView.IsViewAlive)
					{
						diceGamePrepareWarView.EnterFailure = GetLocalText("DiceGame_EnterFailed");
					}
				}
				finally
				{
					if (num < 0)
					{
						diceGamePrepareWarView._enterPending = false;
						if (diceGamePrepareWarView.IsViewAlive)
						{
							diceGamePrepareWarView.Refresh();
						}
					}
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
	private struct _003COnBeforeStartAsync_003Ed__41 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DiceGamePrepareWarView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_022a: Unknown result type (might be due to invalid IL or missing references)
			//IL_022f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0236: Unknown result type (might be due to invalid IL or missing references)
			//IL_00df: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0100: Unknown result type (might be due to invalid IL or missing references)
			//IL_0105: Unknown result type (might be due to invalid IL or missing references)
			//IL_0120: Unknown result type (might be due to invalid IL or missing references)
			//IL_0125: Unknown result type (might be due to invalid IL or missing references)
			//IL_0140: Unknown result type (might be due to invalid IL or missing references)
			//IL_0145: Unknown result type (might be due to invalid IL or missing references)
			//IL_0161: Unknown result type (might be due to invalid IL or missing references)
			//IL_0166: Unknown result type (might be due to invalid IL or missing references)
			//IL_0182: Unknown result type (might be due to invalid IL or missing references)
			//IL_0187: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0210: Unknown result type (might be due to invalid IL or missing references)
			//IL_0211: Unknown result type (might be due to invalid IL or missing references)
			//IL_036d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGamePrepareWarView CS_0024_003C_003E8__locals50 = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					CS_0024_003C_003E8__locals50.Caption = new PopupCaptionItem();
					CS_0024_003C_003E8__locals50.BtnConfirm = new ButtonItem();
					CS_0024_003C_003E8__locals50.SelfInfo = new DiceGamePrepareInfoPanel
					{
						OnChange = CS_0024_003C_003E8__locals50.OpenLoadoutSelection
					};
					CS_0024_003C_003E8__locals50.NpcInfo = new DiceGamePrepareInfoPanel();
					CS_0024_003C_003E8__locals50.SelfCost = new DiceGamePrepareCostPanel
					{
						OnClick = CS_0024_003C_003E8__locals50.ShowCurrencyInfo
					};
					CS_0024_003C_003E8__locals50.NpcCost = new DiceGamePrepareCostPanel
					{
						OnClick = CS_0024_003C_003E8__locals50.ShowCurrencyInfo
					};
					CS_0024_003C_003E8__locals50.WeatherPanel = new DiceGamePrepareWeatherPanel();
					CS_0024_003C_003E8__locals50.LockPanel = new DiceGameEntryLockPanel
					{
						OpenRankRequested = CS_0024_003C_003E8__locals50.OpenBossList
					};
					CS_0024_003C_003E8__locals50.BetSelector = new NumberSelectComponent();
					UniTask val = UniTask.WhenAll(new UniTask[9]
					{
						CS_0024_003C_003E8__locals50.Caption.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals50.GetItem(0)).GetOwner()),
						CS_0024_003C_003E8__locals50.BtnConfirm.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals50.GetItem(16)).GetOwner()),
						CS_0024_003C_003E8__locals50.SelfInfo.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals50.GetItem(1)).GetOwner()),
						CS_0024_003C_003E8__locals50.NpcInfo.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals50.GetItem(2)).GetOwner()),
						CS_0024_003C_003E8__locals50.SelfCost.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals50.GetItem(10)).GetOwner()),
						CS_0024_003C_003E8__locals50.NpcCost.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals50.GetItem(11)).GetOwner()),
						CS_0024_003C_003E8__locals50.WeatherPanel.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals50.GetItem(19)).GetOwner()),
						CS_0024_003C_003E8__locals50.LockPanel.CreateByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals50.GetItem(15)).GetOwner()),
						CS_0024_003C_003E8__locals50.BetSelector.CreateByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals50.GetItem(12)).GetOwner())
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__41>(ref val2, ref this);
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
				CS_0024_003C_003E8__locals50.Caption.SetCloseCallBack(CS_0024_003C_003E8__locals50.OnClickClose);
				CS_0024_003C_003E8__locals50.Caption.SetTitle(GetLocalText("PrefabTextItem_2528175233_Text"));
				CS_0024_003C_003E8__locals50.Caption.SetHelpBtnActive(state: true);
				CS_0024_003C_003E8__locals50.BtnConfirm.SetFunction((int _) =>
				{
					//IL_0001: Unknown result type (might be due to invalid IL or missing references)
					UniTaskExtensions.Forget(CS_0024_003C_003E8__locals50.OnConfirmClicked());
				});
				CS_0024_003C_003E8__locals50.BtnConfirm.SetText(GetLocalText("FateDice_Preparation_StartChallenge"));
				CS_0024_003C_003E8__locals50.BetSelector.EnableUseCustomMinValue(enable: true);
				CS_0024_003C_003E8__locals50.BetSelector.SetLimitMaxValueForce(int.MaxValue);
				UUIHorizontalLayout? horizontalLayout = CS_0024_003C_003E8__locals50.GetHorizontalLayout(3);
				Func<DiceGameChallengeTabPanel> gridProxyCreateFunction = () => new DiceGameChallengeTabPanel();
				AActor owner = ((UActorComponent)CS_0024_003C_003E8__locals50.GetExtendToggle(4)).GetOwner();
				CS_0024_003C_003E8__locals50.ChallengeTabs = new GenericLayout<DiceGameChallengeTabPanel, DiceGameChallengeTabData>((UUILayoutBase)(object)horizontalLayout, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null));
				UUIHorizontalLayout? horizontalLayout2 = CS_0024_003C_003E8__locals50.GetHorizontalLayout(6);
				Func<DiceGamePrepareRewardPanel> gridProxyCreateFunction2 = () => new DiceGamePrepareRewardPanel();
				AActor owner2 = ((UActorComponent)CS_0024_003C_003E8__locals50.GetItem(7)).GetOwner();
				CS_0024_003C_003E8__locals50.Rewards = new GenericLayout<DiceGamePrepareRewardPanel, DiceGameEntryRewardData>((UUILayoutBase)(object)horizontalLayout2, gridProxyCreateFunction2, (AUIBaseActor?)(object)((owner2 is AUIBaseActor) ? owner2 : null));
				UUIText? text = CS_0024_003C_003E8__locals50.GetText(14);
				CS_0024_003C_003E8__locals50._tipsDefaultColor = ((text != null) ? new Nullable(((UUIItem)text).GetColor()) : ((Nullable)null));
				LguiUtil.Instance.SetLocalTextNew(CS_0024_003C_003E8__locals50.GetText(21), "FateDice_Preparation_BetLock");
				LguiUtil.Instance.SetLocalTextNew(CS_0024_003C_003E8__locals50.GetText(22), "FateDice_Preparation_BetComplete");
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
	private struct _003COnConfirmClicked_003Ed__72 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DiceGamePrepareWarView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00af: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGamePrepareWarView diceGamePrepareWarView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0103;
				}
				DiceGamePrepareWarView diceGamePrepareWarView2 = _003C_003E4__this;
				if (!diceGamePrepareWarView._enterPending)
				{
					diceGamePrepareWarView.Prepare.UpdateActivity(DiceGameModel.Instance.GetViewData(diceGamePrepareWarView.Prepare.ActivityId));
					if (diceGamePrepareWarView.Prepare.CreateEntryContext() == null)
					{
						diceGamePrepareWarView.Refresh();
					}
					else
					{
						if (!diceGamePrepareWarView.Prepare.HasEmptySlots)
						{
							UniTask val2 = diceGamePrepareWarView.EnterConfirmedAsync();
							val = val2.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnConfirmClicked_003Ed__72>(ref val, ref this);
								return;
							}
							goto IL_0103;
						}
						int generation = diceGamePrepareWarView._requestGeneration;
						DiceGameUiDialog.Confirm(GetLocalText("FateDice_Popup_Title_NotComplete"), GetLocalText("FateDice_Popup_Content_NotComplete"), () =>
						{
							//IL_0026: Unknown result type (might be due to invalid IL or missing references)
							if (diceGamePrepareWarView2.IsViewAlive && generation == diceGamePrepareWarView2._requestGeneration)
							{
								UniTaskExtensions.Forget(diceGamePrepareWarView2.EnterConfirmedAsync());
							}
						}, null, EDiceGameConfirmId.PrepareNotComplete);
					}
				}
				goto end_IL_000e;
				IL_0103:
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
	private struct _003CRefreshDataAsync_003Ed__58 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DiceGamePrepareWarView _003C_003E4__this;

		public int generation;

		private Awaiter<DiceGameViewData?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGamePrepareWarView diceGamePrepareWarView = _003C_003E4__this;
			try
			{
				Awaiter<DiceGameViewData> val;
				if (num != 0)
				{
					val = DiceGameEntryController.RefreshActivityAsync(diceGamePrepareWarView.Prepare.ActivityId).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<DiceGameViewData>, _003CRefreshDataAsync_003Ed__58>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				DiceGameViewData result = val.GetResult();
				if (diceGamePrepareWarView.IsViewAlive && generation == diceGamePrepareWarView._requestGeneration)
				{
					if (result != null)
					{
						diceGamePrepareWarView.Prepare.UpdateActivity(result);
					}
					diceGamePrepareWarView.Refresh();
					diceGamePrepareWarView.TryTriggerInitialDuelTabGuide();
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

	private const string TitleTextId = "PrefabTextItem_2528175233_Text";

	private const string StartChallengeTextId = "FateDice_Preparation_StartChallenge";

	private const string BetLockTextId = "FateDice_Preparation_BetLock";

	private const string BetCompleteTextId = "FateDice_Preparation_BetComplete";

	private const string SparBetTipTextId = "FateDice_Preparation_SparBetTip";

	private const string FoeAlertTextId = "FateDice_Preparation_FoeAlert";

	private const string BetAmountTextId = "PrefabTextItem_1862672417_Text";

	private const string NotCompleteTitleTextId = "FateDice_Popup_Title_NotComplete";

	private const string NotCompleteContentTextId = "FateDice_Popup_Content_NotComplete";

	private const string EnterFailedTextId = "DiceGame_EnterFailed";

	private const string SelfCostTextId = "PrefabTextItem_3904327015_Text";

	private const string NpcCostTextId = "PrefabTextItem_1856476325_Text";

	private const string SparTipsColorHex = "F3F2E2FF";

	private const string SwitchSequenceName = "Switch";

	private PopupCaptionItem? Caption;

	private ButtonItem? BtnConfirm;

	private DiceGamePrepareInfoPanel? SelfInfo;

	private DiceGamePrepareInfoPanel? NpcInfo;

	private DiceGamePrepareCostPanel? SelfCost;

	private DiceGamePrepareCostPanel? NpcCost;

	private DiceGamePrepareWeatherPanel? WeatherPanel;

	private bool _enterPending;

	private bool _visible;

	private bool _opened;

	private bool syncLoadoutOnShow;

	private bool pendingInitialDuelTabGuide;

	private int _requestGeneration;

	private NumberSelectComponent? BetSelector;

	private DiceGameEntryLockPanel? LockPanel;

	private GenericLayout<DiceGameChallengeTabPanel, DiceGameChallengeTabData>? ChallengeTabs;

	private GenericLayout<DiceGamePrepareRewardPanel, DiceGameEntryRewardData>? Rewards;

	private string EnterFailure = string.Empty;

	private Nullable _tipsDefaultColor;

	private DiceGamePrepareView Prepare
	{
		get
		{
			DiceGameMatchController instance = DiceGameMatchController.Instance;
			return instance.PrepareState ?? (instance.PrepareState = new DiceGamePrepareView());
		}
	}

	private bool IsViewAlive
	{
		get
		{
			if (_visible)
			{
				return !IsDestroyOrDestroying;
			}
			return false;
		}
	}

	protected override float OnGetTimeDilation()
	{
		return 1f;
	}

	public DiceGamePrepareWarView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 24;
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
		span[num2] = (3, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (4, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		num2++;
		span[num2] = (11, typeof(UUIItem));
		num2++;
		span[num2] = (12, typeof(UUIItem));
		num2++;
		span[num2] = (13, typeof(UUIItem));
		num2++;
		span[num2] = (14, typeof(UUIText));
		num2++;
		span[num2] = (15, typeof(UUIItem));
		num2++;
		span[num2] = (16, typeof(UUIItem));
		num2++;
		span[num2] = (17, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (18, typeof(UUIText));
		num2++;
		span[num2] = (19, typeof(UUIItem));
		num2++;
		span[num2] = (20, typeof(UUIItem));
		num2++;
		span[num2] = (21, typeof(UUIText));
		num2++;
		span[num2] = (22, typeof(UUIText));
		num2++;
		span[num2] = (23, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (17, new Action<EToggleState>(OnWeatherToggled));
		BtnBindInfo = list2;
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

	protected override void OnBeforeDestroy()
	{
		_opened = false;
		Caption?.Destroy();
		BtnConfirm?.Destroy();
		SelfInfo?.Destroy();
		NpcInfo?.Destroy();
		SelfCost?.Destroy();
		NpcCost?.Destroy();
		WeatherPanel?.Destroy();
		LockPanel?.Destroy();
		BetSelector?.Destroy();
		Caption = null;
		BtnConfirm = null;
		SelfInfo = null;
		NpcInfo = null;
		SelfCost = null;
		NpcCost = null;
		WeatherPanel = null;
		LockPanel = null;
		BetSelector = null;
	}

	private static string GetLocalText(string textId)
	{
		return ConfigMultiTextLang.GetLocalTextNew(textId, (string)null) ?? string.Empty;
	}

	private void OnClickClose()
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		if (!_enterPending)
		{
			bool num = (OpenParam as DiceGamePrepareOpenParam)?.LeaveInstanceOnClose ?? false;
			CloseMe();
			if (num)
			{
				UniTaskExtensions.Forget<bool>(DiceGameMatchController.Instance.LeaveSettlementAsync(DiceGameSettlementDestination.World));
			}
		}
	}

	private void OnWeatherToggled(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		if ((int)state == 1)
		{
			UUIExtendToggle? extendToggle = GetExtendToggle(17);
			if (extendToggle != null)
			{
				extendToggle.SetToggleState((EToggleState)0, false, false, false);
			}
			ShowWeatherInfo();
		}
	}

	protected override void OnBeforeShowImplementImplement()
	{
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		_visible = true;
		pendingInitialDuelTabGuide = true;
		_enterPending = DiceGameEntryController.IsEntering;
		EnterFailure = string.Empty;
		if (!_opened)
		{
			_opened = true;
			DiceGamePrepareOpenParam diceGamePrepareOpenParam = (OpenParam as DiceGamePrepareOpenParam) ?? new DiceGamePrepareOpenParam();
			DiceGameEntryController.CheckActivityId(diceGamePrepareOpenParam.ActivityId, "DiceGamePrepareWarView");
			Prepare.Initialize(DiceGameModel.Instance.GetViewData(diceGamePrepareOpenParam.ActivityId), diceGamePrepareOpenParam);
		}
		else
		{
			DiceGameViewData viewData = DiceGameModel.Instance.GetViewData(Prepare.ActivityId);
			Prepare.UpdateActivity(viewData);
			if (syncLoadoutOnShow && viewData != null)
			{
				Prepare.SelectLoadout(viewData.CurLoadoutIndex);
			}
		}
		syncLoadoutOnShow = false;
		Refresh();
		UniTaskExtensions.Forget(RefreshDataAsync(++_requestGeneration));
	}

	protected override void OnAfterHideImplementImplement()
	{
		_visible = false;
		pendingInitialDuelTabGuide = false;
		_requestGeneration++;
	}

	protected override void OnBeforePlayCloseSequence()
	{
		_opened = false;
	}

	protected override void OnAfterShow()
	{
		Refresh();
	}

	protected override void OnFinishShow()
	{
		base.OnFinishShow();
		TryTriggerInitialDuelTabGuide();
	}

	private void TryTriggerInitialDuelTabGuide()
	{
		if (pendingInitialDuelTabGuide && IsShow && Prepare.Dungeon != null)
		{
			pendingInitialDuelTabGuide = false;
			TryTriggerDuelTabGuide();
		}
	}

	private void TryTriggerDuelTabGuide()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Invalid comparison between Unknown and I4
		if (IsShow)
		{
			DiceGameNpcDungeonSnapshot? dungeon = Prepare.Dungeon;
			if (dungeon != null && (int)dungeon.ChallengeType == 2)
			{
				EventSystem.Instance.Emit(EEventName.OnGuideTriggerEvent, "DiceGamePrepareDuelTabShown");
			}
		}
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.OnReceiveActivityData, (Delegate)new Action<int, IReadOnlyList<int>>(OnActivityData));
		EventSystem.Instance.Add<int>(EEventName.RefreshDiceGameRedDot, OnRefreshRedDot);
		DiceGameModel.Instance.ViewDataChanged += OnSnapshotChanged;
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnReceiveActivityData, (Delegate)new Action<int, IReadOnlyList<int>>(OnActivityData));
		EventSystem.Instance.Remove<int>(EEventName.RefreshDiceGameRedDot, OnRefreshRedDot);
		DiceGameModel.Instance.ViewDataChanged -= OnSnapshotChanged;
	}

	private void OnRefreshRedDot(int activityId)
	{
		if (_visible && !IsDestroyOrDestroying && activityId == Prepare.ActivityId)
		{
			RefreshSelfRedDot();
		}
	}

	private void OnSnapshotChanged(int activityId)
	{
		if (_visible && !_enterPending && activityId == Prepare.ActivityId)
		{
			DiceGameViewData viewData = DiceGameModel.Instance.GetViewData(activityId);
			Prepare.UpdateActivity(viewData);
			if (UiManager.Instance.IsViewOpen(EUiViewName.DiceGameAssemblyView) && viewData != null)
			{
				Prepare.SelectLoadout(viewData.CurLoadoutIndex);
			}
			Refresh();
			TryTriggerInitialDuelTabGuide();
		}
	}

	private void OnActivityData(int type, IReadOnlyList<int> activityIds)
	{
		if (type == 121 && _visible && !_enterPending)
		{
			Prepare.UpdateActivity(DiceGameModel.Instance.GetViewData(Prepare.ActivityId));
			Refresh();
			TryTriggerInitialDuelTabGuide();
		}
	}

	[AsyncStateMachine(typeof(_003CRefreshDataAsync_003Ed__58))]
	private UniTask RefreshDataAsync(int generation)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshDataAsync_003Ed__58 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.generation = generation;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshDataAsync_003Ed__58>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void Refresh()
	{
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Invalid comparison between Unknown and I4
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_0183: Unknown result type (might be due to invalid IL or missing references)
		//IL_0189: Invalid comparison between Unknown and I4
		//IL_0199: Unknown result type (might be due to invalid IL or missing references)
		//IL_019e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_030c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0311: Unknown result type (might be due to invalid IL or missing references)
		//IL_0336: Unknown result type (might be due to invalid IL or missing references)
		//IL_033c: Invalid comparison between Unknown and I4
		//IL_0347: Unknown result type (might be due to invalid IL or missing references)
		//IL_034d: Invalid comparison between Unknown and I4
		//IL_0439: Unknown result type (might be due to invalid IL or missing references)
		//IL_043e: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e8: Unknown result type (might be due to invalid IL or missing references)
		Prepare.Validate();
		DiceGameViewData? activity = Prepare.Activity;
		DiceGameNpcDungeonSnapshot dungeon = Prepare.Dungeon;
		Nullable npc = DiceGameConfig.Instance.GetNpc(Prepare.NpcId);
		int isBoss;
		DiceGameNpc valueOrDefault;
		if (!npc.HasValue)
		{
			isBoss = 0;
		}
		else
		{
			valueOrDefault = npc.GetValueOrDefault();
			isBoss = (valueOrDefault.IsBoss ? 1 : 0);
		}
		bool flag = DiceGameEntryController.IsRankChallenge((byte)isBoss != 0, dungeon?.ChallengeType, dungeon != null && (int)dungeon.ChallengeStatus != 1);
		UUIItem? item = GetItem(20);
		if (item != null)
		{
			item.SetUIActive(flag);
		}
		UUIText? text = GetText(23);
		if (text != null)
		{
			int uIActive;
			if (flag)
			{
				if (!npc.HasValue)
				{
					uIActive = 1;
				}
				else
				{
					valueOrDefault = npc.GetValueOrDefault();
					uIActive = ((valueOrDefault.Visible != 1) ? 1 : 0);
				}
			}
			else
			{
				uIActive = 0;
			}
			((UUIItem)text).SetUIActive((byte)uIActive != 0);
		}
		Nullable dungeon2 = DiceGameConfig.Instance.GetDungeon(Prepare.Current.InstanceId);
		int valueOrDefault2 = (activity?.RankInfo?.RankLevel).GetValueOrDefault();
		SelfInfo?.Refresh(Prepare.ActivityId, valueOrDefault2, PlayerInfoModel.Instance?.GetPlayerName() ?? string.Empty, DiceGameUtil.GetPlayerPortrait(Prepare.ActivityId), Prepare.SelectedLoadout, isSelf: true);
		int num;
		DiceGameDungeon valueOrDefault3;
		if (dungeon == null || (int)dungeon.ChallengeType != 2)
		{
			if (!dungeon2.HasValue)
			{
				num = 0;
			}
			else
			{
				valueOrDefault3 = dungeon2.GetValueOrDefault();
				num = valueOrDefault3.Rank;
			}
		}
		else
		{
			num = DiceGameEntryController.GetSparringRankLevel(Prepare.NpcId, dungeon, valueOrDefault2);
		}
		int rankLevel = num;
		DiceGamePrepareInfoPanel? npcInfo = NpcInfo;
		if (npcInfo != null)
		{
			int activityId = Prepare.ActivityId;
			string npcName = DiceGameEntryController.GetNpcName(Prepare.NpcId);
			object obj;
			if (!npc.HasValue)
			{
				obj = null;
			}
			else
			{
				valueOrDefault = npc.GetValueOrDefault();
				obj = valueOrDefault.NpcPose;
			}
			if (obj == null)
			{
				obj = string.Empty;
			}
			npcInfo.Refresh(activityId, rankLevel, npcName, (string)obj, dungeon?.Loadout, isSelf: false, Prepare.NpcId);
		}
		List<DiceGameChallengeTabData> list = new List<DiceGameChallengeTabData>();
		for (int i = 0; i < Prepare.Challenges.Count; i++)
		{
			int index = i;
			DiceGameNpcDungeonSnapshot diceGameNpcDungeonSnapshot = Prepare.Challenges[i];
			int id = DiceGameEntryController.ResolveInstanceId(Prepare.NpcId, diceGameNpcDungeonSnapshot);
			int activityId2 = Prepare.ActivityId;
			Nullable dungeon3 = DiceGameConfig.Instance.GetDungeon(id);
			int rankLevel2;
			if (!dungeon3.HasValue)
			{
				rankLevel2 = 0;
			}
			else
			{
				valueOrDefault3 = dungeon3.GetValueOrDefault();
				rankLevel2 = valueOrDefault3.Rank;
			}
			list.Add(new DiceGameChallengeTabData(activityId2, rankLevel2, diceGameNpcDungeonSnapshot, diceGameNpcDungeonSnapshot == dungeon, () =>
			{
				SelectChallenge(index);
			}));
		}
		ChallengeTabs?.RefreshByData(list);
		UUIHorizontalLayout? horizontalLayout = GetHorizontalLayout(3);
		if (horizontalLayout != null)
		{
			UUIItem val = ((ULGUIBehaviour)horizontalLayout).RootUIComp.Get();
			if (val != null)
			{
				val.SetUIActive(list.Count > 1);
			}
		}
		bool flag2 = dungeon != null && (int)dungeon.ChallengeType == 2;
		bool flag3 = dungeon != null && (int)dungeon.ChallengeStatus == 2;
		bool flag4 = (dungeon?.RewardPool ?? 0) > 0;
		UUIItem? item2 = GetItem(8);
		if (item2 != null)
		{
			item2.SetUIActive(flag2);
		}
		UUIItem? item3 = GetItem(9);
		if (item3 != null)
		{
			item3.SetUIActive(flag2 & flag3);
		}
		UUIItem? item4 = GetItem(13);
		if (item4 != null)
		{
			item4.SetUIActive(flag2 && !flag3 && !flag4);
		}
		UUIItem? item5 = GetItem(5);
		if (item5 != null)
		{
			item5.SetUIActive(!flag2);
		}
		RefreshRewards();
		UUIItem? item6 = GetItem(12);
		if (item6 != null)
		{
			item6.SetUIActive((flag2 && !flag3) & flag4);
		}
		SelfCost?.SetUiActive(flag2 & flag4);
		NpcCost?.SetUiActive(flag2 & flag4);
		RefreshCostInfo();
		RefreshBetSelector();
		int weatherId;
		if (!dungeon2.HasValue)
		{
			weatherId = 0;
		}
		else
		{
			valueOrDefault3 = dungeon2.GetValueOrDefault();
			weatherId = valueOrDefault3.WeatherId;
		}
		RefreshWeather(weatherId);
		RefreshLockPanel(dungeon, flag2, flag3);
		BtnConfirm?.SetUiActive(Prepare.CanEnter || _enterPending);
		BtnConfirm?.SetEnableClick(Prepare.CanEnter && !_enterPending);
		UUIText text2 = GetText(14);
		if (text2 != null)
		{
			text2.SetText(GetTipsText(dungeon, flag2, flag4, valueOrDefault2), true);
		}
		if (_tipsDefaultColor.HasValue && text2 != null)
		{
			((UUIItem)text2).SetColor(flag2 ? FColor.FromHex("F3F2E2FF") : _tipsDefaultColor.Value);
		}
	}

	private void SelectChallenge(int index)
	{
		if (!_enterPending)
		{
			EnterFailure = string.Empty;
			DiceGameNpcDungeonSnapshot? dungeon = Prepare.Dungeon;
			Prepare.SelectChallenge(index);
			Refresh();
			if (dungeon != Prepare.Dungeon)
			{
				PlayOrReplaySequence("Switch");
				pendingInitialDuelTabGuide = false;
				TryTriggerDuelTabGuide();
			}
		}
	}

	private void RefreshBetSelector()
	{
		if (BetSelector != null)
		{
			int item = Prepare.Current.Bet;
			BetSelector.SetMinValue(Prepare.MinimumBet);
			BetSelector.Init(new INumberSelectData
			{
				MaxNumber = Prepare.MaximumBet,
				ValueChangeFunction = (int value) =>
				{
					Prepare.SetBetAmount(value);
					RefreshBetText();
				}
			});
			BetSelector.ChangeValue(item);
			RefreshBetText();
			BetSelector.SetAddReduceButtonActive(state: true);
			BetSelector.SetMinTextShowState(state: true);
			BetSelector.SetSliderAndButtonInteractive(Prepare.CanChangeBet && !_enterPending);
		}
	}

	private void RefreshWeather(int weatherId)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		Nullable val = ((weatherId > 0) ? DiceGameConfig.Instance.GetWeather(weatherId) : ((Nullable)null));
		UUIExtendToggle? extendToggle = GetExtendToggle(17);
		if (extendToggle != null)
		{
			UUIItem val2 = ((ULGUIBehaviour)extendToggle).RootUIComp.Get();
			if (val2 != null)
			{
				val2.SetUIActive(val.HasValue);
			}
		}
		if (extendToggle != null)
		{
			((UUISelectableComponent)extendToggle).SetSelfInteractive(val.HasValue && !_enterPending);
		}
		if (extendToggle != null)
		{
			extendToggle.SetToggleState((EToggleState)0, false, false, false);
		}
		UUIText text = GetText(18);
		DiceGameWeather val3;
		if (val.HasValue)
		{
			LguiUtil instance = LguiUtil.Instance;
			val3 = val.Value;
			instance.SetLocalTextNew(text, val3.Name);
		}
		if (text != null)
		{
			((UUIItem)text).SetUIActive(val.HasValue);
		}
		DiceGamePrepareWeatherPanel? weatherPanel = WeatherPanel;
		if (weatherPanel != null)
		{
			object icon;
			if (!val.HasValue)
			{
				icon = null;
			}
			else
			{
				val3 = val.GetValueOrDefault();
				icon = val3.Icon;
			}
			weatherPanel.Refresh((string?)icon);
		}
	}

	private string GetTipsText(DiceGameNpcDungeonSnapshot? dungeon, bool free, bool hasBetRewards, int rank)
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Invalid comparison between Unknown and I4
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		if (!Prepare.CanEnter)
		{
			return string.Empty;
		}
		if (!string.IsNullOrEmpty(EnterFailure))
		{
			return EnterFailure;
		}
		if (free)
		{
			if (!hasBetRewards)
			{
				return string.Empty;
			}
			return GetLocalText("FateDice_Preparation_SparBetTip");
		}
		if (dungeon == null || (int)dungeon.ChallengeStatus == 1)
		{
			return string.Empty;
		}
		Nullable challengeGroup = DiceGameEntryController.GetChallengeGroup(Prepare.NpcId, dungeon);
		int num;
		if (!challengeGroup.HasValue)
		{
			num = 0;
		}
		else
		{
			DiceGameDungeonGroup valueOrDefault = challengeGroup.GetValueOrDefault();
			num = valueOrDefault.RecommandRank;
		}
		int num2 = num;
		if (rank >= num2)
		{
			return string.Empty;
		}
		return GetLocalText("FateDice_Preparation_FoeAlert");
	}

	private void RefreshLockPanel(DiceGameNpcDungeonSnapshot? dungeon, bool free, bool locked)
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		if (LockPanel == null)
		{
			return;
		}
		if (locked && !_enterPending)
		{
			DiceGameEntryLockPanel? lockPanel = LockPanel;
			Nullable challengeGroup = DiceGameEntryController.GetChallengeGroup(Prepare.NpcId, dungeon);
			object obj;
			if (!challengeGroup.HasValue)
			{
				obj = null;
			}
			else
			{
				DiceGameDungeonGroup valueOrDefault = challengeGroup.GetValueOrDefault();
				obj = valueOrDefault.UnlockDesc;
			}
			if (obj == null)
			{
				obj = string.Empty;
			}
			lockPanel.RefreshLocked((string)obj, !free);
		}
		else
		{
			LockPanel.Refresh(!Prepare.CanEnter && !_enterPending, Prepare.ValidationMessage);
		}
	}

	private void OpenBossList()
	{
		UiManager.Instance.OpenView(EUiViewName.DiceGameBossListView, Prepare.ActivityId);
	}

	private void RefreshBetText()
	{
		BetSelector?.SetNumberSelectTipsText(StringUtils.Format(GetLocalText("PrefabTextItem_1862672417_Text"), new string[1] { Prepare.Current.Bet.ToString() }));
	}

	private void RefreshRewards()
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Invalid comparison between Unknown and I4
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Invalid comparison between Unknown and I4
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Invalid comparison between Unknown and I4
		List<DiceGameEntryRewardData> list = new List<DiceGameEntryRewardData>();
		DiceGameNpcDungeonSnapshot dungeon = Prepare.Dungeon;
		if (dungeon != null && (int)dungeon.ChallengeType != 2)
		{
			AddRewardPreview(list, dungeon);
			if ((int)dungeon.ChallengeType == 1)
			{
				foreach (DiceGameNpcDungeonSnapshot challenge in Prepare.Challenges)
				{
					if ((int)challenge.ChallengeType == 0 && (int)challenge.ChallengeStatus != 1)
					{
						AddRewardPreview(list, challenge);
					}
				}
			}
		}
		List<int> ids = new List<int>(list.Count);
		foreach (DiceGameEntryRewardData item in list)
		{
			ids.Add(item.Item.ItemData.ItemId);
		}
		for (int i = 0; i < list.Count; i++)
		{
			int index = i;
			list[i] = list[i] with
			{
				OnClick = () =>
				{
					DiceGameTipsView.OpenItems(ids, EDiceGameTipsSource.RewardPreview, index);
				}
			};
		}
		Rewards?.RefreshByData(list);
	}

	private void AddRewardPreview(List<DiceGameEntryRewardData> rewards, DiceGameNpcDungeonSnapshot challenge)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Invalid comparison between Unknown and I4
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Invalid comparison between Unknown and I4
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		Nullable challengeGroup = DiceGameEntryController.GetChallengeGroup(Prepare.NpcId, challenge);
		int num;
		if (!challengeGroup.HasValue)
		{
			num = 0;
		}
		else
		{
			DiceGameDungeonGroup valueOrDefault = challengeGroup.GetValueOrDefault();
			num = valueOrDefault.FirstClearDropId;
		}
		int num2 = num;
		if (num2 <= 0)
		{
			return;
		}
		foreach (TItem dropPackagePreviewItem in RewardConfig.Instance.GetDropPackagePreviewItemList(num2))
		{
			bool received = (int)challenge.ChallengeStatus == 1;
			DiceGameNpcDungeonSnapshot? dungeon = Prepare.Dungeon;
			rewards.Add(new DiceGameEntryRewardData(dropPackagePreviewItem, received, (dungeon != null && (int)dungeon.ChallengeType == 1 && (int)challenge.ChallengeType == 0) ? DiceGameEntryController.GetChallengeName((DiceGameChallengeType)0) : string.Empty));
		}
	}

	private void OpenLoadoutSelection()
	{
		if (!_enterPending && Prepare.Activity != null)
		{
			syncLoadoutOnShow = true;
			UiManager.Instance.OpenView(EUiViewName.DiceGameAssemblyView, Prepare.ActivityId);
		}
	}

	private void ShowCurrencyInfo()
	{
		if (Prepare.CurrencyItemId > 0)
		{
			DiceGameTipsView.OpenItems(new int[1] { Prepare.CurrencyItemId }, EDiceGameTipsSource.RewardPreview);
		}
	}

	private void ShowWeatherInfo()
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		Nullable dungeon = DiceGameConfig.Instance.GetDungeon(Prepare.Current.InstanceId);
		int num;
		if (!dungeon.HasValue)
		{
			num = 0;
		}
		else
		{
			DiceGameDungeon valueOrDefault = dungeon.GetValueOrDefault();
			num = valueOrDefault.WeatherId;
		}
		int num2 = num;
		if (num2 > 0)
		{
			DiceGameTipsView.ShowItem((DiceGameMatchUnitType)3, num2, EDiceGameTipsSource.RewardPreview);
		}
	}

	[AsyncStateMachine(typeof(_003COnConfirmClicked_003Ed__72))]
	private UniTask OnConfirmClicked()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnConfirmClicked_003Ed__72 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnConfirmClicked_003Ed__72>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CEnterConfirmedAsync_003Ed__73))]
	private UniTask EnterConfirmedAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CEnterConfirmedAsync_003Ed__73 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CEnterConfirmedAsync_003Ed__73>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void RefreshCostInfo()
	{
		string icon = ((Prepare.CurrencyItemId <= 0) ? null : InventoryConfig.Instance.GetItemConfigData(Prepare.CurrencyItemId)?.Icon);
		SelfCost?.Refresh(icon, "PrefabTextItem_3904327015_Text", Prepare.CurrencyBalance);
		NpcCost?.Refresh(icon, "PrefabTextItem_1856476325_Text", Prepare.Dungeon?.RewardPool ?? 0);
	}

	private void RefreshSelfRedDot()
	{
		int valueOrDefault = (Prepare.Activity?.RankInfo?.RankLevel).GetValueOrDefault();
		SelfInfo?.RefreshRedDot(Prepare.ActivityId, valueOrDefault, Prepare.SelectedLoadout);
	}
}
