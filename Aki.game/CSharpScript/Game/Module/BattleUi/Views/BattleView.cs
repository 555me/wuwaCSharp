using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.BattleUi.BattleViewDynamicUI;
using CSharpScript.Game.Module.BattleUiSet;
using CSharpScript.Game.Module.PhoneMessage.View;
using CSharpScript.Game.Module.SkillButtonUi;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class BattleView : UiTickViewBase
{
	private enum EChildType
	{
		BossStatePanel = 0,
		MissionPanel = 1,
		FormationPanel = 2,
		SkillButtonPanel = 3,
		BottomPanel = 4,
		TopPanel = 5,
		CenterPanel = 6,
		ChatPanel = 7,
		FullScreenPanel = 8,
		PositionPanel = 9,
		OnlineInstanceDungeonDeathPanel = 10,
		ScorePanel = 11,
		PureModeRootItem = 14,
		PureModeItem = 15,
		PureModeButton = 16
	}

	private enum EDesktopChildType
	{
		GamepadFormationPanel = 12,
		GamepadSkillButtonPanel
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003C_003CInputControllerChange_003Eg__Invoke_007C81_0_003Ed : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BattleView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BattleView battleView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = battleView.CreateGamepadPanelInner();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003CInputControllerChange_003Eg__Invoke_007C81_0_003Ed>(ref val2, ref this);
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
				if (!battleView.IsDestroyOrDestroying)
				{
					battleView.GamepadFormationPanel.ShowBattleChildViewPanel();
					battleView.GamepadFormationPanel.RefreshOnDelayShow();
					battleView.GamepadSkillButtonPanel.ShowBattleChildViewPanel();
					battleView.FormationUnitNodeHandle?.OnInputControllerChange(battleView.FormationPanel, battleView.GamepadFormationPanel);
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
	private struct _003C_003CInputControllerChange_003Eg__Invoke_007C81_1_003Ed : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BattleView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BattleView battleView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = battleView.CreateKeyBoardPanelInner();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003CInputControllerChange_003Eg__Invoke_007C81_1_003Ed>(ref val2, ref this);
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
				if (!battleView.IsDestroyOrDestroying)
				{
					battleView.FormationPanel.ShowBattleChildViewPanel();
					battleView.FormationPanel.RefreshOnDelayShow();
					battleView.SkillButtonPanel.ShowBattleChildViewPanel();
					battleView.FormationUnitNodeHandle?.OnInputControllerChange(battleView.FormationPanel, battleView.GamepadFormationPanel);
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
	private struct _003CCreateGamepadPanel_003Ed__31 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BattleView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BattleView battleView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00a8;
				}
				if (!Info.Instance.IsInGamepad())
				{
					UUIItem? item = battleView.GetItem(12);
					if (item != null)
					{
						item.SetUIActive(false);
					}
					UUIItem? item2 = battleView.GetItem(13);
					if (item2 != null)
					{
						item2.SetUIActive(false);
					}
				}
				else if (!battleView.IsGamepadPanelCreated)
				{
					UniTask val2 = battleView.CreateGamepadPanelInner();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateGamepadPanel_003Ed__31>(ref val, ref this);
						return;
					}
					goto IL_00a8;
				}
				goto end_IL_000e;
				IL_00a8:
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
	private struct _003CCreateGamepadPanelInner_003Ed__32 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BattleView _003C_003E4__this;

		private Awaiter<FormationPanel> _003C_003Eu__1;

		private Awaiter<GamepadSkillButtonPanel> _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BattleView battleView = _003C_003E4__this;
			try
			{
				Awaiter<GamepadSkillButtonPanel> val;
				Awaiter<FormationPanel> val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0108;
					}
					SkillButtonUiModel.Instance.GamepadData?.RefreshButtonData();
					battleView.IsGamepadPanelCreated = true;
					val2 = battleView.NewBattleChildViewPanel<FormationPanel>(12, bTick: true, EBattleUiChild.GamepadFormation).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<FormationPanel>, _003CCreateGamepadPanelInner_003Ed__32>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				FormationPanel result = val2.GetResult();
				battleView.GamepadFormationPanel = result;
				battleView.GamepadFormationPanel.SetIsGamepad();
				val = battleView.NewBattleChildViewPanel<GamepadSkillButtonPanel>(13, bTick: true, EBattleUiChild.GamepadSkillButton).GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__2 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<GamepadSkillButtonPanel>, _003CCreateGamepadPanelInner_003Ed__32>(ref val, ref this);
					return;
				}
				goto IL_0108;
				IL_0108:
				GamepadSkillButtonPanel result2 = val.GetResult();
				battleView.GamepadSkillButtonPanel = result2;
				if (battleView.IsPureModeOpen)
				{
					battleView.GamepadFormationPanel.RefreshPureMode(isOpen: true);
					battleView.GamepadSkillButtonPanel.RefreshPureMode(isOpen: true);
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
	private struct _003CCreateKeyBoardPanel_003Ed__29 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BattleView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BattleView battleView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00a6;
				}
				if (Info.Instance.IsInGamepad())
				{
					UUIItem? item = battleView.GetItem(2);
					if (item != null)
					{
						item.SetUIActive(false);
					}
					UUIItem? item2 = battleView.GetItem(3);
					if (item2 != null)
					{
						item2.SetUIActive(false);
					}
				}
				else if (!battleView.IsKeyboardPanelCreated)
				{
					UniTask val2 = battleView.CreateKeyBoardPanelInner();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateKeyBoardPanel_003Ed__29>(ref val, ref this);
						return;
					}
					goto IL_00a6;
				}
				goto end_IL_000e;
				IL_00a6:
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
	private struct _003CCreateKeyBoardPanelInner_003Ed__30 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BattleView _003C_003E4__this;

		private Awaiter<FormationPanel> _003C_003Eu__1;

		private Awaiter<SkillButtonPanel> _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BattleView battleView = _003C_003E4__this;
			try
			{
				Awaiter<SkillButtonPanel> val;
				Awaiter<FormationPanel> val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_00e5;
					}
					battleView.IsKeyboardPanelCreated = true;
					val2 = battleView.NewBattleChildViewPanel<FormationPanel>(2, bTick: true, EBattleUiChild.Formation).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<FormationPanel>, _003CCreateKeyBoardPanelInner_003Ed__30>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				FormationPanel result = val2.GetResult();
				battleView.FormationPanel = result;
				val = battleView.NewBattleChildViewPanel<SkillButtonPanel>(3, bTick: true, EBattleUiChild.SkillButton).GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__2 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<SkillButtonPanel>, _003CCreateKeyBoardPanelInner_003Ed__30>(ref val, ref this);
					return;
				}
				goto IL_00e5;
				IL_00e5:
				SkillButtonPanel result2 = val.GetResult();
				battleView.SkillButtonPanel = result2;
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
	private struct _003CGetTopPanelEntitySequenceButtonRootAsync_003Ed__120 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<UUIItem> _003C_003Et__builder;

		public BattleView _003C_003E4__this;

		private Awaiter<UUIItem?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BattleView battleView = _003C_003E4__this;
			UUIItem result;
			try
			{
				UUIItem val;
				Awaiter<UUIItem> val2;
				if (num != 0)
				{
					if (!(battleView.GetPanel(5) is TopPanel topPanel))
					{
						val = null;
						goto IL_0087;
					}
					val2 = topPanel.GetEntitySequenceButtonRootAsync().GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<UUIItem>, _003CGetTopPanelEntitySequenceButtonRootAsync_003Ed__120>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val = val2.GetResult();
				goto IL_0087;
				IL_0087:
				result = val;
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
	private struct _003CNewBattleChildViewPanel_003Ed__65<T> : IAsyncStateMachine where T : notnull, BattleChildViewPanel, new()
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<T> _003C_003Et__builder;

		public BattleView _003C_003E4__this;

		public int rootItemIndex;

		public EBattleUiChild childType;

		public bool bTick;

		private T _003Cpanel_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BattleView battleView = _003C_003E4__this;
			T result;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UUIItem item = battleView.GetItem(rootItemIndex);
					_003Cpanel_003E5__2 = new T();
					UniTask val = _003Cpanel_003E5__2.CreateByActorAsync(((UActorComponent)item).GetOwner(), childType);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CNewBattleChildViewPanel_003Ed__65<T>>(ref val2, ref this);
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
				battleView.PanelMap[rootItemIndex] = _003Cpanel_003E5__2;
				if (bTick)
				{
					battleView.TickPanelList.Add(_003Cpanel_003E5__2);
				}
				result = _003Cpanel_003E5__2;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cpanel_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cpanel_003E5__2 = null;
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
	private struct _003CNewDangoAbyssInfo_003Ed__27 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BattleView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00df: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BattleView battleView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00ee;
				}
				int instanceId = CreatureModel.Instance.GetInstanceId();
				Nullable config = InstanceDungeonConfig.Instance.GetConfig(instanceId);
				int? num2;
				if (!config.HasValue)
				{
					num2 = null;
				}
				else
				{
					InstanceDungeon valueOrDefault = config.GetValueOrDefault();
					num2 = valueOrDefault.WorldDungeonSubType;
				}
				int? num3 = num2;
				if (num3.Value == 1)
				{
					UUIItem item = battleView.GetItem(14);
					battleView.DangoWorldMainPanel = new DangoWorldMainPanel();
					string resourcePath = UiResourceConfig.Instance.GetResourcePath("UiView_CelebrationPark");
					UniTask val2 = battleView.DangoWorldMainPanel.CreateByPathAsync(resourcePath, item);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CNewDangoAbyssInfo_003Ed__27>(ref val, ref this);
						return;
					}
					goto IL_00ee;
				}
				goto end_IL_000e;
				IL_00ee:
				val.GetResult();
				battleView.TickPanelList.Add(battleView.DangoWorldMainPanel);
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
	private struct _003CNewFormationUnitNode_003Ed__117 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BattleView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BattleView battleView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					battleView.FormationUnitNodeHandle = new FormationUnitNodeHandle();
					UniTask val = battleView.FormationUnitNodeHandle.InitializeAsync(battleView.RootItem);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CNewFormationUnitNode_003Ed__117>(ref val2, ref this);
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
	private struct _003COnBeforeStartAsync_003Ed__26 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BattleView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_017a: Unknown result type (might be due to invalid IL or missing references)
			//IL_017f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0186: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00db: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0106: Unknown result type (might be due to invalid IL or missing references)
			//IL_010b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0110: Unknown result type (might be due to invalid IL or missing references)
			//IL_0119: Unknown result type (might be due to invalid IL or missing references)
			//IL_011e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0127: Unknown result type (might be due to invalid IL or missing references)
			//IL_012c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0135: Unknown result type (might be due to invalid IL or missing references)
			//IL_013a: Unknown result type (might be due to invalid IL or missing references)
			//IL_013f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0144: Unknown result type (might be due to invalid IL or missing references)
			//IL_0147: Unknown result type (might be due to invalid IL or missing references)
			//IL_014c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0160: Unknown result type (might be due to invalid IL or missing references)
			//IL_0161: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BattleView battleView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					battleView.OpenParam = battleView.Proxy;
					battleView.Proxy.RegisterBattleView(battleView);
					UniTask val = UniTask.WhenAll(new UniTask[14]
					{
						battleView.CreateKeyBoardPanel(),
						battleView.CreateGamepadPanel(),
						UniTask<CSharpScript.Game.Module.BattleUi.Views.BossStatePanel>.op_Implicit(battleView.NewBattleChildViewPanel<BossStatePanel>(0, bTick: true, EBattleUiChild.BossState)),
						UniTask<TopPanel>.op_Implicit(battleView.NewBattleChildViewPanel<TopPanel>(5, bTick: true, EBattleUiChild.Ignore)),
						UniTask<BottomPanel>.op_Implicit(battleView.NewBattleChildViewPanel<BottomPanel>(4, bTick: true, EBattleUiChild.RoleState)),
						UniTask<MissionPanel>.op_Implicit(battleView.NewBattleChildViewPanel<MissionPanel>(1, bTick: true, EBattleUiChild.Mission)),
						UniTask<CenterPanel>.op_Implicit(battleView.NewBattleChildViewPanel<CenterPanel>(6, bTick: true, EBattleUiChild.Ignore)),
						UniTask<ChatPanel>.op_Implicit(battleView.NewBattleChildViewPanel<ChatPanel>(7, bTick: false, EBattleUiChild.Chat)),
						UniTask<FullScreenPanel>.op_Implicit(battleView.NewBattleChildViewPanel<FullScreenPanel>(8, bTick: true, EBattleUiChild.ScreenEffect)),
						UniTask<PositionPanel>.op_Implicit(battleView.NewBattleChildViewPanel<PositionPanel>(9, bTick: true, EBattleUiChild.Ignore)),
						UniTask<ScorePanel>.op_Implicit(battleView.NewBattleChildViewPanel<ScorePanel>(11, bTick: true, EBattleUiChild.Score)),
						battleView.NewDangoAbyssInfo(),
						battleView.NewFormationUnitNode(),
						battleView.PreloadBattleHeadStatePanel()
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__26>(ref val2, ref this);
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
				battleView.InitializeBattleHeadStatePanel();
				battleView.InitializePartStatePanel();
				battleView.BossStatePanel = battleView.PanelMap[0] as BossStatePanel;
				battleView.BossStatePanel?.InitializeBossBarList();
				battleView.FormationUnitNodeHandle.Init(battleView.FormationPanel, battleView.GamepadFormationPanel);
				if (!Info.Instance.IsInTouch())
				{
					battleView.InputControllerChange((EInputControllerType)0, (EInputControllerType)0);
				}
				battleView.AddEvents();
				battleView.OnBattleViewRenderableChanged(BattleUiModel.Instance.ChildViewData.BattleViewRenderable);
				battleView.UiViewSequence.AddSequenceStartEvent("ShowView", battleView.OnStartSequenceStart);
				BattleUiModel.Instance.UpdateViewPortSize();
				battleView.RefreshPureMode();
				BattleViewDynamicUIController.Instance.RegisterBattleView(battleView);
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
	private struct _003COnDestroyAsyncImplementImplement_003Ed__43 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BattleView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BattleView battleView = _003C_003E4__this;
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
						goto IL_00e8;
					}
					if (!battleView.ResetChildPanelsTask.HasValue)
					{
						goto IL_0094;
					}
					val2 = battleView.ResetChildPanelsTask.Value;
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnDestroyAsyncImplementImplement_003Ed__43>(ref val, ref this);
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
				battleView.ResetChildPanelsTask = null;
				goto IL_0094;
				IL_00e8:
				val.GetResult();
				goto end_IL_000e;
				IL_0094:
				val2 = ((UiViewBase)battleView).OnDestroyAsyncImplementImplement();
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnDestroyAsyncImplementImplement_003Ed__43>(ref val, ref this);
					return;
				}
				goto IL_00e8;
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
	private struct _003CPreloadBattleHeadStatePanel_003Ed__55 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BattleView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BattleView battleView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					battleView.Proxy.HeadStatePanel = new BattleHeadStatePanel();
					UniTask val = battleView.Proxy.HeadStatePanel.Preload();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPreloadBattleHeadStatePanel_003Ed__55>(ref val2, ref this);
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

	private const int CHECK_DESTROY_TIME = 5000;

	private static readonly IReadOnlyDictionary<EBattleViewChildType, EChildType> BattleViewChildMap = new Dictionary<EBattleViewChildType, EChildType>
	{
		{
			EBattleViewChildType.BossStatePanel,
			EChildType.BossStatePanel
		},
		{
			EBattleViewChildType.MissionPanel,
			EChildType.MissionPanel
		},
		{
			EBattleViewChildType.FormationPanel,
			EChildType.FormationPanel
		},
		{
			EBattleViewChildType.SkillButtonPanel,
			EChildType.SkillButtonPanel
		},
		{
			EBattleViewChildType.BottomPanel,
			EChildType.BottomPanel
		},
		{
			EBattleViewChildType.TopPanel,
			EChildType.TopPanel
		},
		{
			EBattleViewChildType.CenterPanel,
			EChildType.CenterPanel
		},
		{
			EBattleViewChildType.ChatPanel,
			EChildType.ChatPanel
		},
		{
			EBattleViewChildType.FullScreenPanel,
			EChildType.FullScreenPanel
		},
		{
			EBattleViewChildType.PositionPanel,
			EChildType.PositionPanel
		},
		{
			EBattleViewChildType.OnlineInstanceDungeonDeathPanel,
			EChildType.OnlineInstanceDungeonDeathPanel
		},
		{
			EBattleViewChildType.ScorePanel,
			EChildType.ScorePanel
		}
	};

	private PartStatePanel? PartStatePanel;

	private BossStatePanel? BossStatePanel;

	private FormationPanel? FormationPanel;

	private SkillButtonPanel? SkillButtonPanel;

	private FormationPanel? GamepadFormationPanel;

	private GamepadSkillButtonPanel? GamepadSkillButtonPanel;

	private DangoWorldMainPanel? DangoWorldMainPanel;

	private SceneItemDurabilityStatePanel? SceneItemDurabilityPanel;

	private bool IsLoadingDurabilityPanel;

	private bool IsKeyboardPanelCreated;

	private bool IsGamepadPanelCreated;

	private readonly Dictionary<int, BattleChildViewPanel> PanelMap = new Dictionary<int, BattleChildViewPanel>();

	private readonly List<BattleChildViewPanel> TickPanelList = new List<BattleChildViewPanel>();

	private Nullable ResetChildPanelsTask;

	[StaticVariableRuleIgnore]
	private static readonly Stat BattleViewTickStatsObject = Stat.Create("[BattleView]BattleViewTick", "", "");

	private int? CenterPanelUiIndex;

	private bool IsPhantom;

	private bool IsPureModeOpen;

	private FormationUnitNodeHandle? FormationUnitNodeHandle;

	public BattleViewProxy Proxy = new BattleViewProxy();

	private TimerHandle? CheckDestroyTimer;

	private float MissionOriginalY = -1f;

	private readonly Dictionary<string, TGuideItemBuilder> GuideUiItemBuilders = new Dictionary<string, TGuideItemBuilder>();

	public BattleView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
		GuideUiItemBuilders.Add("Execution", BuilderForExecution);
		GuideUiItemBuilders.Add("Skill", BuilderForSkill);
		GuideUiItemBuilders.Add("Default", BuilderForDefault);
		GuideUiItemBuilders.Add("Teammate", BuilderForTeammate);
		GuideUiItemBuilders.Add("FirstIdleRole", BuilderForFirstIdleRole);
		GuideUiItemBuilders.Add("FishingViewBtn", BuilderForFishingView);
		GuideUiItemBuilders.Add("DangoViewBtn", BuilderForDangoView);
		GuideUiItemBuilders.Add("LinkBtn", BuilderForLinkBtn);
		GuideUiItemBuilders.Add("DangoMissionButton", BuilderForMissionDangoPanel);
		GuideUiItemBuilders.Add("MoraleTempExp", BuilderForMoraleTempExp);
		GuideUiItemBuilders.Add("MoraleExp", BuilderForMoraleExp);
		GuideUiItemBuilders.Add("ScorePanel", BuilderForScorePanel);
		GuideUiItemBuilders.Add("WeeklyRogueBtn", BuilderForWeeklyRogueBtn);
		GuideUiItemBuilders.Add("TimeDilationBtn", BuilderForTimeDilationBtn);
		GuideUiItemBuilders.Add("RoleTowerTokenBtn", BuilderForRoleTowerTokenBtn);
		GuideUiItemBuilders.Add("MechaLinkEnergyBtn", BuilderForMechaLinkEnergyBtn);
		GuideUiItemBuilders.Add("HonamiStoryPlayerLevel", BuilderForHonamiStoryPlayerLevel);
		GuideUiItemBuilders.Add("HonamiStoryMapLevel", BuilderForHonamiStoryMapLevel);
		GuideUiItemBuilders.Add("HonamiStoryLeaveBtn", BuilderForHonamiStoryLeaveBtn);
		GuideUiItemBuilders.Add("MotorMobile", BuilderForMotorMobile);
		GuideUiItemBuilders.Add("FlagChallengeBuff", BuilderForTopPanel);
		GuideUiItemBuilders.Add("FlagChallengePause", BuilderForTopPanel);
		GuideUiItemBuilders.Add("FlagChallengeMapBar", BuilderForTopPanel);
		GuideUiItemBuilders.Add("SkillSprite", BuilderForSkillSprite);
		GuideUiItemBuilders.Add("SkillTexture", BuilderForSkillTexture);
		GuideUiItemBuilders.Add("ResDownLoadBtn", BuilderForTopPanel);
	}

	protected override void OnRegisterComponent()
	{
		int num = 15;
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
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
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
		span[num2] = (14, typeof(UUIItem));
		num2++;
		span[num2] = (15, typeof(UUIItem));
		num2++;
		span[num2] = (16, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		if (!Info.Instance.IsInTouch())
		{
			ComponentRegisterInfos.Add((12, typeof(UUIItem)));
			ComponentRegisterInfos.Add((13, typeof(UUIItem)));
		}
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (16, new Action(OnPureModeClicked));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__26))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__26 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__26>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CNewDangoAbyssInfo_003Ed__27))]
	private UniTask NewDangoAbyssInfo()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CNewDangoAbyssInfo_003Ed__27 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CNewDangoAbyssInfo_003Ed__27>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void RefreshSpecialViewElement()
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		int instanceId = CreatureModel.Instance.GetInstanceId();
		Nullable config = InstanceDungeonConfig.Instance.GetConfig(instanceId);
		int? num;
		if (!config.HasValue)
		{
			num = null;
		}
		else
		{
			InstanceDungeon valueOrDefault = config.GetValueOrDefault();
			num = valueOrDefault.WorldDungeonSubType;
		}
		int? num2 = num;
		if (num2.Value == 1)
		{
			UUIItem? item = GetItem(4);
			if (item != null)
			{
				item.SetUIActive(false);
			}
			BattleUiModel.Instance.ChildViewData?.SetChildVisible(EBattleUiVisibleReason.UiControl, EBattleUiChild.Mission, bVisible: false);
			BattleUiModel.Instance.ChildViewData?.SetChildVisible(EBattleUiVisibleReason.UiControl, EBattleUiChild.Formation, bVisible: false);
			BattleUiModel.Instance.ChildViewData?.SetChildVisible(EBattleUiVisibleReason.UiControl, EBattleUiChild.GamepadFormation, bVisible: false);
		}
	}

	[AsyncStateMachine(typeof(_003CCreateKeyBoardPanel_003Ed__29))]
	private UniTask CreateKeyBoardPanel()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateKeyBoardPanel_003Ed__29 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateKeyBoardPanel_003Ed__29>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreateKeyBoardPanelInner_003Ed__30))]
	private UniTask CreateKeyBoardPanelInner()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateKeyBoardPanelInner_003Ed__30 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateKeyBoardPanelInner_003Ed__30>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreateGamepadPanel_003Ed__31))]
	private UniTask CreateGamepadPanel()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateGamepadPanel_003Ed__31 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateGamepadPanel_003Ed__31>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreateGamepadPanelInner_003Ed__32))]
	private UniTask CreateGamepadPanelInner()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateGamepadPanelInner_003Ed__32 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateGamepadPanelInner_003Ed__32>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnTick(float delta)
	{
		foreach (BattleChildViewPanel tickPanel in TickPanelList)
		{
			if (tickPanel.GetVisible())
			{
				tickPanel.OnTickBattleChildViewPanel(delta);
			}
		}
		Proxy.HeadStatePanel.Tick(delta);
		PartStatePanel.Tick(delta);
		FormationUnitNodeHandle?.Tick(delta);
		BattleViewDynamicUIController.Instance.TickDynamicUI(this, delta);
	}

	protected override void OnAfterTick(float delta)
	{
		foreach (BattleChildViewPanel tickPanel in TickPanelList)
		{
			if (tickPanel.GetVisible())
			{
				tickPanel.OnAfterTickBattleChildViewPanel(delta);
			}
		}
	}

	protected override void OnBeforeShow()
	{
		if (IsDestroyOrDestroying)
		{
			return;
		}
		RefreshPureModeBeforeShow();
		RefreshMobileUiSet();
		foreach (BattleChildViewPanel value in PanelMap.Values)
		{
			if (GetChildPanelOverrideSwitch(value))
			{
				value.ShowBattleChildViewPanel();
			}
			else
			{
				value.HideBattleChildViewPanel();
			}
		}
		RefreshSpecialViewElement();
	}

	protected override void OnAfterShow()
	{
		if (!IsDestroyOrDestroying)
		{
			RefreshPureModeAfterShow();
			BattleUiModel.Instance.ChildViewData.AddBattleUiCommonChildVisibleReason(EBattleUiCommonChildVisibleReason.BattleView);
			BattleUiModel instance = BattleUiModel.Instance;
			instance.TryBroadcastCacheRoleLevelUpData();
			instance.TryBroadcastCacheRevive();
			EventSystem.Instance.Emit(EEventName.BattleViewActiveSequenceFinish);
			EventSystem.Instance.Emit(EEventName.ActiveBattleView);
			EventSystem.Instance.Emit(EEventName.RedDotStart);
		}
	}

	protected override void OnBeforeHide()
	{
		RefreshPureModeBeforeHide();
		BattleUiModel.Instance.ChildViewData.RemoveBattleUiCommonChildVisibleReason(EBattleUiCommonChildVisibleReason.BattleView);
		EventSystem.Instance.Emit(EEventName.DisActiveBattleView);
	}

	protected override UniTask OnPlayingHideSequenceAsync()
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		if (Formation3DLoadSettings.IsOptimizationEnabled() && UiModel.Instance.GetTopView(ELayerType.Normal) is Formation3D)
		{
			UiViewSequence?.StopSequenceByKey(UiViewSequence.HideSequenceName.ToString(), needEvent: true, toLastFrame: true);
		}
		return base.OnPlayingHideSequenceAsync();
	}

	protected override void OnAfterHide()
	{
		foreach (BattleChildViewPanel value in PanelMap.Values)
		{
			value.HideBattleChildViewPanel();
		}
	}

	public UUIItem? GetDynamicUIRootItem(EBattleViewChildType childType)
	{
		if (!BattleViewChildMap.TryGetValue(childType, out var value))
		{
			return null;
		}
		return GetItem((int)value);
	}

	protected override void OnBeforeDestroy()
	{
		RemoveEvents();
		ResetAllChildViewPanels();
		ResetSceneItemDurabilityPanel();
		ResetBattleHeadStatePanel();
		ResetPartStatePanel();
		ResetFormationCooldownExternal();
		FormationUnitNodeHandle?.Destroy();
		FormationUnitNodeHandle = null;
		BattleViewDynamicUIController.Instance.UnregisterBattleView(this);
	}

	[AsyncStateMachine(typeof(_003COnDestroyAsyncImplementImplement_003Ed__43))]
	protected override UniTask OnDestroyAsyncImplementImplement()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnDestroyAsyncImplementImplement_003Ed__43 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnDestroyAsyncImplementImplement_003Ed__43>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnAfterDestroy()
	{
		if (CheckDestroyTimer != null)
		{
			TimerSystem.Instance.Remove(CheckDestroyTimer);
			CheckDestroyTimer = null;
		}
	}

	private void AddEvents()
	{
		EventSystem.Instance.Add<EntityHandle, EntityHandle>(EEventName.OnChangeRole, OnChangeRoleCompleted);
		EventSystem.Instance.Add(EEventName.OnUpdateSceneTeam, (Action)OnRefreshFormationCallback);
		EventSystem.Instance.Add(EEventName.BattleUiAllRoleDataChanged, (Action)OnAllRoleDataChanged);
		EventSystem.Instance.Add<EAddEntityType, EntityHandle, AActor>(EEventName.AddEntity, OnCreateEntity);
		EventSystem.Instance.Add<ERemoveEntityType, EntityHandle>(EEventName.RemoveEntity, OnRemoveEntity);
		EventSystem.Instance.Add(EEventName.GmOnlyShowMiniMap, (Delegate)new Action<bool>(OnGmOnlyShowMiniMap));
		EventSystem.Instance.Add(EEventName.GmOnlyShowJoyStick, (Delegate)new Action<bool>(OnGmOnlyShowJoyStick));
		EventSystem.Instance.Add(EEventName.GmHideMissionAndBossName, (Delegate)new Action<bool>(OnGmHideMission));
		EventSystem.Instance.Add(EEventName.OnRouletteViewVisibleChanged, (Delegate)new Action<bool>(OnRouletteViewVisibleChanged));
		EventSystem.Instance.Add<int, int, float?, float?>(EEventName.OnRefreshFormationCooldownExternalInBattleView, OnRefreshFormationCooldownExternal);
		EventSystem.Instance.Add(EEventName.SeamlessTravelFinishBeforeShowUI, (Action)OnSeamlessTravelFinish);
		EventSystem.Instance.Add<string>(EEventName.BattleUiPlayAudio, OnBattleUiPlayAudio);
		EventSystem.Instance.Add<float>(EEventName.BattleUiAlphaChanged, OnBattleUiAlphaChanged);
		EventSystem.Instance.Add<bool>(EEventName.BattleUiPureModeChanged, OnBattleUiPureModeChanged);
		EventSystem.Instance.Add<bool>(EEventName.BattleViewRenderableChanged, OnBattleViewRenderableChanged);
		EventSystem.Instance.Add<int, bool, int?, int?, string>(EEventName.OnEnableSceneItemDurabilityUI, OnEnableSceneItemDurabilityUI);
		InputDistributeController.Instance.BindAction("退出精简模式", OnInputClosePureModeAction);
		InputDistributeController.Instance.BindAction("退出精简模式PC触摸板", OnInputClosePureModeAction);
		if (!Info.Instance.IsInTouch())
		{
			EventSystem.Instance.Add<EInputControllerType, EInputControllerType>(EEventName.InputControllerChange, InputControllerChange);
		}
	}

	private void RemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.OnChangeRole, (Delegate)new Action<EntityHandle, EntityHandle>(OnChangeRoleCompleted));
		EventSystem.Instance.Remove(EEventName.OnUpdateSceneTeam, (Action)OnRefreshFormationCallback);
		EventSystem.Instance.Remove(EEventName.BattleUiAllRoleDataChanged, (Action)OnAllRoleDataChanged);
		EventSystem.Instance.Remove(EEventName.AddEntity, (Delegate)new Action<EAddEntityType, EntityHandle, AActor>(OnCreateEntity));
		EventSystem.Instance.Remove(EEventName.RemoveEntity, (Delegate)new Action<ERemoveEntityType, EntityHandle>(OnRemoveEntity));
		EventSystem.Instance.Remove(EEventName.GmOnlyShowMiniMap, (Delegate)new Action<bool>(OnGmOnlyShowMiniMap));
		EventSystem.Instance.Remove(EEventName.GmOnlyShowJoyStick, (Delegate)new Action<bool>(OnGmOnlyShowJoyStick));
		EventSystem.Instance.Remove(EEventName.GmHideMissionAndBossName, (Delegate)new Action<bool>(OnGmHideMission));
		EventSystem.Instance.Remove(EEventName.OnRouletteViewVisibleChanged, (Delegate)new Action<bool>(OnRouletteViewVisibleChanged));
		EventSystem.Instance.Remove(EEventName.OnRefreshFormationCooldownExternalInBattleView, (Delegate)new _003C_003Ef__AnonymousDelegate5<int, int, float?, float?>(OnRefreshFormationCooldownExternal));
		EventSystem.Instance.Remove(EEventName.SeamlessTravelFinishBeforeShowUI, (Action)OnSeamlessTravelFinish);
		EventSystem.Instance.Remove(EEventName.BattleUiPlayAudio, (Delegate)new Action<string>(OnBattleUiPlayAudio));
		EventSystem.Instance.Remove(EEventName.BattleUiAlphaChanged, (Delegate)new Action<float>(OnBattleUiAlphaChanged));
		EventSystem.Instance.Remove(EEventName.BattleUiPureModeChanged, (Delegate)new Action<bool>(OnBattleUiPureModeChanged));
		EventSystem.Instance.Remove(EEventName.BattleViewRenderableChanged, (Delegate)new Action<bool>(OnBattleViewRenderableChanged));
		EventSystem.Instance.Remove(EEventName.OnEnableSceneItemDurabilityUI, (Delegate)new Action<int, bool, int?, int?, string>(OnEnableSceneItemDurabilityUI));
		InputDistributeController.Instance.UnBindAction("退出精简模式", OnInputClosePureModeAction);
		InputDistributeController.Instance.UnBindAction("退出精简模式PC触摸板", OnInputClosePureModeAction);
		if (EventSystem.Instance.Has(EEventName.InputControllerChange, (Delegate)new Action<EInputControllerType, EInputControllerType>(InputControllerChange)))
		{
			EventSystem.Instance.Remove(EEventName.InputControllerChange, (Delegate)new Action<EInputControllerType, EInputControllerType>(InputControllerChange));
		}
	}

	private void OnRefreshFormationCallback()
	{
		Proxy.HeadStatePanel.RefreshCurrentRole();
	}

	private void OnAllRoleDataChanged()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		BattleUiRoleData curRoleData = BattleUiModel.Instance.GetCurRoleData();
		if (curRoleData != null && curRoleData.RoleConfig.HasValue)
		{
			RoleInfo value = curRoleData.RoleConfig.Value;
			PlayFormationSwitchAnim(value.RoleType == 2);
		}
	}

	private void PlayFormationSwitchAnim(bool isPhantom)
	{
		if (IsPhantom != isPhantom)
		{
			IsPhantom = isPhantom;
			if (IsShow && !IsPureModeOpen)
			{
				UiViewSequence?.PlaySequencePurely("Switch");
			}
		}
	}

	private void OnPureModeClicked()
	{
		BattleUiControl.Instance.TryClosePureMode();
	}

	private void OnChangeRoleCompleted(EntityHandle newHandle, EntityHandle? oldHandle)
	{
		Proxy.HeadStatePanel.RefreshCurrentRole();
	}

	private void OnStartSequenceStart(string? _ = null)
	{
		if (IsShow)
		{
			SetActive(visibility: true);
		}
	}

	private void OnCreateEntity(EAddEntityType addType, EntityHandle handle, AActor? actor)
	{
		if (handle.Valid)
		{
			Proxy.HeadStatePanel.OnCreateEntity((Entity)(object)handle.Entity);
			PartStatePanel.OnCreateEntity((Entity)(object)handle.Entity);
			BossStatePanel?.OnCreateEntity(handle);
		}
	}

	private void OnRemoveEntity(ERemoveEntityType removeType, EntityHandle handle)
	{
		if (handle.Valid)
		{
			Proxy.HeadStatePanel.OnRemoveEntity((Entity)(object)handle.Entity);
			PartStatePanel.DestroyPartStateFromRole((Entity)(object)handle.Entity);
		}
	}

	[AsyncStateMachine(typeof(_003CPreloadBattleHeadStatePanel_003Ed__55))]
	private UniTask PreloadBattleHeadStatePanel()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CPreloadBattleHeadStatePanel_003Ed__55 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPreloadBattleHeadStatePanel_003Ed__55>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void InitializeBattleHeadStatePanel()
	{
		Proxy.HeadStatePanel?.Init();
	}

	private void ResetBattleHeadStatePanel()
	{
		if (Proxy.HeadStatePanel != null)
		{
			Proxy.HeadStatePanel.ResetAllHeadStates();
			Proxy.HeadStatePanel = null;
		}
	}

	private void InitializePartStatePanel()
	{
		PartStatePanel = new PartStatePanel();
		PartStatePanel.InitializePartStatePanel();
	}

	private void ResetPartStatePanel()
	{
		if (PartStatePanel != null)
		{
			PartStatePanel.ResetPartStatePanel();
			PartStatePanel = null;
		}
	}

	private void ResetSceneItemDurabilityPanel()
	{
		if (SceneItemDurabilityPanel != null)
		{
			SceneItemDurabilityPanel.Reset();
			SceneItemDurabilityPanel = null;
		}
	}

	public void ShowLinkButton(bool isShow)
	{
		FormationUnitNodeHandle?.ShowLinkButton(isShow);
	}

	public void UpdateTimeDilationButton()
	{
		FormationUnitNodeHandle?.UpdateTimeDilationButton();
	}

	public void OffsetMissionAnchor(float y)
	{
		UUIItem item = GetItem(1);
		if (MissionOriginalY == -1f)
		{
			MissionOriginalY = item.GetAnchorOffsetY();
		}
		item.SetAnchorOffsetY((y == -1f) ? MissionOriginalY : (MissionOriginalY + y));
	}

	[AsyncStateMachine(typeof(_003CNewBattleChildViewPanel_003Ed__65<>))]
	private unsafe UniTask<T> NewBattleChildViewPanel<T>(int rootItemIndex, bool bTick = false, EBattleUiChild childType = EBattleUiChild.Common) where T : BattleChildViewPanel, new()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CNewBattleChildViewPanel_003Ed__65<T> obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<T>.Create();
		obj._003C_003E4__this = this;
		obj.rootItemIndex = rootItemIndex;
		obj.bTick = bTick;
		obj.childType = childType;
		obj._003C_003E1__state = -1;
		((AsyncUniTaskMethodBuilder<_003CNewBattleChildViewPanel_003Ed__65<T>>*)(&obj._003C_003Et__builder))->Start<_003CNewBattleChildViewPanel_003Ed__65<T>>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private BattleChildViewPanel? GetPanel(int index)
	{
		return PanelMap.GetValueOrDefault(index);
	}

	private void OnRouletteViewVisibleChanged(bool bVisible)
	{
		UUIItem rootItem = GetPanel(6).GetRootItem();
		UUIItem? rootItem2 = (Info.Instance.IsInTouch() ? GetPanel(5) : GetPanel(7)).GetRootItem();
		int hierarchyIndex = rootItem.GetHierarchyIndex();
		int hierarchyIndex2 = rootItem2.GetHierarchyIndex();
		if (bVisible && hierarchyIndex2 >= hierarchyIndex)
		{
			CenterPanelUiIndex = hierarchyIndex;
			rootItem.SetHierarchyIndex(hierarchyIndex2);
		}
		else if (CenterPanelUiIndex.HasValue)
		{
			rootItem.SetHierarchyIndex(CenterPanelUiIndex.Value);
			CenterPanelUiIndex = null;
		}
		Log.Instance.Info((ELogModule)195, (ELogAuthor)38, "轮盘界面显隐，调整摇杆面板层级", new ReadOnlySpan<(string, object)>(("bVisible", (object)bVisible)));
	}

	private void OnSeamlessTravelFinish()
	{
		foreach (BattleChildViewPanel value in PanelMap.Values)
		{
			value.OnSeamlessTravelFinish();
		}
	}

	private void OnBattleUiPlayAudio(string audioId)
	{
		AudioSystem.Instance.PostEvent(audioId);
	}

	private void OnBattleUiAlphaChanged(float alpha)
	{
		UUIItem? rootItem = RootItem;
		if (rootItem != null)
		{
			rootItem.SetAlpha(alpha);
		}
	}

	private void OnBattleViewRenderableChanged(bool value)
	{
		if (RootItem == null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("ComponentName", GetType().Name);
			buffer[1] = ("ComponentId", ComponentId);
			instance.Warn((ELogModule)35, (ELogAuthor)17, "SetRenderable时RootItem为空", (ReadOnlySpan<(string, object)>)buffer);
		}
		else
		{
			ULGUIBPLibrary.SetUIRenderable(RootItem, value);
		}
	}

	private void OnBattleUiPureModeChanged(bool _)
	{
		RefreshPureMode();
	}

	private void OnEnableSceneItemDurabilityUI(int entityId, bool enable, int? durability, int? maxDurability, string? tidName)
	{
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		if (SceneItemDurabilityPanel != null)
		{
			SceneItemDurabilityPanel.OnEnableSceneItemDurabilityUI(entityId, enable, durability, maxDurability, tidName);
		}
		else
		{
			if (!enable || IsLoadingDurabilityPanel)
			{
				return;
			}
			IsLoadingDurabilityPanel = true;
			UUIItem item = GetItem(0);
			SceneItemDurabilityPanel = new SceneItemDurabilityStatePanel();
			SceneItemDurabilityPanel.OpenParam = EBattleUiChild.SceneItemDurabilityState;
			UniTaskExtensions.ContinueWith(SceneItemDurabilityPanel.CreateThenShowByResourceIdAsync("UiItem_LevelHpState_Prefab", item), (Action)(() =>
			{
				IsLoadingDurabilityPanel = false;
				if (!IsDestroyOrDestroying)
				{
					TickPanelList.Add(SceneItemDurabilityPanel);
					SceneItemDurabilityPanel.OnEnableSceneItemDurabilityUI(entityId, enable, durability, maxDurability, tidName);
				}
			}));
		}
	}

	private void OnInputClosePureModeAction(string actionName, InputDistributeDefine.EActionType actionType, InputIdentification inputIdentification)
	{
		if (actionType == InputDistributeDefine.EActionType.Press)
		{
			if (IsPureModeOpen)
			{
				BattleUiControl.Instance.TryClosePureMode();
			}
			else
			{
				BattleUiControl.Instance.TryOpenPureMode();
			}
		}
	}

	private void RefreshPureMode()
	{
		IsPureModeOpen = BattleUiModel.Instance.PureModeData?.IsOpen ?? false;
		UUIItem? item = GetItem(15);
		if (item != null)
		{
			item.SetUIActive(IsPureModeOpen);
		}
		foreach (BattleChildViewPanel value in PanelMap.Values)
		{
			value.RefreshPureMode(IsPureModeOpen);
		}
		if (!IsPureModeOpen)
		{
			UUIItem? item2 = GetItem(14);
			if (item2 != null)
			{
				item2.SetUIActive(true);
			}
		}
	}

	private void RefreshPureModeBeforeShow()
	{
		if (IsPureModeOpen)
		{
			UUIItem? item = GetItem(14);
			if (item != null)
			{
				item.SetUIActive(false);
			}
		}
	}

	private void RefreshPureModeAfterShow()
	{
		if (!IsPureModeOpen)
		{
			return;
		}
		UUIItem? item = GetItem(14);
		if (item != null)
		{
			item.SetUIActive(true);
		}
		foreach (BattleChildViewPanel value in PanelMap.Values)
		{
			value.RefreshPureMode(IsPureModeOpen);
		}
	}

	private void RefreshPureModeBeforeHide()
	{
		if (IsPureModeOpen)
		{
			UUIItem? item = GetItem(14);
			if (item != null)
			{
				item.SetUIActive(false);
			}
		}
	}

	private void ResetAllChildViewPanels()
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		List<UniTask> list = new List<UniTask>(PanelMap.Count);
		foreach (BattleChildViewPanel value in PanelMap.Values)
		{
			list.Add(value.ResetAsync());
		}
		PanelMap.Clear();
		TickPanelList.Clear();
		ResetChildPanelsTask = ((list.Count > 0) ? new Nullable(UniTask.WhenAll((IEnumerable<UniTask>)list)) : ((Nullable)null));
	}

	private void RefreshMobileUiSet()
	{
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		if (!Info.Instance.IsInTouch())
		{
			return;
		}
		foreach (KeyValuePair<int, BattleUiSetPanelData> item in BattleUiSetModel.Instance.GetPanelDataMap())
		{
			item.Deconstruct(out var key, out var value);
			int num = key;
			BattleUiSetPanelData battleUiSetPanelData = value;
			BattleChildViewPanel panel = GetPanel(num);
			if (panel == null)
			{
				continue;
			}
			foreach (KeyValuePair<int, BattleUiSetPanelItemData> item2 in battleUiSetPanelData.GetPanelItemDataMap())
			{
				item2.Deconstruct(out key, out var value2);
				int num2 = key;
				BattleUiSetPanelItemData battleUiSetPanelItemData = value2;
				if (battleUiSetPanelItemData.IsInitialized())
				{
					UUIItem val = panel.GetItem(num2);
					if (num2 == -1)
					{
						val = panel.GetRootItem();
					}
					if (val == null)
					{
						Log instance = Log.Instance;
						_003C_003Ey__InlineArray2<(string, object)> buffer = default;
						buffer[0] = ("panelIndex", num);
						buffer[1] = ("panelItemIndex", num2);
						instance.Error((ELogModule)195, (ELogAuthor)17, "刷新移动端主界面设置时，找不到对应按钮", (ReadOnlySpan<(string, object)>)buffer);
						continue;
					}
					float size = battleUiSetPanelItemData.Size;
					float alpha = battleUiSetPanelItemData.Alpha;
					float offsetX = battleUiSetPanelItemData.OffsetX;
					float offsetY = battleUiSetPanelItemData.OffsetY;
					int hierarchyIndex = battleUiSetPanelItemData.HierarchyIndex;
					val.SetUIItemScale(new FVector(size));
					val.SetAnchorOffsetX(offsetX);
					val.SetAnchorOffsetY(offsetY);
					val.SetUIItemAlpha(alpha);
					val.SetHierarchyIndex(hierarchyIndex);
				}
			}
		}
	}

	private void InputControllerChange(EInputControllerType last, EInputControllerType now)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		if (Info.Instance.IsInGamepad())
		{
			if (!IsGamepadPanelCreated)
			{
				UniTaskExtensions.Forget(Invoke());
			}
			else
			{
				FormationUnitNodeHandle?.OnInputControllerChange(FormationPanel, GamepadFormationPanel);
			}
		}
		else if (Info.Instance.IsInKeyBoard())
		{
			if (!IsKeyboardPanelCreated)
			{
				UniTaskExtensions.Forget(Invoke2());
			}
			else
			{
				FormationUnitNodeHandle?.OnInputControllerChange(FormationPanel, GamepadFormationPanel);
			}
		}
		[AsyncStateMachine(typeof(_003C_003CInputControllerChange_003Eg__Invoke_007C81_0_003Ed))]
		UniTask Invoke()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003CInputControllerChange_003Eg__Invoke_007C81_0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = this;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003CInputControllerChange_003Eg__Invoke_007C81_0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}
		[AsyncStateMachine(typeof(_003C_003CInputControllerChange_003Eg__Invoke_007C81_1_003Ed))]
		UniTask Invoke2()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003CInputControllerChange_003Eg__Invoke_007C81_1_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = this;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003CInputControllerChange_003Eg__Invoke_007C81_1_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}
	}

	private void OnGmOnlyShowMiniMap(bool bVisible)
	{
		foreach (var (num2, battleChildViewPanel2) in PanelMap)
		{
			if (num2 == 5)
			{
				continue;
			}
			if (bVisible)
			{
				if (battleChildViewPanel2.GetVisible())
				{
					battleChildViewPanel2.GetRootItem().SetUIActive(true);
				}
			}
			else
			{
				battleChildViewPanel2.GetRootItem().SetUIActive(false);
			}
		}
	}

	private void OnGmOnlyShowJoyStick(bool bVisible)
	{
		foreach (var (num2, battleChildViewPanel2) in PanelMap)
		{
			if (num2 == 6)
			{
				continue;
			}
			if (bVisible)
			{
				if (battleChildViewPanel2.GetVisible())
				{
					battleChildViewPanel2.GetRootItem().SetUIActive(true);
				}
			}
			else
			{
				battleChildViewPanel2.GetRootItem().SetUIActive(false);
			}
		}
	}

	private void OnGmHideMission(bool bVisible)
	{
		UUIItem? item = GetItem(1);
		if (item != null)
		{
			item.SetUIActive(bVisible);
		}
		BattleUiModel.Instance.IsMissionPanelVisible = bVisible;
	}

	private bool GetChildPanelOverrideSwitch(BattleChildViewPanel panel)
	{
		if (panel.IsChildType(EBattleUiChild.Mission) && !BattleUiModel.Instance.IsMissionPanelVisible)
		{
			return false;
		}
		return true;
	}

	private UUIItem[]? BuilderForExecution(string[] configParams)
	{
		if (!(PanelMap.GetValueOrDefault(6) is CenterPanel centerPanel))
		{
			return null;
		}
		UUIItem executionItem = centerPanel.GetExecutionItem();
		if (executionItem == null)
		{
			return null;
		}
		return new UUIItem[2] { executionItem, executionItem };
	}

	private UUIItem[]? BuilderForSkill(string[] configParams)
	{
		return GetActiveSkillItemForGuide(configParams)?.GetGuideItem();
	}

	private BattleSkillItem? GetActiveSkillItemForGuide(string[] configParams)
	{
		int buttonType = int.Parse(configParams[1]);
		if (Info.Instance.IsInGamepad())
		{
			return (PanelMap.GetValueOrDefault(13) as GamepadSkillButtonPanel)?.GetBattleSkillItemByButtonType(buttonType);
		}
		return (PanelMap.GetValueOrDefault(3) as SkillButtonPanel)?.GetBattleSkillItemByButtonType((ESkillButtonType)buttonType);
	}

	private UUIItem[]? BuilderForSkillSprite(string[] configParams)
	{
		return GetActiveSkillItemForGuide(configParams)?.GetSpriteGuideItem();
	}

	private UUIItem[]? BuilderForSkillTexture(string[] configParams)
	{
		return GetActiveSkillItemForGuide(configParams)?.GetTextureGuideItem();
	}

	private UUIItem[]? BuilderForDefault(string[] configParams)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		BattleChildViewPanel? valueOrDefault = PanelMap.GetValueOrDefault(int.Parse(configParams[0]));
		object obj;
		if (valueOrDefault == null)
		{
			obj = null;
		}
		else
		{
			AActor? uiActorForGuide = valueOrDefault.GetUiActorForGuide();
			obj = ((uiActorForGuide != null) ? uiActorForGuide.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UGuideHookRegistry.StaticClass())) : null);
		}
		UGuideHookRegistry val = (UGuideHookRegistry)((obj is UGuideHookRegistry) ? obj : null);
		if (val == null)
		{
			Log.Instance.Error((ELogModule)52, (ELogAuthor)16, "战斗界面挂接组件(GuideHookRegistry)缺失", new ReadOnlySpan<(string, object)>(("步骤参数", (object)configParams)));
			return null;
		}
		string text = configParams[2];
		TWeakObjectPtr<AActor> val2 = default;
		if (val.GuideHookComponents.TryGetValue(text, ref val2))
		{
			AActor val3 = val2.Get();
			AUIBaseActor val4 = (AUIBaseActor)(object)((val3 is AUIBaseActor) ? val3 : null);
			if (val4 != null)
			{
				UUIItem uIItem = val4.GetUIItem();
				string text2 = configParams[1];
				if (string.IsNullOrEmpty(text2))
				{
					text2 = text;
				}
				TWeakObjectPtr<AActor> val5 = default;
				if (val.GuideHookComponents.TryGetValue(text2, ref val5))
				{
					AActor val6 = val5.Get();
					AUIBaseActor val7 = (AUIBaseActor)(object)((val6 is AUIBaseActor) ? val6 : null);
					if (val7 != null)
					{
						UUIItem uIItem2 = val7.GetUIItem();
						return new UUIItem[2] { uIItem, uIItem2 };
					}
				}
				Log.Instance.Error((ELogModule)52, (ELogAuthor)16, "战斗界面挂接组件(GuideHookRegistry)不存在该挂接点（展示用）名称，请检查聚焦引导配置或挂接组件", default(ReadOnlySpan<(string, object)>));
				return null;
			}
		}
		Log.Instance.Error((ELogModule)52, (ELogAuthor)16, "战斗界面挂接组件(GuideHookRegistry)不存在该挂接点名称，请检查聚焦引导配置或挂接组件", default(ReadOnlySpan<(string, object)>));
		return null;
	}

	private UUIItem[]? BuilderForTeammate(string[] configParams)
	{
		BattleChildViewPanel panel = GetPanel(2);
		if (panel == null)
		{
			return null;
		}
		foreach (FormationItem formationItem in (panel as FormationPanel).GetFormationItemList())
		{
			if (!formationItem.IsMyRole)
			{
				UUIItem rootItem = formationItem.GetRootItem();
				if (rootItem == null)
				{
					return null;
				}
				return new UUIItem[2] { rootItem, rootItem };
			}
		}
		return null;
	}

	private UUIItem[]? BuilderForFirstIdleRole(string[] configParams)
	{
		FormationPanel formationPanel = (Info.Instance.IsInGamepad() ? GamepadFormationPanel : (GetPanel(2) as FormationPanel));
		if (formationPanel == null)
		{
			return null;
		}
		int? num = BattleUiModel.Instance.GetCurRoleData()?.EntityHandle?.Id;
		FormationItem formationItem = null;
		foreach (FormationItem formationItem2 in formationPanel.GetFormationItemList())
		{
			if ((!formationItem2.EntityId.HasValue || formationItem2.EntityId != num) && (formationItem == null || formationItem2.PrefabIndex < formationItem.PrefabIndex))
			{
				formationItem = formationItem2;
			}
		}
		UUIItem val = formationItem?.GetRootItem();
		if (val == null)
		{
			return null;
		}
		return new UUIItem[2] { val, val };
	}

	public UUIItem? GetFormationExtraContainer(int prefabIndex)
	{
		FormationPanel formationPanel = (Info.Instance.IsInGamepad() ? GamepadFormationPanel : (GetPanel(2) as FormationPanel));
		if (formationPanel == null)
		{
			return null;
		}
		foreach (FormationItem formationItem in formationPanel.GetFormationItemList())
		{
			if (formationItem.PrefabIndex == prefabIndex)
			{
				return formationItem.GetExtraContainer();
			}
		}
		return null;
	}

	public UUIItem? GetFormationPanelRoot()
	{
		return (Info.Instance.IsInGamepad() ? GamepadFormationPanel : (GetPanel(2) as FormationPanel))?.GetFormationItemContainer();
	}

	private UUIItem[]? BuilderForFishingView(string[] configParams)
	{
		return GetPanel(5)?.GetGuideUiItemAndUiItemForShowEx(configParams);
	}

	private UUIItem[]? BuilderForDangoView(string[] configParams)
	{
		return DangoWorldMainPanel?.GetGuideUiItemAndUiItemForShowEx(configParams);
	}

	private UUIItem[]? BuilderForLinkBtn(string[] configParams)
	{
		UUIItem val = FormationUnitNodeHandle?.GetLinkEnergyButton()?.GetRootItem();
		if (val == null)
		{
			return null;
		}
		return new UUIItem[2] { val, val };
	}

	private UUIItem[]? BuilderForMissionDangoPanel(string[] configParams)
	{
		return GetPanel(1)?.GetGuideUiItemAndUiItemForShowEx(configParams);
	}

	private UUIItem[]? BuilderForMoraleTempExp(string[] configParams)
	{
		return GetPanel(4)?.GetGuideUiItemAndUiItemForShowEx(configParams);
	}

	private UUIItem[]? BuilderForMoraleExp(string[] configParams)
	{
		return GetPanel(5)?.GetGuideUiItemAndUiItemForShowEx(configParams);
	}

	private UUIItem[]? BuilderForScorePanel(string[] configParams)
	{
		return GetPanel(11)?.GetGuideUiItemAndUiItemForShowEx(configParams);
	}

	private UUIItem[]? BuilderForWeeklyRogueBtn(string[] configParams)
	{
		return FormationUnitNodeHandle?.GetWeeklyRogueButton()?.GetGuideUiItemAndUiItemForShowEx(configParams);
	}

	private UUIItem[]? BuilderForTimeDilationBtn(string[] configParams)
	{
		UUIItem val = FormationUnitNodeHandle?.GetBattleTimeDilationButton()?.GetRootItem();
		if (val == null)
		{
			return null;
		}
		return new UUIItem[2] { val, val };
	}

	private UUIItem[]? BuilderForRoleTowerTokenBtn(string[] configParams)
	{
		return RoleTowerModel.Instance.GetTokenButtonItem()?.GetGuideUiItemAndUiItemForShowEx(configParams);
	}

	private UUIItem[]? BuilderForMechaLinkEnergyBtn(string[] configParams)
	{
		return FormationUnitNodeHandle?.GetMechaLinkEnergyButton()?.GetGuideUiItemAndUiItemForShowEx(configParams);
	}

	private UUIItem[]? BuilderForHonamiStoryPlayerLevel(string[] configParams)
	{
		return GetPanel(5)?.GetGuideUiItemAndUiItemForShowEx(configParams);
	}

	private UUIItem[]? BuilderForHonamiStoryMapLevel(string[] configParams)
	{
		return GetPanel(5)?.GetGuideUiItemAndUiItemForShowEx(configParams);
	}

	private UUIItem[]? BuilderForHonamiStoryLeaveBtn(string[] configParams)
	{
		return GetPanel(5)?.GetGuideUiItemAndUiItemForShowEx(configParams);
	}

	private UUIItem[]? BuilderForMotorMobile(string[] configParams)
	{
		return GetPanel(6)?.GetGuideUiItemAndUiItemForShowEx(configParams);
	}

	private UUIItem[]? BuilderForTopPanel(string[] configParams)
	{
		return GetPanel(5)?.GetGuideUiItemAndUiItemForShowEx(configParams);
	}

	public override UUIItem[]? GetGuideUiItemAndUiItemForShowEx(string[] configParams)
	{
		if (configParams.Length == 0)
		{
			Log.Instance.Error((ELogModule)52, (ELogAuthor)65, "BattleView相关的引导Extra参数设置错误，不能为空", default(ReadOnlySpan<(string, object)>));
			return null;
		}
		if (GuideUiItemBuilders.TryGetValue(configParams[0], out TGuideItemBuilder value))
		{
			return value(configParams);
		}
		return GuideUiItemBuilders["Default"](configParams);
	}

	private void OnRefreshFormationCooldownExternal(int playerId, int roleId, float? remainCd = null, float? totalCd = null)
	{
		GamepadFormationPanel?.RefreshFormationCooldownExternal(playerId, roleId, remainCd, totalCd);
		FormationPanel?.RefreshFormationCooldownExternal(playerId, roleId, remainCd, totalCd);
	}

	public void ResetFormationCooldownExternal()
	{
		GamepadFormationPanel?.ResetFormationCooldownExternal();
		FormationPanel?.ResetFormationCooldownExternal();
	}

	public void RefreshFormationKeyHints()
	{
		GamepadFormationPanel?.RefreshKeyHints();
		FormationPanel?.RefreshKeyHints();
	}

	[AsyncStateMachine(typeof(_003CNewFormationUnitNode_003Ed__117))]
	private UniTask NewFormationUnitNode()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CNewFormationUnitNode_003Ed__117 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CNewFormationUnitNode_003Ed__117>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public UUIItem? GetTopPanelPhoneMsgButtonItem()
	{
		return (GetPanel(5) as TopPanel)?.GetPanelItem("PhoneMsgButton");
	}

	public IPhoneMessageButtonImplement? GetTopPanelPhoneMsgButton()
	{
		return (GetPanel(5) as TopPanel)?.GetPhoneMsgButton();
	}

	[AsyncStateMachine(typeof(_003CGetTopPanelEntitySequenceButtonRootAsync_003Ed__120))]
	public UniTask<UUIItem?> GetTopPanelEntitySequenceButtonRootAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CGetTopPanelEntitySequenceButtonRootAsync_003Ed__120 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<UUIItem>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CGetTopPanelEntitySequenceButtonRootAsync_003Ed__120>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public PositionPanel? GetPositionPanel()
	{
		return GetPanel(9) as PositionPanel;
	}
}
