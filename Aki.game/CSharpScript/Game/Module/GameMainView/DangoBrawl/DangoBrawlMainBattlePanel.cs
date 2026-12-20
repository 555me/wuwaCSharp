using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl;
using CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl.Entity.Component;
using CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl.FSM;
using CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl.Playback;
using CSharpScript.Game.Module.BattleUi.Views;
using CSharpScript.Game.Module.GameMainView.DangoBrawl.Item;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Google.Protobuf.Collections;
using UnrealEngine;

namespace CSharpScript.Game.Module.GameMainView.DangoBrawl;

public class DangoBrawlMainBattlePanel : BattleChildViewPanel
{
	private enum EComp
	{
		BtnClose,
		TxtRoundNum,
		TxtTime,
		PanelBackpackBrawlHp,
		BtnBuffDetail1,
		BtnBuffDetail2,
		EventInfoPanelL,
		PanelOffsetL,
		TxtWeightNumSelf,
		PanelBackpackBrawlHp2,
		BtnBuffDetail3,
		BtnBuffDetail4,
		EventInfoPanelR,
		PanelOffsetR,
		TxtWeightNumOpponent,
		TogPause,
		BtnSpeed,
		TogDetail,
		PanelInfo,
		PanelTiredTips,
		BtnCloseMask,
		BackpackBrawlTips,
		BtnRecoverByRoundSettle,
		BtnNextRoundInHideByRoundSettle,
		BtnLeaveInHideByRoundSettle
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__27 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DangoBrawlMainBattlePanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0393: Unknown result type (might be due to invalid IL or missing references)
			//IL_0398: Unknown result type (might be due to invalid IL or missing references)
			//IL_039f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_019f: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0202: Unknown result type (might be due to invalid IL or missing references)
			//IL_0207: Unknown result type (might be due to invalid IL or missing references)
			//IL_0222: Unknown result type (might be due to invalid IL or missing references)
			//IL_0227: Unknown result type (might be due to invalid IL or missing references)
			//IL_0243: Unknown result type (might be due to invalid IL or missing references)
			//IL_0248: Unknown result type (might be due to invalid IL or missing references)
			//IL_0264: Unknown result type (might be due to invalid IL or missing references)
			//IL_0269: Unknown result type (might be due to invalid IL or missing references)
			//IL_0284: Unknown result type (might be due to invalid IL or missing references)
			//IL_0289: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_02cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_02e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_0309: Unknown result type (might be due to invalid IL or missing references)
			//IL_030e: Unknown result type (might be due to invalid IL or missing references)
			//IL_032b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0330: Unknown result type (might be due to invalid IL or missing references)
			//IL_034d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0352: Unknown result type (might be due to invalid IL or missing references)
			//IL_0357: Unknown result type (might be due to invalid IL or missing references)
			//IL_035c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0360: Unknown result type (might be due to invalid IL or missing references)
			//IL_0365: Unknown result type (might be due to invalid IL or missing references)
			//IL_0379: Unknown result type (might be due to invalid IL or missing references)
			//IL_037a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DangoBrawlMainBattlePanel CS_0024_003C_003E8__locals65 = _003C_003E4__this;
			try
			{
				Awaiter val;
				UniTask val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_03ae;
					}
					val2 = ((BattleChildViewPanel)CS_0024_003C_003E8__locals65).OnBeforeStartAsync();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__27>(ref val, ref this);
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
				CS_0024_003C_003E8__locals65.SelfHpBar = new DangoBrawlHpBarItem(isSelf: true);
				CS_0024_003C_003E8__locals65.OpponentHpBar = new DangoBrawlHpBarItem(isSelf: false);
				CS_0024_003C_003E8__locals65.SpeedButton = new DangoBrawlPlayRateButton();
				CS_0024_003C_003E8__locals65.BattleLogPanel = new DangoBrawlBattleLogPanel();
				CS_0024_003C_003E8__locals65.BackpackSelf = new DangoBrawlBattleBackpackPanel();
				CS_0024_003C_003E8__locals65.BackpackOpponent = new DangoBrawlBattleBackpackPanel();
				CS_0024_003C_003E8__locals65.ItemTips = new DangoBrawlItemTipsBase();
				CS_0024_003C_003E8__locals65.ItemTips.SetMaskAttach(CS_0024_003C_003E8__locals65.GetButton(20));
				UUIButtonComponent? button = CS_0024_003C_003E8__locals65.GetButton(20);
				if (button != null)
				{
					UUIItem val3 = ((ULGUIBehaviour)button).RootUIComp.Get();
					if (val3 != null)
					{
						val3.SetUIActive(false);
					}
				}
				CS_0024_003C_003E8__locals65.BackpackSelf.OnItemClick = CS_0024_003C_003E8__locals65.OnSelfBackpackItemClick;
				CS_0024_003C_003E8__locals65.BackpackOpponent.OnItemClick = CS_0024_003C_003E8__locals65.OnOpponentBackpackItemClick;
				CS_0024_003C_003E8__locals65.SelfBuffListItem = new DangoBrawlBattleBuffListItem(EDangoBrawlBuffType.Buff);
				CS_0024_003C_003E8__locals65.SelfDeBuffListItem = new DangoBrawlBattleBuffListItem(EDangoBrawlBuffType.DeBuff);
				CS_0024_003C_003E8__locals65.OpponentBuffListItem = new DangoBrawlBattleBuffListItem(EDangoBrawlBuffType.Buff);
				CS_0024_003C_003E8__locals65.OpponentDeBuffListItem = new DangoBrawlBattleBuffListItem(EDangoBrawlBuffType.DeBuff);
				CS_0024_003C_003E8__locals65.SelfEventInfoPanel = new DangoBrawlEventInfoPanel();
				CS_0024_003C_003E8__locals65.NextRoundInHideButton = new ButtonItem();
				CS_0024_003C_003E8__locals65.LeaveInHideButton = new ButtonItem();
				val2 = UniTask.WhenAll(new UniTask[14]
				{
					CS_0024_003C_003E8__locals65.SelfHpBar.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals65.GetItem(3)).GetOwner()),
					CS_0024_003C_003E8__locals65.OpponentHpBar.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals65.GetItem(9)).GetOwner()),
					CS_0024_003C_003E8__locals65.SpeedButton.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals65.GetItem(16)).GetOwner()),
					CS_0024_003C_003E8__locals65.BattleLogPanel.CreateByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals65.GetItem(18)).GetOwner()),
					CS_0024_003C_003E8__locals65.BackpackSelf.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals65.GetItem(7)).GetOwner()),
					CS_0024_003C_003E8__locals65.BackpackOpponent.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals65.GetItem(13)).GetOwner()),
					CS_0024_003C_003E8__locals65.ItemTips.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals65.GetItem(21)).GetOwner()),
					CS_0024_003C_003E8__locals65.SelfBuffListItem.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals65.GetButton(4)).GetOwner()),
					CS_0024_003C_003E8__locals65.SelfDeBuffListItem.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals65.GetButton(5)).GetOwner()),
					CS_0024_003C_003E8__locals65.OpponentBuffListItem.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals65.GetButton(10)).GetOwner()),
					CS_0024_003C_003E8__locals65.OpponentDeBuffListItem.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals65.GetButton(11)).GetOwner()),
					CS_0024_003C_003E8__locals65.SelfEventInfoPanel.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals65.GetItem(6)).GetOwner()),
					CS_0024_003C_003E8__locals65.NextRoundInHideButton.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals65.GetItem(23)).GetOwner()),
					CS_0024_003C_003E8__locals65.LeaveInHideButton.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals65.GetItem(24)).GetOwner())
				});
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__27>(ref val, ref this);
					return;
				}
				goto IL_03ae;
				IL_03ae:
				val.GetResult();
				CS_0024_003C_003E8__locals65.NextRoundInHideButton.SetFunction((int _) =>
				{
					CS_0024_003C_003E8__locals65.OnClickedRoundSettleNextRound();
				});
				CS_0024_003C_003E8__locals65.LeaveInHideButton.SetFunction((int _) =>
				{
					CS_0024_003C_003E8__locals65.OnClickedRoundSettleLeave();
				});
				CS_0024_003C_003E8__locals65.LeaveInHideButton.SetLocalTextNew("DangoBrawlBattleUIText_061");
				CS_0024_003C_003E8__locals65.BattleLogPanel.SetUiActive(visibility: false);
				CS_0024_003C_003E8__locals65.ItemTips.SetTipsVisible(isVisible: false);
				CS_0024_003C_003E8__locals65.SelfEventInfoPanel.SetUiActive(visibility: false);
				CS_0024_003C_003E8__locals65.BindBuffDetailViewCallbacks();
				CS_0024_003C_003E8__locals65.SetRoundSettleHideButtonsVisible(visible: false);
				CS_0024_003C_003E8__locals65.LevelSequencePlayer = new LevelSequencePlayer(CS_0024_003C_003E8__locals65.RootItem);
				UUIExtendToggle extendToggle = CS_0024_003C_003E8__locals65.GetExtendToggle(15);
				if (extendToggle != null)
				{
					extendToggle.OnStateChange.Add((Action<EToggleState>)CS_0024_003C_003E8__locals65.OnTogglePause);
					extendToggle.CanExecuteChange.Bind((Func<bool>)CS_0024_003C_003E8__locals65.CanTogglePause);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRefreshBackpackThenCD_003Ed__39 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DangoBrawlMainBattlePanel _003C_003E4__this;

		public ActivityDangoBrawlData actData;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DangoBrawlMainBattlePanel dangoBrawlMainBattlePanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					dangoBrawlMainBattlePanel.IsBackpackLoading = true;
					UniTask val = UniTask.WhenAll(new UniTask[2]
					{
						dangoBrawlMainBattlePanel.BackpackSelf?.RefreshOnShow(actData?.BagpackData?.GetItemList()) ?? UniTask.CompletedTask,
						dangoBrawlMainBattlePanel.BackpackOpponent?.RefreshOnShow(actData?.OpponentBackPackServerData) ?? UniTask.CompletedTask
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshBackpackThenCD_003Ed__39>(ref val2, ref this);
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
				dangoBrawlMainBattlePanel.IsBackpackLoading = false;
				dangoBrawlMainBattlePanel.BackpackSelf?.RegisterTimerHandle();
				dangoBrawlMainBattlePanel.BackpackOpponent?.RegisterTimerHandle();
				dangoBrawlMainBattlePanel.BackpackSelf?.RestoreCdSnapshots();
				dangoBrawlMainBattlePanel.BackpackOpponent?.RestoreCdSnapshots();
				dangoBrawlMainBattlePanel.FlushPendingItemCdUpdate();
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
	private struct _003CRefreshEventInfoPanel_003Ed__38 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DangoBrawlMainBattlePanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00be: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DangoBrawlMainBattlePanel dangoBrawlMainBattlePanel = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00cd;
				}
				ActivityDangoBrawlController instance = ActivityDangoBrawlController.Instance;
				object obj;
				if (instance == null)
				{
					obj = null;
				}
				else
				{
					ActivityDangoBrawlData? myActivityData = instance.MyActivityData;
					if (myActivityData == null)
					{
						obj = null;
					}
					else
					{
						DangoBrawlInstBaseNotify? instBase = myActivityData.InstBase;
						obj = ((instBase != null) ? instBase.ActiveEventIds : null);
					}
				}
				RepeatedField<int> val2 = (RepeatedField<int>)obj;
				if (val2 != null && val2.Count != 0)
				{
					dangoBrawlMainBattlePanel.SelfEventInfoPanel?.SetUiActive(visibility: true);
					UniTask val3 = dangoBrawlMainBattlePanel.SelfEventInfoPanel.Refresh((IReadOnlyList<int>)val2);
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshEventInfoPanel_003Ed__38>(ref val, ref this);
						return;
					}
					goto IL_00cd;
				}
				dangoBrawlMainBattlePanel.SelfEventInfoPanel?.SetUiActive(visibility: false);
				goto end_IL_000e;
				IL_00cd:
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
	private struct _003CRequestFightOverFromHide_003Ed__87 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public bool needDirectEnterSettle;

		public bool isAdditionalRound;

		public DangoBrawlMainBattlePanel _003C_003E4__this;

		private DangoBrawlBattleManager _003Cmanager_003E5__2;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DangoBrawlMainBattlePanel dangoBrawlMainBattlePanel = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					_003Cmanager_003E5__2 = DangoBrawlModel.Instance.GetBattleManager();
					if (needDirectEnterSettle)
					{
						_003Cmanager_003E5__2?.SetForceEnterFinalState(force: true);
					}
					val = ActivityDangoBrawlController.Instance.RequestFightOver(isAdditionalRound).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CRequestFightOverFromHide_003Ed__87>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				if (!val.GetResult())
				{
					_003Cmanager_003E5__2?.SetForceEnterFinalState(force: false);
				}
				else
				{
					dangoBrawlMainBattlePanel.SetRoundSettleHideButtonsVisible(visible: false);
					CloseRoundSettleView();
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cmanager_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cmanager_003E5__2 = null;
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

	private const int TICK_INTERVAL = 20;

	private const int BACKPACK_GRID_SIZE = 88;

	private DangoBrawlHpBarItem? SelfHpBar;

	private DangoBrawlHpBarItem? OpponentHpBar;

	private DangoBrawlPlayRateButton? SpeedButton;

	private DangoBrawlBattleLogPanel? BattleLogPanel;

	private DangoBrawlBattleBackpackPanel? BackpackSelf;

	private DangoBrawlBattleBackpackPanel? BackpackOpponent;

	private DangoBrawlItemTipsBase? ItemTips;

	private ButtonItem? NextRoundInHideButton;

	private ButtonItem? LeaveInHideButton;

	private LevelSequencePlayer? LevelSequencePlayer;

	private DangoBrawlBattleBuffListItem? SelfBuffListItem;

	private DangoBrawlBattleBuffListItem? SelfDeBuffListItem;

	private DangoBrawlBattleBuffListItem? OpponentBuffListItem;

	private DangoBrawlBattleBuffListItem? OpponentDeBuffListItem;

	private DangoBrawlEventInfoPanel? SelfEventInfoPanel;

	private TimerHandle? FightingTickHandle;

	private bool IsBackpackLoading;

	private Dictionary<int, int>? PendingItemCdUpdate;

	private bool HasClosedBuffDetailOnFightOver;

	private bool CanEnterAdditionalRound;

	private bool IsAddRoundSettle;

	private bool IsLastRoundWin;

	private bool IsLastRound;

	protected override void OnRegisterComponent()
	{
		int num = 25;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (5, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIText));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (11, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (12, typeof(UUIItem));
		num2++;
		span[num2] = (13, typeof(UUIItem));
		num2++;
		span[num2] = (14, typeof(UUIText));
		num2++;
		span[num2] = (15, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (16, typeof(UUIItem));
		num2++;
		span[num2] = (17, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (18, typeof(UUIItem));
		num2++;
		span[num2] = (19, typeof(UUIItem));
		num2++;
		span[num2] = (20, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (21, typeof(UUIItem));
		num2++;
		span[num2] = (22, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (23, typeof(UUIItem));
		num2++;
		span[num2] = (24, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 8;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnClickedClose));
		num++;
		span2[num] = (4, new Action(OnClickedBuffDetail1));
		num++;
		span2[num] = (5, new Action(OnClickedBuffDetail2));
		num++;
		span2[num] = (10, new Action(OnClickedBuffDetail3));
		num++;
		span2[num] = (11, new Action(OnClickedBuffDetail4));
		num++;
		span2[num] = (17, new Action<EToggleState>(OnToggleDetail));
		num++;
		span2[num] = (20, new Action(OnClickedCloseMask));
		num++;
		span2[num] = (22, new Action(OnClickedRoundSettleRecover));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__27))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__27 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__27>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeDestroy()
	{
		if (LevelSequencePlayer != null)
		{
			LevelSequencePlayer = null;
		}
		Log.Instance.Info((ELogModule)348, (ELogAuthor)78, "[DangoBrawlMainBattlePanel] OnBeforeDestroy", default(ReadOnlySpan<(string, object)>));
		UUIExtendToggle extendToggle = GetExtendToggle(15);
		if (extendToggle != null)
		{
			extendToggle.OnStateChange.Remove((Action<EToggleState>)OnTogglePause);
			((FScriptDelegate)extendToggle.CanExecuteChange).Unbind();
		}
		if (FightingTickHandle != null)
		{
			DangoBrawlModel.Instance.GetBattleManager()?.UnregisterFightingTickCallback(FightingTickHandle);
			FightingTickHandle = null;
		}
	}

	protected override void OnBeforeShow()
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		DangoBrawlModel.Instance.GetBattleManager(needCheck: false)?.SetIsPause(value: false);
		UUIExtendToggle? extendToggle = GetExtendToggle(15);
		if (extendToggle != null)
		{
			extendToggle.SetToggleState((EToggleState)0, false, false, false);
		}
	}

	protected override void OnShowBattleChildViewPanel(bool isFirst)
	{
		RefreshInfoOnShow();
		OnBattleTimerInit();
		UUIItem? item = GetItem(19);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		SetRoundSettleHideButtonsVisible(visible: false);
	}

	protected override void OnHideBattleChildViewPanel()
	{
		RefreshInfoOnHide();
		HideAllTips();
		CloseBuffDetailViewIfOpen();
		SetRoundSettleHideButtonsVisible(visible: false);
		DangoBrawlModel.Instance.ResetPlayRate();
		if (FightingTickHandle != null)
		{
			DangoBrawlModel.Instance.GetBattleManager()?.UnregisterFightingTickCallback(FightingTickHandle);
			FightingTickHandle = null;
		}
	}

	protected override void AddEvents()
	{
		EventSystem.Instance.Add<bool, bool>(EEventName.OnDangoBrawlEntityCreate, OnDangoBrawlEntityCreate);
		EventSystem.Instance.Add(EEventName.OnDangoBrawlFightingTimerInit, (Action)OnBattleTimerInit);
		EventSystem.Instance.Add(EEventName.OnDangoBrawlFatigueFirstTriggered, (Action)OnFatigueFirstTriggered);
		EventSystem.Instance.Add<bool, bool>(EEventName.OnDangoBrawlBattleLogChanged, OnDangoBrawlBattleLogChanged);
		EventSystem.Instance.Add<BuffVisualDelta>(EEventName.OnDangoBrawlBattleBuffVisualCue, OnBuffVisualCue);
		EventSystem.Instance.Add<DangoBrawlDamageEvent, int>(EEventName.OnDangoBrawlDamageUiText, OnDamageUiText);
		EventSystem.Instance.Add<int, int>(EEventName.OnDangoBrawlItemCdUpdate, OnItemCdUpdate);
		EventSystem.Instance.Add<DangoBrawlItemUIEffectData>(EEventName.OnDangoBrawlItemUIEffectShow, OnItemUIEffectShow);
		EventSystem.Instance.Add<int, int>(EEventName.OnDangoBrawlWeaponStop, OnWeaponStop);
		EventSystem.Instance.Add(EEventName.OnDangoBrawlRoundSettleStateChanged, (Delegate)new Action<bool>(OnRoundSettleUiStateChanged));
		EventSystem.Instance.Add(EEventName.OnDangoBrawlRoundSettleClosed, (Action)OnRoundSettleClosed);
	}

	protected override void RemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.OnDangoBrawlEntityCreate, (Delegate)new Action<bool, bool>(OnDangoBrawlEntityCreate));
		EventSystem.Instance.Remove(EEventName.OnDangoBrawlFightingTimerInit, (Action)OnBattleTimerInit);
		EventSystem.Instance.Remove(EEventName.OnDangoBrawlFatigueFirstTriggered, (Action)OnFatigueFirstTriggered);
		EventSystem.Instance.Remove(EEventName.OnDangoBrawlBattleLogChanged, (Delegate)new Action<bool, bool>(OnDangoBrawlBattleLogChanged));
		EventSystem.Instance.Remove<BuffVisualDelta>(EEventName.OnDangoBrawlBattleBuffVisualCue, OnBuffVisualCue);
		EventSystem.Instance.Remove<DangoBrawlDamageEvent, int>(EEventName.OnDangoBrawlDamageUiText, OnDamageUiText);
		EventSystem.Instance.Remove<int, int>(EEventName.OnDangoBrawlItemCdUpdate, OnItemCdUpdate);
		EventSystem.Instance.Remove<DangoBrawlItemUIEffectData>(EEventName.OnDangoBrawlItemUIEffectShow, OnItemUIEffectShow);
		EventSystem.Instance.Remove<int, int>(EEventName.OnDangoBrawlWeaponStop, OnWeaponStop);
		EventSystem.Instance.Remove(EEventName.OnDangoBrawlRoundSettleStateChanged, (Delegate)new Action<bool>(OnRoundSettleUiStateChanged));
		EventSystem.Instance.Remove(EEventName.OnDangoBrawlRoundSettleClosed, (Action)OnRoundSettleClosed);
	}

	protected void RefreshInfoOnShow()
	{
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		HideAllTips();
		DangoBrawlBattleManager battleManager = DangoBrawlModel.Instance.GetBattleManager(needCheck: false);
		if (battleManager != null)
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(1), "DangoBrawlGeneral_1008", new _003C_003Ez__ReadOnlySingleElementList<object>(battleManager.Round));
			SelfHpBar?.RefreshBind();
			OpponentHpBar?.RefreshBind();
			SpeedButton?.RefreshPlayRateShow();
			ActivityDangoBrawlData activityDangoBrawlData = ActivityDangoBrawlController.Instance?.MyActivityData;
			int valueOrDefault = (activityDangoBrawlData?.BagpackData?.GetCurrentWeight()).GetValueOrDefault();
			int curCost = ((activityDangoBrawlData?.OpponentBackPackServerData != null) ? DangoBrawlUtil.GetBackpackCurCost(activityDangoBrawlData.OpponentBackPackServerData) : 0);
			UUIText? text = GetText(8);
			if (text != null)
			{
				text.SetText(BuildWeightText(valueOrDefault, isSelf: true), true);
			}
			UUIText? text2 = GetText(14);
			if (text2 != null)
			{
				text2.SetText(BuildWeightText(curCost, isSelf: false), true);
			}
			UUIExtendToggle? extendToggle = GetExtendToggle(17);
			if (extendToggle != null)
			{
				extendToggle.SetToggleState((EToggleState)0, false, false, false);
			}
			BattleLogPanel?.OnShowInit();
			HasClosedBuffDetailOnFightOver = false;
			RestoreBuffListOnShow();
			UniTaskExtensions.Forget(RefreshBackpackThenCD(activityDangoBrawlData));
		}
	}

	private void RestoreBuffListOnShow()
	{
		DangoBrawlBattleReportPlayer dangoBrawlBattleReportPlayer = DangoBrawlModel.Instance.GetBattleManager(needCheck: false)?.BattleReportPlayer;
		List<BuffInfo> buffs = ((dangoBrawlBattleReportPlayer != null) ? dangoBrawlBattleReportPlayer.BuffManager.GetCurrentBuffs(isSelf: true) : new List<BuffInfo>());
		List<BuffInfo> buffs2 = ((dangoBrawlBattleReportPlayer != null) ? dangoBrawlBattleReportPlayer.BuffManager.GetCurrentBuffs(isSelf: false) : new List<BuffInfo>());
		SelfBuffListItem?.RestoreFromSnapshot(buffs);
		SelfDeBuffListItem?.RestoreFromSnapshot(buffs);
		OpponentBuffListItem?.RestoreFromSnapshot(buffs2);
		OpponentDeBuffListItem?.RestoreFromSnapshot(buffs2);
	}

	private void CloseBuffDetailViewIfOpen()
	{
		if (UiManager.Instance.IsViewOpen(EUiViewName.DangoBrawlBuffDetailView))
		{
			UiManager.Instance.CloseView(EUiViewName.DangoBrawlBuffDetailView);
		}
	}

	private void TryCloseBuffDetailOnFightOver()
	{
		if (!HasClosedBuffDetailOnFightOver && DangoBrawlModel.Instance.GetBattleManager()?.BattleReportPlayer?.IsFightOver() == true)
		{
			HasClosedBuffDetailOnFightOver = true;
			CloseBuffDetailViewIfOpen();
		}
	}

	[AsyncStateMachine(typeof(_003CRefreshEventInfoPanel_003Ed__38))]
	private UniTask RefreshEventInfoPanel()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshEventInfoPanel_003Ed__38 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshEventInfoPanel_003Ed__38>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRefreshBackpackThenCD_003Ed__39))]
	private UniTask RefreshBackpackThenCD(ActivityDangoBrawlData? actData)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshBackpackThenCD_003Ed__39 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.actData = actData;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshBackpackThenCD_003Ed__39>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void FlushPendingItemCdUpdate()
	{
		if (PendingItemCdUpdate == null)
		{
			return;
		}
		foreach (KeyValuePair<int, int> item in PendingItemCdUpdate)
		{
			OnItemCdUpdate(item.Key, item.Value);
		}
		PendingItemCdUpdate = null;
	}

	private void RefreshInfoOnHide()
	{
		DangoBrawlBattleManager? battleManager = DangoBrawlModel.Instance.GetBattleManager(needCheck: false);
		if (battleManager == null || battleManager.GetBattleFsm()?.GetCurrentStateType() != EDangoBrawlFsmState.FightingState)
		{
			BackpackSelf?.ClearCdSnapshots();
			BackpackOpponent?.ClearCdSnapshots();
		}
		else if (!IsBackpackLoading)
		{
			BackpackSelf?.CaptureCdSnapshots();
			BackpackOpponent?.CaptureCdSnapshots();
		}
		BackpackSelf?.UnRegisterTimerHandle();
		BackpackOpponent?.UnRegisterTimerHandle();
	}

	private string BuildWeightText(int curCost, bool isSelf)
	{
		int value = ((DangoBrawlModel.Instance.GetBattleManager()?.GetEntity(isSelf))?.GetComponent<DangoAttributeComponent>())?.GetAttribute(2) ?? 0;
		return $"{curCost}/{value}";
	}

	private void BindBuffDetailViewCallbacks()
	{
		SelfBuffListItem.OnOpenDetailView = OnSelfOpenBuffDetailView;
		SelfDeBuffListItem.OnOpenDetailView = OnSelfOpenBuffDetailView;
		OpponentBuffListItem.OnOpenDetailView = OnOpponentOpenBuffDetailView;
		OpponentDeBuffListItem.OnOpenDetailView = OnOpponentOpenBuffDetailView;
	}

	private void OpenBuffDetailView(EDangoBrawlBuffDetailSide side, EDangoBrawlBuffType jumpType, int selectId)
	{
		DangoBrawlBuffDetailViewOpenData param = CreateBuffDetailOpenData(side, jumpType, selectId);
		UiManager.Instance.OpenView(EUiViewName.DangoBrawlBuffDetailView, param);
	}

	private DangoBrawlBuffDetailViewOpenData CreateBuffDetailOpenData(EDangoBrawlBuffDetailSide initialSide, EDangoBrawlBuffType jumpType, int selectedConfigId)
	{
		return new DangoBrawlBuffDetailViewOpenData
		{
			InitialSide = initialSide,
			JumpBuffType = jumpType,
			SelectedConfigId = selectedConfigId,
			SelfSide = BuildSideDetailData(EDangoBrawlBuffDetailSide.Self, initialSide, jumpType, selectedConfigId),
			OpponentSide = BuildSideDetailData(EDangoBrawlBuffDetailSide.Opponent, initialSide, jumpType, selectedConfigId)
		};
	}

	private DangoBrawlBuffSideDetailData BuildSideDetailData(EDangoBrawlBuffDetailSide targetSide, EDangoBrawlBuffDetailSide initialSide, EDangoBrawlBuffType jumpType, int selectedConfigId)
	{
		bool flag = targetSide == EDangoBrawlBuffDetailSide.Self;
		DangoBrawlBattleBuffListItem dangoBrawlBattleBuffListItem = (flag ? SelfBuffListItem : OpponentBuffListItem);
		DangoBrawlBattleBuffListItem? dangoBrawlBattleBuffListItem2 = (flag ? SelfDeBuffListItem : OpponentDeBuffListItem);
		bool flag2 = initialSide == targetSide;
		int selectId = ((flag2 && jumpType == EDangoBrawlBuffType.Buff) ? selectedConfigId : 0);
		int selectId2 = ((flag2 && jumpType == EDangoBrawlBuffType.DeBuff) ? selectedConfigId : 0);
		List<DangoBrawlBattleBuffDetailItemData> list = dangoBrawlBattleBuffListItem.BuildBuffDetailDataList(selectId);
		List<DangoBrawlBattleBuffDetailItemData> list2 = dangoBrawlBattleBuffListItem2.BuildBuffDetailDataList(selectId2);
		List<DangoBrawlBattleBuffDetailItemData> list3 = new List<DangoBrawlBattleBuffDetailItemData>(list.Count + list2.Count);
		list3.AddRange(list);
		list3.AddRange(list2);
		NoLinq.SortStable<DangoBrawlBattleBuffDetailItemData>(list3, (Comparison<DangoBrawlBattleBuffDetailItemData>)((DangoBrawlBattleBuffDetailItemData left, DangoBrawlBattleBuffDetailItemData right) => left.BaseData.SortIndex.CompareTo(right.BaseData.SortIndex)));
		(string, string) tuple = BuildRoleSideInfo(flag);
		return new DangoBrawlBuffSideDetailData
		{
			RoleNameKey = tuple.Item1,
			RoleIcon = tuple.Item2,
			BuffDetailDataList = list3
		};
	}

	private (string RoleNameKey, string RoleIcon) BuildRoleSideInfo(bool isSelf)
	{
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		DangoBrawlBattleManager battleManager = DangoBrawlModel.Instance.GetBattleManager();
		if (battleManager == null)
		{
			return (RoleNameKey: string.Empty, RoleIcon: string.Empty);
		}
		int dangoId = battleManager.GetDangoId(isSelf);
		if (isSelf)
		{
			Nullable roleConfigById = DangoBrawlConfig.Instance.GetRoleConfigById(dangoId);
			if (!roleConfigById.HasValue)
			{
				return (RoleNameKey: string.Empty, RoleIcon: string.Empty);
			}
			DangoBrawlRole value = roleConfigById.Value;
			string name = value.Name;
			value = roleConfigById.Value;
			return (RoleNameKey: name, RoleIcon: value.RoleBuffIcon);
		}
		Nullable opponentConfigById = DangoBrawlConfig.Instance.GetOpponentConfigById(dangoId);
		if (!opponentConfigById.HasValue)
		{
			return (RoleNameKey: string.Empty, RoleIcon: string.Empty);
		}
		DangoBrawlOpponent value2 = opponentConfigById.Value;
		string name2 = value2.Name;
		value2 = opponentConfigById.Value;
		return (RoleNameKey: name2, RoleIcon: value2.RoleBuffIcon);
	}

	private DangoBrawlBattleBuffListItem? ResolveBuffListItem(BuffVisualDelta delta)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		DangoBrawlBattleManager battleManager = DangoBrawlModel.Instance.GetBattleManager();
		if (battleManager == null)
		{
			return null;
		}
		bool isSelfByFighterUid = battleManager.GetIsSelfByFighterUid(delta.TargetFighterUId);
		Nullable buffConfigById = DangoBrawlConfig.Instance.GetBuffConfigById(delta.BuffConfigId);
		if (!buffConfigById.HasValue)
		{
			return null;
		}
		DangoBrawlBuff value = buffConfigById.Value;
		bool flag = value.BuffType == 2;
		if (isSelfByFighterUid)
		{
			if (!flag)
			{
				return SelfBuffListItem;
			}
			return SelfDeBuffListItem;
		}
		if (!flag)
		{
			return OpponentBuffListItem;
		}
		return OpponentDeBuffListItem;
	}

	private void OnClickedClose()
	{
		if (DangoBrawlModel.Instance.GetBattleManager()?.GetBattleFsm()?.GetCurrentStateType() == EDangoBrawlFsmState.RoundSettle)
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("DangoBrawlGeneral_1028");
		}
		else
		{
			UiManager.Instance.OpenView(EUiViewName.DangoBrawlPauseView, EDangoBrawlPauseViewFrom.BattlePanel);
		}
	}

	private void OnClickedBuffDetail1()
	{
	}

	private void OnClickedBuffDetail2()
	{
	}

	private void OnClickedSpecItemL()
	{
	}

	private void OnClickedBuffDetail3()
	{
	}

	private void OnClickedBuffDetail4()
	{
	}

	private void OnClickedSpecItemR()
	{
	}

	private void OnTogglePause(EToggleState state)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Invalid comparison between Unknown and I4
		DangoBrawlModel.Instance.GetBattleManager()?.SetIsPause((int)state == 1);
	}

	private bool CanTogglePause()
	{
		DangoBrawlBattleManager battleManager = DangoBrawlModel.Instance.GetBattleManager();
		if (battleManager == null)
		{
			return false;
		}
		DangoBrawlFsm? battleFsm = battleManager.GetBattleFsm();
		bool flag = battleFsm != null && battleFsm.GetCurrentStateType() == EDangoBrawlFsmState.FightingState;
		bool flag2 = battleManager.BattleReportPlayer?.IsFightOver() ?? false;
		if (flag)
		{
			return !flag2;
		}
		return false;
	}

	private void OnToggleDetail(EToggleState state)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Invalid comparison between Unknown and I4
		BattleLogPanel?.SetActiveByToggle((int)state == 1);
	}

	private void OnClickedCloseMask()
	{
		HideAllTips();
	}

	private void OnSelfBackpackItemClick(UUIItem gridItem, DangoBrawlBackpackItemData itemData)
	{
		BackpackOpponent?.ClearItemSelected();
		RefreshBackpackItemTips(gridItem, itemData);
	}

	private void OnOpponentBackpackItemClick(UUIItem gridItem, DangoBrawlBackpackItemData itemData)
	{
		BackpackSelf?.ClearItemSelected();
		RefreshBackpackItemTips(gridItem, itemData);
	}

	private void RefreshBackpackItemTips(UUIItem gridItem, DangoBrawlBackpackItemData itemData)
	{
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		ItemTips?.Refresh(new DangoBrawlItemTipsData
		{
			ItemId = itemData.MyConfigId,
			From = EDangoBrawlItemTipsFrom.Battle,
			ShowCombine = false,
			GridItem = gridItem,
			GridSize = 88f,
			OperationMode = EDangoBrawlTipsOperationMode.Selected,
			ItemLeftTopPos = itemData.MyLeftTopPos
		});
		ItemTips?.SetTipsVisible(isVisible: true);
	}

	private void HideAllTips()
	{
		ItemTips?.SetTipsVisible(isVisible: false);
		SelfEventInfoPanel?.HideTips();
		BackpackSelf?.ClearItemSelected();
		BackpackOpponent?.ClearItemSelected();
	}

	private void OnDangoBrawlEntityCreate(bool selfCreate, bool opponentCreate)
	{
		if (selfCreate)
		{
			SelfHpBar?.RefreshBind();
		}
		if (opponentCreate)
		{
			OpponentHpBar?.RefreshBind();
		}
	}

	private void OnFatigueFirstTriggered()
	{
		UUIItem? item = GetItem(19);
		if (item != null)
		{
			item.SetUIActive(true);
		}
		SelfHpBar?.OnBeginFatigue();
		OpponentHpBar?.OnBeginFatigue();
		LevelSequencePlayer.PlayLevelSequenceByName("TiredTips");
	}

	private void OnDangoBrawlBattleLogChanged(bool isSelf, bool isHeal)
	{
		BattleLogPanel?.RefreshOnEmit(isSelf, isHeal);
	}

	private void OnBattleTimerInit()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected Obj, but got Unknown
		DangoBrawlBattleManager battleManager = DangoBrawlModel.Instance.GetBattleManager(needCheck: false);
		if (battleManager != null && FightingTickHandle == null)
		{
			FightingTickHandle = battleManager.RegisterFightingTickCallback(OnTickFighting, 20f);
		}
	}

	private void OnTickFighting(float delta)
	{
		DangoBrawlFightingClock dangoBrawlFightingClock = DangoBrawlModel.Instance.GetBattleManager()?.FightingClock;
		if (dangoBrawlFightingClock == null)
		{
			return;
		}
		if (DangoBrawlModel.Instance.GetBattleManager()?.BattleReportPlayer?.IsFightOver() == true)
		{
			TryCloseBuffDetailOnFightOver();
			return;
		}
		string text = ((int)Math.Floor(dangoBrawlFightingClock.Elapsed / 1000f)).ToString().PadLeft(2, '0');
		UUIText? text2 = GetText(2);
		if (text2 != null)
		{
			text2.SetText(text, true);
		}
	}

	private void OnBuffVisualCue(BuffVisualDelta visualDelta)
	{
		ResolveBuffListItem(visualDelta)?.Refresh(visualDelta);
	}

	private void OnDamageUiText(DangoBrawlDamageEvent evt, int uiDamageConfigId)
	{
		if (evt.SourceItemUid == 0)
		{
			if (evt.Source != EDangoBrawlDamageSource.BuffGain)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray3<(string, object)> buffer = default;
				buffer[0] = ("source", evt.Source);
				buffer[1] = ("uiDamageConfigId", uiDamageConfigId);
				buffer[2] = ("targetFighterUid", evt.TargetFighterUid);
				instance.Error((ELogModule)348, (ELogAuthor)78, "[OnDamageUiText] UI飘字缺少来源道具 UID(SourceItemUid=0)，无法定位 UIItem", (ReadOnlySpan<(string, object)>)buffer);
			}
		}
		else
		{
			DangoBrawlBattleManager battleManager = DangoBrawlModel.Instance.GetBattleManager();
			if (battleManager != null)
			{
				bool isSelfByFighterUid = battleManager.GetIsSelfByFighterUid(evt.SourceFighterUid);
				EDangoBrawlDamageSource source = evt.Source;
				bool flag = (uint)(source - 4) <= 3u;
				bool isCure = flag;
				(isSelfByFighterUid ? BackpackSelf : BackpackOpponent)?.ShowItemDamageText(evt.SourceItemUid, uiDamageConfigId, isSelfByFighterUid, evt.Value, evt.IsCrit, isCure);
			}
		}
	}

	private void OnItemCdUpdate(int itemUid, int nextReadyMs)
	{
		if (DangoBrawlUtil.IsBagItemByUid(itemUid))
		{
			return;
		}
		if (IsBackpackLoading)
		{
			if (PendingItemCdUpdate == null)
			{
				PendingItemCdUpdate = new Dictionary<int, int>();
			}
			PendingItemCdUpdate[itemUid] = nextReadyMs;
			return;
		}
		bool num = BackpackSelf?.OnItemCdUpdate(itemUid, nextReadyMs) ?? false;
		bool flag = BackpackOpponent?.OnItemCdUpdate(itemUid, nextReadyMs) ?? false;
		if (!num && !flag)
		{
			Log.Instance.Error((ELogModule)348, (ELogAuthor)78, "[OnItemCdUpdate] 未找到对应道具 UID", new ReadOnlySpan<(string, object)>(("itemUid", (object)itemUid)));
		}
	}

	private void OnWeaponStop(int itemUid, int stopMs)
	{
		bool num = BackpackSelf?.OnWeaponStop(itemUid, stopMs) ?? false;
		bool flag = BackpackOpponent?.OnWeaponStop(itemUid, stopMs) ?? false;
		if (!num && !flag)
		{
			Log.Instance.Error((ELogModule)348, (ELogAuthor)78, "[OnWeaponStop] 未找到对应道具 UID", new ReadOnlySpan<(string, object)>(("itemUid", (object)itemUid)));
		}
	}

	private void OnItemUIEffectShow(DangoBrawlItemUIEffectData data)
	{
		bool num = BackpackSelf?.OnItemEffectShow(data) ?? false;
		bool flag = BackpackOpponent?.OnItemEffectShow(data) ?? false;
		if (!num && !flag)
		{
			Log.Instance.Error((ELogModule)348, (ELogAuthor)78, "[OnItemUIEffectShow] 未找到对应道具 UID", new ReadOnlySpan<(string, object)>(("itemUid", (object)data.ItemUId)));
		}
	}

	private void OnSelfOpenBuffDetailView(EDangoBrawlBuffType type, int id)
	{
		OpenBuffDetailView(EDangoBrawlBuffDetailSide.Self, type, id);
	}

	private void OnOpponentOpenBuffDetailView(EDangoBrawlBuffType type, int id)
	{
		OpenBuffDetailView(EDangoBrawlBuffDetailSide.Opponent, type, id);
	}

	public UUIItem? GetTogDetailItem()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		UUIExtendToggle? extendToggle = GetExtendToggle(17);
		if (extendToggle == null)
		{
			return null;
		}
		return ((ULGUIBehaviour)extendToggle).RootUIComp.Get();
	}

	private void OnRoundSettleUiStateChanged(bool show)
	{
		if (!show)
		{
			RefreshRoundSettleHideFlags();
		}
		SetRoundSettleHideButtonsVisible(!show);
	}

	private void OnRoundSettleClosed()
	{
		SetRoundSettleHideButtonsVisible(visible: false);
	}

	private void SetRoundSettleHideButtonsVisible(bool visible)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		UUIButtonComponent? button = GetButton(22);
		if (button != null)
		{
			UUIItem val = ((ULGUIBehaviour)button).RootUIComp.Get();
			if (val != null)
			{
				val.SetUIActive(visible);
			}
		}
		NextRoundInHideButton?.SetUiActive(visible);
		bool flag = IsAddRoundSettle || CanEnterAdditionalRound;
		bool uiActive = (visible & flag) && !IsLastRound;
		LeaveInHideButton?.SetUiActive(uiActive);
		if (visible)
		{
			RefreshNextRoundInHideButtonText();
		}
	}

	private void RefreshNextRoundInHideButtonText()
	{
		string textId = "DangoBrawlBattleUIText_059";
		if (IsLastRoundWin)
		{
			textId = "DangoBrawlBattleUIText_061";
		}
		else if (CanEnterAdditionalRound)
		{
			textId = "DangoBrawlBattleUIText_060";
		}
		NextRoundInHideButton?.SetLocalTextNew(textId);
	}

	private void RefreshRoundSettleHideFlags()
	{
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		DangoBrawlBattleManager battleManager = DangoBrawlModel.Instance.GetBattleManager();
		DangoBrawlInstBaseNotify val = ActivityDangoBrawlController.Instance.MyActivityData?.InstBase;
		Nullable challengeConfigById = DangoBrawlConfig.Instance.GetChallengeConfigById((val != null) ? val.ChallengeId : 0);
		bool valueOrDefault = battleManager?.IsWin == true;
		int num = ((val != null) ? val.WinCount : 0);
		int num2 = ((val != null) ? val.LoseCount : 0);
		int num3;
		DangoBrawlChallenge valueOrDefault2;
		if (!challengeConfigById.HasValue)
		{
			num3 = 0;
		}
		else
		{
			valueOrDefault2 = challengeConfigById.GetValueOrDefault();
			num3 = valueOrDefault2.AdditionRound;
		}
		int num4 = num3;
		int num5;
		if (!challengeConfigById.HasValue)
		{
			num5 = 0;
		}
		else
		{
			valueOrDefault2 = challengeConfigById.GetValueOrDefault();
			num5 = valueOrDefault2.WinCount;
		}
		int num6 = num5;
		int num7;
		if (!challengeConfigById.HasValue)
		{
			num7 = 0;
		}
		else
		{
			valueOrDefault2 = challengeConfigById.GetValueOrDefault();
			num7 = valueOrDefault2.HpCount;
		}
		int num8 = num7;
		int num9 = (valueOrDefault ? (num + 1) : num);
		int num10 = (valueOrDefault ? num2 : (num2 + 1));
		bool flag = num9 >= num6;
		bool flag2 = num >= num6 && num4 > 0;
		IsAddRoundSettle = flag & flag2;
		bool flag3 = flag && !flag2;
		CanEnterAdditionalRound = (num4 > 0) & flag3;
		IsLastRoundWin = valueOrDefault && num9 >= num6 + num4;
		IsLastRound = IsLastRoundWin || num10 >= num8 || (battleManager?.IsFinalRound() ?? false);
	}

	private void OnClickedRoundSettleRecover()
	{
		EventSystem.Instance.Emit(EEventName.OnDangoBrawlRoundSettleRecover);
	}

	private void OnClickedRoundSettleNextRound()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		if (CanEnterAdditionalRound)
		{
			ShowConfirmBoxToAdditionalRound();
		}
		else
		{
			UniTaskExtensions.Forget(RequestFightOverFromHide());
		}
	}

	private void OnClickedRoundSettleLeave()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		if (CanEnterAdditionalRound || IsLastRoundWin)
		{
			UniTaskExtensions.Forget(RequestFightOverFromHide());
		}
		else
		{
			ShowConfirmBoxToFinalSettle();
		}
	}

	private void ShowConfirmBoxToAdditionalRound()
	{
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.DangoBrawlEnterAdditionalConfirm);
		confirmBoxDataNew.IsEscViewTriggerCallBack = false;
		confirmBoxDataNew.FunctionMap[2] = () =>
		{
			//IL_0003: Unknown result type (might be due to invalid IL or missing references)
			UniTaskExtensions.Forget(RequestFightOverFromHide(isAdditionalRound: true));
		};
		ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
	}

	private void ShowConfirmBoxToFinalSettle()
	{
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.DangoBrawlEnterFinalSettleConfirm);
		confirmBoxDataNew.IsEscViewTriggerCallBack = false;
		confirmBoxDataNew.FunctionMap[2] = () =>
		{
			//IL_0003: Unknown result type (might be due to invalid IL or missing references)
			UniTaskExtensions.Forget(RequestFightOverFromHide(isAdditionalRound: false, needDirectEnterSettle: true));
		};
		ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
	}

	[AsyncStateMachine(typeof(_003CRequestFightOverFromHide_003Ed__87))]
	private UniTask RequestFightOverFromHide(bool isAdditionalRound = false, bool needDirectEnterSettle = false)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestFightOverFromHide_003Ed__87 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.isAdditionalRound = isAdditionalRound;
		obj.needDirectEnterSettle = needDirectEnterSettle;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestFightOverFromHide_003Ed__87>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private static void CloseRoundSettleView()
	{
		bool valueOrDefault = DangoBrawlModel.Instance.GetBattleManager()?.IsWin == true;
		UiManager.Instance.CloseView(valueOrDefault ? EUiViewName.DangoBrawlRoundSuccessSettleView : EUiViewName.DangoBrawlRoundFailureSettleView);
	}
}
