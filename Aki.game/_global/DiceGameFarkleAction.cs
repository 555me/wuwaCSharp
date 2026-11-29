using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.ExceptionServices;
using System.Runtime.InteropServices;
using System.Threading;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

internal sealed class DiceGameFarkleAction : DiceGameActionBase
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass2_0
	{
		public int? viewId;

		public bool didClose;

		public UniTaskCompletionSource closed;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CExecuteCoreAsync_003Ed__1 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CancellationToken cancellationToken;

		public DiceGameFarkleAction _003C_003E4__this;

		private DiceGameMatchFarkleAction _003Cfarkle_003E5__2;

		private int _003CfirstGuideStepId_003E5__3;

		private int _003CsecondGuideStepId_003E5__4;

		private bool _003ChasStepGuides_003E5__5;

		private bool _003Cself_003E5__6;

		private DiceGameBattleMainView _003CscoreView_003E5__7;

		private Awaiter _003C_003Eu__1;

		private Awaiter<bool> _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_013d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0142: Unknown result type (might be due to invalid IL or missing references)
			//IL_014a: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0205: Unknown result type (might be due to invalid IL or missing references)
			//IL_0273: Unknown result type (might be due to invalid IL or missing references)
			//IL_0278: Unknown result type (might be due to invalid IL or missing references)
			//IL_0280: Unknown result type (might be due to invalid IL or missing references)
			//IL_0502: Unknown result type (might be due to invalid IL or missing references)
			//IL_0507: Unknown result type (might be due to invalid IL or missing references)
			//IL_050f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0235: Unknown result type (might be due to invalid IL or missing references)
			//IL_023a: Unknown result type (might be due to invalid IL or missing references)
			//IL_023e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0243: Unknown result type (might be due to invalid IL or missing references)
			//IL_0327: Unknown result type (might be due to invalid IL or missing references)
			//IL_032c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0334: Unknown result type (might be due to invalid IL or missing references)
			//IL_03a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_03aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_03b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0430: Unknown result type (might be due to invalid IL or missing references)
			//IL_0435: Unknown result type (might be due to invalid IL or missing references)
			//IL_043d: Unknown result type (might be due to invalid IL or missing references)
			//IL_058d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0592: Unknown result type (might be due to invalid IL or missing references)
			//IL_059a: Unknown result type (might be due to invalid IL or missing references)
			//IL_054f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0554: Unknown result type (might be due to invalid IL or missing references)
			//IL_0558: Unknown result type (might be due to invalid IL or missing references)
			//IL_055d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0258: Unknown result type (might be due to invalid IL or missing references)
			//IL_025a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0367: Unknown result type (might be due to invalid IL or missing references)
			//IL_036c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0370: Unknown result type (might be due to invalid IL or missing references)
			//IL_0375: Unknown result type (might be due to invalid IL or missing references)
			//IL_02e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_02f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_02f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0572: Unknown result type (might be due to invalid IL or missing references)
			//IL_0574: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_038a: Unknown result type (might be due to invalid IL or missing references)
			//IL_038c: Unknown result type (might be due to invalid IL or missing references)
			//IL_030c: Unknown result type (might be due to invalid IL or missing references)
			//IL_030e: Unknown result type (might be due to invalid IL or missing references)
			//IL_01dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_01df: Unknown result type (might be due to invalid IL or missing references)
			//IL_03f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_03f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_03fb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0400: Unknown result type (might be due to invalid IL or missing references)
			//IL_0415: Unknown result type (might be due to invalid IL or missing references)
			//IL_0417: Unknown result type (might be due to invalid IL or missing references)
			//IL_04c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_04c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_04cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_04d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_04e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_04e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_0104: Unknown result type (might be due to invalid IL or missing references)
			//IL_0108: Unknown result type (might be due to invalid IL or missing references)
			//IL_010d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0122: Unknown result type (might be due to invalid IL or missing references)
			//IL_0124: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameFarkleAction diceGameFarkleAction = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				switch (num)
				{
				default:
				{
					cancellationToken.ThrowIfCancellationRequested();
					_003Cfarkle_003E5__2 = diceGameFarkleAction.Action.Farkle;
					List<int> list = ((_003Cfarkle_003E5__2.GuideStepList.Count > 0) ? GuideConfig.Instance.FilterStepIdsForCurrentController((IReadOnlyList<int>)_003Cfarkle_003E5__2.GuideStepList) : new List<int>());
					_003CfirstGuideStepId_003E5__3 = ((list.Count > 0) ? list[0] : 0);
					_003CsecondGuideStepId_003E5__4 = ((list.Count > 1) ? list[1] : 0);
					_003ChasStepGuides_003E5__5 = _003CfirstGuideStepId_003E5__3 > 0 || _003CsecondGuideStepId_003E5__4 > 0;
					_003Cself_003E5__6 = diceGameFarkleAction.IsSelfTurn();
					DiceGameBattleMainView battleMainView = DiceGameMatchController.Instance.BattleMainView;
					if (!_003ChasStepGuides_003E5__5)
					{
						if (battleMainView != null)
						{
							val2 = battleMainView.PlayScoreClearAsync(_003Cself_003E5__6, cancellationToken);
							val = val2.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CExecuteCoreAsync_003Ed__1>(ref val, ref this);
								return;
							}
							goto IL_0159;
						}
						goto IL_0160;
					}
					goto IL_0188;
				}
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0159;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0214;
				case 2:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_028f;
				case 3:
				case 4:
				case 5:
					try
					{
						Awaiter<bool> val3;
						switch (num)
						{
						default:
							if (_003CfirstGuideStepId_003E5__3 > 0)
							{
								val2 = diceGameFarkleAction.PlayRollResultWithGuideAsync(_003CfirstGuideStepId_003E5__3, cancellationToken);
								val = val2.GetAwaiter();
								if (!val.IsCompleted)
								{
									num = (_003C_003E1__state = 3);
									_003C_003Eu__1 = val;
									_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CExecuteCoreAsync_003Ed__1>(ref val, ref this);
									return;
								}
								goto IL_0343;
							}
							val3 = DiceGameBattlePopups.PlayPresentationAsync(EUiViewName.DiceGameRollResultView, false, cancellationToken, 800).GetAwaiter();
							if (!val3.IsCompleted)
							{
								num = (_003C_003E1__state = 4);
								_003C_003Eu__2 = val3;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CExecuteCoreAsync_003Ed__1>(ref val3, ref this);
								return;
							}
							goto IL_03c1;
						case 3:
							val = _003C_003Eu__1;
							_003C_003Eu__1 = default;
							num = (_003C_003E1__state = -1);
							goto IL_0343;
						case 4:
							val3 = _003C_003Eu__2;
							_003C_003Eu__2 = default;
							num = (_003C_003E1__state = -1);
							goto IL_03c1;
						case 5:
							{
								val = _003C_003Eu__1;
								_003C_003Eu__1 = default;
								num = (_003C_003E1__state = -1);
								goto IL_044c;
							}
							IL_044c:
							val.GetResult();
							break;
							IL_03c9:
							if (_003ChasStepGuides_003E5__5)
							{
								DiceGameBattleMainView battleMainView2 = DiceGameMatchController.Instance.BattleMainView;
								if (battleMainView2 == null)
								{
									break;
								}
								val2 = battleMainView2.PlayScoreClearAsync(_003Cself_003E5__6, cancellationToken);
								val = val2.GetAwaiter();
								if (!val.IsCompleted)
								{
									num = (_003C_003E1__state = 5);
									_003C_003Eu__1 = val;
									_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CExecuteCoreAsync_003Ed__1>(ref val, ref this);
									return;
								}
								goto IL_044c;
							}
							goto end_IL_02bf;
							IL_0343:
							val.GetResult();
							goto IL_03c9;
							IL_03c1:
							val3.GetResult();
							goto IL_03c9;
						}
						diceGameFarkleAction.Model.SetRoundBank(Math.Max(0, diceGameFarkleAction.Model.RoundBank - _003Cfarkle_003E5__2.LostScore));
						end_IL_02bf:;
					}
					finally
					{
						if (num < 0 && diceGameFarkleAction.IsCurrent())
						{
							_003CscoreView_003E5__7?.SetFarkleScoreStyle(_003Cself_003E5__6, lost: false);
						}
					}
					if (diceGameFarkleAction.Board != null && diceGameFarkleAction.Board.IsNativeAvailable())
					{
						val2 = diceGameFarkleAction.Board.SetDiceDisplayModeAsync(DiceGameDisplayMode.HideCurrentDice, cancellationToken);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 6);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CExecuteCoreAsync_003Ed__1>(ref val, ref this);
							return;
						}
						goto IL_051e;
					}
					goto IL_0525;
				case 6:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_051e;
				case 7:
					break;
					IL_0214:
					val.GetResult();
					if (diceGameFarkleAction.Board.IsNativeAvailable())
					{
						val2 = diceGameFarkleAction.Board.SetDiceDisplayModeAsync(DiceGameDisplayMode.DimCurrentDice, cancellationToken);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 2);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CExecuteCoreAsync_003Ed__1>(ref val, ref this);
							return;
						}
						goto IL_028f;
					}
					goto IL_0296;
					IL_0296:
					_003CscoreView_003E5__7 = DiceGameMatchController.Instance.BattleMainView;
					_003CscoreView_003E5__7?.SetFarkleScoreStyle(_003Cself_003E5__6, lost: true);
					goto case 3;
					IL_0525:
					if (_003CsecondGuideStepId_003E5__4 > 0)
					{
						diceGameFarkleAction.Model.SetPresentationClockPaused(paused: true);
						break;
					}
					goto end_IL_000e;
					IL_051e:
					val.GetResult();
					goto IL_0525;
					IL_028f:
					val.GetResult();
					goto IL_0296;
					IL_0160:
					diceGameFarkleAction.Model.SetRoundBank(Math.Max(0, diceGameFarkleAction.Model.RoundBank - _003Cfarkle_003E5__2.LostScore));
					goto IL_0188;
					IL_0188:
					diceGameFarkleAction.Model.PrepareRemainingDice();
					diceGameFarkleAction.Model.Fsm.AwaitTurnResolution();
					if (diceGameFarkleAction.Board != null)
					{
						val2 = diceGameFarkleAction.Board.ClearSelectionAndSyncedEffectsAsync(cancellationToken);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CExecuteCoreAsync_003Ed__1>(ref val, ref this);
							return;
						}
						goto IL_0214;
					}
					goto IL_0296;
					IL_0159:
					val.GetResult();
					goto IL_0160;
				}
				try
				{
					Awaiter<bool> val3;
					if (num != 7)
					{
						val3 = diceGameFarkleAction.PlayGuideStepAsync(_003CsecondGuideStepId_003E5__4, cancellationToken).GetAwaiter();
						if (!val3.IsCompleted)
						{
							num = (_003C_003E1__state = 7);
							_003C_003Eu__2 = val3;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CExecuteCoreAsync_003Ed__1>(ref val3, ref this);
							return;
						}
					}
					else
					{
						val3 = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
					}
					val3.GetResult();
				}
				finally
				{
					if (num < 0)
					{
						diceGameFarkleAction.Model.SetPresentationClockPaused(paused: false);
					}
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cfarkle_003E5__2 = null;
				_003CscoreView_003E5__7 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cfarkle_003E5__2 = null;
			_003CscoreView_003E5__7 = null;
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
	private struct _003CPlayRollResultWithGuideAsync_003Ed__2 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CancellationToken cancellationToken;

		private _003C_003Ec__DisplayClass2_0 _003C_003E8__1;

		public DiceGameFarkleAction _003C_003E4__this;

		public int guideStepId;

		private UiManager _003Cui_003E5__2;

		private object _003C_003E7__wrap2;

		private int _003C_003E7__wrap3;

		private UiViewBase _003CpopupView_003E5__5;

		private int _003CopenedId_003E5__6;

		private CancellationTokenSource _003Chold_003E5__7;

		private Awaiter<int?> _003C_003Eu__1;

		private Awaiter<bool> _003C_003Eu__2;

		private Awaiter<int> _003C_003Eu__3;

		private void MoveNext()
		{
			//IL_04e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_04ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_04f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Expected Obj, but got Unknown
			//IL_0106: Unknown result type (might be due to invalid IL or missing references)
			//IL_010b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0113: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_04ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_04b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_04b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_04b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_04ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_04d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_0228: Unknown result type (might be due to invalid IL or missing references)
			//IL_022d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0235: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0338: Unknown result type (might be due to invalid IL or missing references)
			//IL_033d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0345: Unknown result type (might be due to invalid IL or missing references)
			//IL_020d: Unknown result type (might be due to invalid IL or missing references)
			//IL_020f: Unknown result type (might be due to invalid IL or missing references)
			//IL_03d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_03d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_03de: Unknown result type (might be due to invalid IL or missing references)
			//IL_02d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_02de: Unknown result type (might be due to invalid IL or missing references)
			//IL_02f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_02f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_02fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_0303: Unknown result type (might be due to invalid IL or missing references)
			//IL_0308: Unknown result type (might be due to invalid IL or missing references)
			//IL_0393: Unknown result type (might be due to invalid IL or missing references)
			//IL_0398: Unknown result type (might be due to invalid IL or missing references)
			//IL_039c: Unknown result type (might be due to invalid IL or missing references)
			//IL_03a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_031d: Unknown result type (might be due to invalid IL or missing references)
			//IL_031f: Unknown result type (might be due to invalid IL or missing references)
			//IL_03b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_03b8: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameFarkleAction diceGameFarkleAction = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if ((uint)num > 3u)
				{
					if (num == 4)
					{
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0505;
					}
					_003C_003E8__1 = new _003C_003Ec__DisplayClass2_0();
					cancellationToken.ThrowIfCancellationRequested();
					_003Cui_003E5__2 = UiManager.Instance;
					_003C_003E8__1.closed = new UniTaskCompletionSource();
					_003C_003E8__1.viewId = null;
					_003C_003E8__1.didClose = false;
					EventSystem.Instance.Add<EUiViewName, int>(EEventName.CloseView, OnClosed);
					_003C_003E7__wrap2 = null;
					_003C_003E7__wrap3 = 0;
				}
				try
				{
					Awaiter<int?> val2;
					int? result;
					object obj;
					switch (num)
					{
					default:
						val2 = _003Cui_003E5__2.OpenViewAsync(EUiViewName.DiceGameRollResultView, false).GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<int?>, _003CPlayRollResultWithGuideAsync_003Ed__2>(ref val2, ref this);
							return;
						}
						goto IL_0122;
					case 0:
						val2 = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0122;
					case 1:
						try
						{
							if (num != 1)
							{
								val = diceGameFarkleAction.PlayGuideStepAsync(guideStepId, cancellationToken).GetAwaiter();
								if (!val.IsCompleted)
								{
									num = (_003C_003E1__state = 1);
									_003C_003Eu__2 = val;
									_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CPlayRollResultWithGuideAsync_003Ed__2>(ref val, ref this);
									return;
								}
							}
							else
							{
								val = _003C_003Eu__2;
								_003C_003Eu__2 = default;
								num = (_003C_003E1__state = -1);
							}
							val.GetResult();
						}
						finally
						{
							if (num < 0)
							{
								_003CpopupView_003E5__5.ResumeCurrentSequence();
								diceGameFarkleAction.Model.SetPresentationClockPaused(paused: false);
							}
						}
						goto IL_026a;
					case 2:
					case 3:
						{
							try
							{
								Awaiter<int> val3;
								if (num != 2)
								{
									if (num == 3)
									{
										val = _003C_003Eu__2;
										_003C_003Eu__2 = default;
										num = (_003C_003E1__state = -1);
										goto IL_03ed;
									}
									val3 = UniTask.WhenAny(new UniTask[2]
									{
										diceGameFarkleAction.Model.WaitPresentationAsync(800, _003Chold_003E5__7.Token),
										_003C_003E8__1.closed.Task
									}).GetAwaiter();
									if (!val3.IsCompleted)
									{
										num = (_003C_003E1__state = 2);
										_003C_003Eu__3 = val3;
										_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<int>, _003CPlayRollResultWithGuideAsync_003Ed__2>(ref val3, ref this);
										return;
									}
								}
								else
								{
									val3 = _003C_003Eu__3;
									_003C_003Eu__3 = default;
									num = (_003C_003E1__state = -1);
								}
								int result2 = val3.GetResult();
								_003Chold_003E5__7.Cancel();
								cancellationToken.ThrowIfCancellationRequested();
								if ((result2 != 0) | _003C_003E8__1.didClose)
								{
									break;
								}
								val = _003Cui_003E5__2.CloseViewByIdAsync(_003CopenedId_003E5__6).GetAwaiter();
								if (!val.IsCompleted)
								{
									num = (_003C_003E1__state = 3);
									_003C_003Eu__2 = val;
									_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CPlayRollResultWithGuideAsync_003Ed__2>(ref val, ref this);
									return;
								}
								goto IL_03ed;
								IL_03ed:
								val.GetResult();
								cancellationToken.ThrowIfCancellationRequested();
								goto IL_041a;
							}
							finally
							{
								if (num < 0 && _003Chold_003E5__7 != null)
								{
									((IDisposable)_003Chold_003E5__7).Dispose();
								}
							}
						}
						IL_026a:
						cancellationToken.ThrowIfCancellationRequested();
						if (_003C_003E8__1.didClose || _003Cui_003E5__2.GetView(_003CopenedId_003E5__6) == null)
						{
							break;
						}
						_003Chold_003E5__7 = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
						goto case 2;
						IL_0122:
						result = val2.GetResult();
						_003C_003E8__1.viewId = result;
						cancellationToken.ThrowIfCancellationRequested();
						if (_003C_003E8__1.viewId.HasValue)
						{
							int valueOrDefault = _003C_003E8__1.viewId.GetValueOrDefault();
							obj = _003Cui_003E5__2.GetView(valueOrDefault);
						}
						else
						{
							obj = null;
						}
						_003CpopupView_003E5__5 = (UiViewBase)obj;
						if (_003CpopupView_003E5__5 == null || !_003C_003E8__1.viewId.HasValue)
						{
							break;
						}
						_003CopenedId_003E5__6 = _003C_003E8__1.viewId.GetValueOrDefault();
						if (!_003C_003E8__1.didClose)
						{
							diceGameFarkleAction.Model.SetPresentationClockPaused(paused: true);
							_003CpopupView_003E5__5.PauseCurrentSequence();
							goto case 1;
						}
						goto IL_026a;
						IL_041a:
						_003CpopupView_003E5__5 = null;
						_003Chold_003E5__7 = null;
						goto end_IL_0097;
					}
					_003C_003E7__wrap3 = 1;
					end_IL_0097:;
				}
				catch (object obj2)
				{
					_003C_003E7__wrap2 = obj2;
				}
				EventSystem.Instance.Remove(EEventName.CloseView, (Delegate)new Action<EUiViewName, int>(OnClosed));
				if (!_003C_003E8__1.didClose && _003C_003E8__1.viewId.HasValue)
				{
					int valueOrDefault2 = _003C_003E8__1.viewId.GetValueOrDefault();
					if (_003Cui_003E5__2.GetView(valueOrDefault2) != null)
					{
						val = _003Cui_003E5__2.CloseViewByIdAsync(valueOrDefault2).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 4);
							_003C_003Eu__2 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CPlayRollResultWithGuideAsync_003Ed__2>(ref val, ref this);
							return;
						}
						goto IL_0505;
					}
				}
				goto IL_050d;
				IL_0505:
				val.GetResult();
				goto IL_050d;
				IL_050d:
				object obj3 = _003C_003E7__wrap2;
				if (obj3 != null)
				{
					ExceptionDispatchInfo.Capture((obj3 as Exception) ?? throw obj3).Throw();
				}
				int num2 = _003C_003E7__wrap3;
				if (num2 != 1)
				{
					_003C_003E7__wrap2 = null;
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003E8__1 = null;
				_003Cui_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003E8__1 = null;
			_003Cui_003E5__2 = null;
			_003C_003Et__builder.SetResult();
			void OnClosed(EUiViewName closedName, int closedId)
			{
				if (closedName == EUiViewName.DiceGameRollResultView && closedId == ((_003C_003Ec__DisplayClass2_0)(object)this).viewId)
				{
					((_003C_003Ec__DisplayClass2_0)(object)this).didClose = true;
					((_003C_003Ec__DisplayClass2_0)(object)this).closed.TrySetResult();
				}
			}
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

	internal DiceGameFarkleAction(DiceGameMatchActionMsg action)
		: base(action)
	{
	}

	[AsyncStateMachine(typeof(_003CExecuteCoreAsync_003Ed__1))]
	protected override UniTask ExecuteCoreAsync(CancellationToken cancellationToken)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CExecuteCoreAsync_003Ed__1 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.cancellationToken = cancellationToken;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CExecuteCoreAsync_003Ed__1>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPlayRollResultWithGuideAsync_003Ed__2))]
	private UniTask PlayRollResultWithGuideAsync(int guideStepId, CancellationToken cancellationToken)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayRollResultWithGuideAsync_003Ed__2 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.guideStepId = guideStepId;
		obj.cancellationToken = cancellationToken;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayRollResultWithGuideAsync_003Ed__2>(ref obj);
		return obj._003C_003Et__builder.Task;
	}
}
