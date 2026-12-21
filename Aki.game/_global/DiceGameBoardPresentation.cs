using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.ExceptionServices;
using System.Runtime.InteropServices;
using System.Threading;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Effect;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Sharphereal.UniTaskExtensions.Threading.Tasks;
using UnrealEngine;

internal class DiceGameBoardPresentation : IDisposable
{
	private enum NativeCompletion
	{
		Ready,
		Settled,
		Arranged,
		Idle,
		Visuals,
		Remove,
		Pose,
		Immediate
	}

	private sealed class SelectionHaloBinding
	{
		internal int Handle;

		internal USkeletalMeshComponent Mesh;

		internal DiceGameDiceSelectionStyle Style;
	}

	private readonly record struct DieHoverOutlineSlot(int SlotIndex, float Width, FLinearColor Color, bool HasColorTint, FLinearColor ColorTint);

	private sealed class CachedDieHoverOutline
	{
		internal readonly USkeletalMeshComponent Mesh;

		internal readonly DieHoverOutlineSlot[] Slots;

		internal CachedDieHoverOutline(USkeletalMeshComponent mesh, DieHoverOutlineSlot[] slots)
		{
			Mesh = mesh;
			Slots = slots;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass100_0
	{
		public DiceGameBoardPresentation _003C_003E4__this;

		public IReadOnlyList<long> ids;

		internal long _003CPlayUpGrowGoldAsync_003Eb__0()
		{
			return _003C_003E4__this.Native.BeginPose(_003C_003E4__this.Token, ids, DiceGameDicePose.StageFourWobble, 0f, 1f, 0f, hold: false);
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass126_0
	{
		public UniTaskCompletionSource<int> loaded;

		internal void _003CCreateSelectionHaloAsync_003Eb__1(ELoadEffectResult result, int id)
		{
			if (result == ELoadEffectResult.Success)
			{
				loaded.TrySetResult(id);
				return;
			}
			loaded.TrySetException((Exception)new InvalidOperationException($"Dice halo load failed: {result}."));
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass41_0
	{
		public DiceGameBoardPresentation _003C_003E4__this;

		public List<long> selfIds;

		public List<long> opponentIds;

		public List<DiceGameEntityDataComponent> transferred;

		internal long _003CSyncDiceOwnersAsync_003Eb__0()
		{
			return _003C_003E4__this.Native.BeginAddInPrepare(_003C_003E4__this.Token, selfIds, opponentIds);
		}

		internal void _003CSyncDiceOwnersAsync_003Eb__1()
		{
			foreach (DiceGameEntityDataComponent item in transferred)
			{
				_003C_003E4__this.ApplyVisualPath(item.IncId);
			}
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass42_0
	{
		public DiceGameBoardPresentation _003C_003E4__this;

		public List<int> selfIndices;

		public List<int> opponentIndices;

		internal long _003CPlayOpeningDiceRefreshAsync_003Eb__0()
		{
			return _003C_003E4__this.Native.BeginOpeningExchange(_003C_003E4__this.Token, selfIndices, opponentIndices);
		}

		internal void _003CPlayOpeningDiceRefreshAsync_003Eb__1()
		{
			_003C_003E4__this.StartRefreshAudio("play_ui_dice_game_change");
		}

		internal void _003CPlayOpeningDiceRefreshAsync_003Eb__3()
		{
			_003C_003E4__this.StartRefreshAudio("play_ui_dice_game_shuffle");
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass42_1
	{
		public List<FKMDDiceScrambleTarget> selfTargets;

		public List<FKMDDiceScrambleTarget> opponentTargets;

		public _003C_003Ec__DisplayClass42_0 CS_0024_003C_003E8__locals1;

		internal long _003CPlayOpeningDiceRefreshAsync_003Eb__2()
		{
			return CS_0024_003C_003E8__locals1._003C_003E4__this.Native.BeginOpeningScramble(CS_0024_003C_003E8__locals1._003C_003E4__this.Token, selfTargets, opponentTargets);
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass44_0
	{
		public DiceGameBoardPresentation _003C_003E4__this;

		public List<long> ids;

		public List<string> paths;

		internal long _003CUpdateDiceVisualsAsync_003Eb__0()
		{
			return _003C_003E4__this.Native.BeginLoadVisuals(_003C_003E4__this.Token, ids, paths);
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass54_0
	{
		public DiceGameBoardPresentation _003C_003E4__this;

		public bool self;

		internal long _003CPrepareRollAsync_003Eb__1()
		{
			return _003C_003E4__this.Native.BeginPrepare(_003C_003E4__this.Token, self);
		}

		internal long _003CPrepareRollAsync_003Eb__0()
		{
			return _003C_003E4__this.Native.BeginDisplay(_003C_003E4__this.Token, DiceGameDisplayMode.Normal);
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass57_0
	{
		public DiceGameBoardPresentation _003C_003E4__this;

		public float baseRate;

		public CancellationToken ct;

		public DiceGameLastDieTimeline timeline;

		public IReadOnlyList<DiceGameDiceFaceTarget> targets;

		public bool diceSettled;

		public DiceGameBattleMainView lastDieCameraView;

		public long trackedDieIncId;
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass62_0
	{
		public DiceGameBoardPresentation _003C_003E4__this;

		public DiceGameBattleMainView lastDieCameraView;

		public long trackedDieIncId;

		public bool shouldPlayMultiRollAudio;

		public IReadOnlyList<DiceGameDiceFaceTarget> targets;

		internal void _003CExecuteDropUntilSettledAsync_003Eb__0()
		{
			_003C_003E4__this.StopShakeLoopAudio();
			lastDieCameraView?.BeginLastDieSpringArmFollow(trackedDieIncId);
			if (shouldPlayMultiRollAudio)
			{
				_003C_003E4__this.StopActiveRollAudio();
				_003C_003E4__this.ActiveRollAudioHandle = AudioSystem.Instance.PostEvent("play_ui_dice_game_move_all");
			}
		}

		internal long _003CExecuteDropUntilSettledAsync_003Eb__1()
		{
			return _003C_003E4__this.Native.BeginThrow(_003C_003E4__this.Token, targets);
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass74_0
	{
		public DiceGameBoardPresentation _003C_003E4__this;

		public IReadOnlyList<DiceGameDiceFaceTarget> targets;

		public List<(DiceGameDiceEffectComponent Component, int Handle)> prepared;

		public DiceGameDiceFx? effect;

		internal long _003CPlayFaceChangeAsync_003Eb__0()
		{
			return _003C_003E4__this.Native.BeginFaceChange(_003C_003E4__this.Token, targets);
		}

		internal long _003CPlayFaceChangeAsync_003Eb__1()
		{
			return _003C_003E4__this.Native.BeginFaceChange(_003C_003E4__this.Token, targets);
		}

		internal void _003CPlayFaceChangeAsync_003Eb__2()
		{
			foreach (var item in prepared)
			{
				item.Component.StartPrepared(item.Handle);
			}
			if (effect == DiceGameDiceFx.SphereBurstRed && prepared.Count > 0)
			{
				AudioSystem.Instance.PostEvent("play_ui_dice_game_skill_light_gold");
			}
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass79_0
	{
		public DiceGameBoardPresentation _003C_003E4__this;

		public IReadOnlyList<long> ids;

		internal long _003CCollectDiceAsync_003Eb__0()
		{
			return _003C_003E4__this.Native.BeginCollect(_003C_003E4__this.Token, ids);
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass82_0
	{
		public DiceGameBoardPresentation _003C_003E4__this;

		public DiceGameDisplayMode mode;

		internal long _003CSetDiceDisplayModeAsync_003Eb__0()
		{
			return _003C_003E4__this.Native.BeginDisplay(_003C_003E4__this.Token, mode);
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass87_0
	{
		public DiceGameBoardPresentation _003C_003E4__this;

		public bool self;

		public long id;

		internal long _003CAddDiceAsync_003Eb__0()
		{
			return _003C_003E4__this.Native.BeginAdd(_003C_003E4__this.Token, self, id, 5);
		}

		internal void _003CAddDiceAsync_003Eb__1()
		{
			_003C_003E4__this.ApplyVisualPath(id);
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass88_0
	{
		public DiceGameBoardPresentation _003C_003E4__this;

		public IReadOnlyList<long> selfIds;

		public IReadOnlyList<long> opponentIds;

		public List<long> ids;

		internal long _003CAddDiceToPrepareAreaAsync_003Eb__0()
		{
			return _003C_003E4__this.Native.BeginAddInPrepare(_003C_003E4__this.Token, selfIds, opponentIds);
		}

		internal void _003CAddDiceToPrepareAreaAsync_003Eb__1()
		{
			foreach (long item in ids)
			{
				_003C_003E4__this.ApplyVisualPath(item);
			}
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass93_0
	{
		public DiceGameBoardPresentation _003C_003E4__this;

		public long id;

		internal long _003CRemoveDiceAsync_003Eb__0()
		{
			return _003C_003E4__this.Native.BeginRemove(_003C_003E4__this.Token, id);
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CAddDiceAsync_003Ed__87 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DiceGameBoardPresentation _003C_003E4__this;

		public bool self;

		public long id;

		public float? playRate;

		public CancellationToken ct;

		private _003C_003Ec__DisplayClass87_0 _003C_003E8__1;

		private UniTask _003Cmotion_003E5__2;

		private object _003C_003E7__wrap2;

		private int _003C_003E7__wrap3;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0304: Unknown result type (might be due to invalid IL or missing references)
			//IL_0309: Unknown result type (might be due to invalid IL or missing references)
			//IL_0388: Unknown result type (might be due to invalid IL or missing references)
			//IL_038d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0339: Unknown result type (might be due to invalid IL or missing references)
			//IL_033e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0346: Unknown result type (might be due to invalid IL or missing references)
			//IL_03bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_03c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_03ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0280: Unknown result type (might be due to invalid IL or missing references)
			//IL_0285: Unknown result type (might be due to invalid IL or missing references)
			//IL_031e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0320: Unknown result type (might be due to invalid IL or missing references)
			//IL_0402: Unknown result type (might be due to invalid IL or missing references)
			//IL_03a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_03a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Expected Obj, but got Unknown
			//IL_029a: Unknown result type (might be due to invalid IL or missing references)
			//IL_029c: Unknown result type (might be due to invalid IL or missing references)
			//IL_014a: Unknown result type (might be due to invalid IL or missing references)
			//IL_014f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0157: Unknown result type (might be due to invalid IL or missing references)
			//IL_010c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0111: Unknown result type (might be due to invalid IL or missing references)
			//IL_0115: Unknown result type (might be due to invalid IL or missing references)
			//IL_011a: Unknown result type (might be due to invalid IL or missing references)
			//IL_012f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0131: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameBoardPresentation diceGameBoardPresentation = _003C_003E4__this;
			try
			{
				if ((uint)num <= 3u)
				{
					goto IL_008d;
				}
				_003C_003E8__1 = new _003C_003Ec__DisplayClass87_0();
				_003C_003E8__1._003C_003E4__this = _003C_003E4__this;
				_003C_003E8__1.self = self;
				_003C_003E8__1.id = id;
				float value = playRate ?? DiceGameMatchModel.Instance.PlaybackSpeed;
				if (diceGameBoardPresentation.Native != null)
				{
					diceGameBoardPresentation.AppearanceSource = new UniTaskCompletionSource();
					goto IL_008d;
				}
				goto end_IL_000e;
				IL_008d:
				try
				{
					Awaiter val;
					switch (num)
					{
					default:
						_003Cmotion_003E5__2 = diceGameBoardPresentation.RunAsync(NativeCompletion.Idle, () => _003C_003E8__1._003C_003E4__this.Native.BeginAdd(_003C_003E8__1._003C_003E4__this.Token, _003C_003E8__1.self, _003C_003E8__1.id, 5), ct, () =>
						{
							_003C_003E8__1._003C_003E4__this.ApplyVisualPath(_003C_003E8__1.id);
						}, value);
						_003C_003E7__wrap3 = 0;
						goto case 0;
					case 0:
					{
						try
						{
							if (num != 0)
							{
								UniTask val2 = diceGameBoardPresentation.PlayAddedEffectsAsync(new List<long> { _003C_003E8__1.id }, ct, value);
								val = val2.GetAwaiter();
								if (!val.IsCompleted)
								{
									num = (_003C_003E1__state = 0);
									_003C_003Eu__1 = val;
									_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CAddDiceAsync_003Ed__87>(ref val, ref this);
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
						catch (OperationCanceledException ex) when (((Func<bool>)delegate
						{
							// Could not convert BlockContainer to single expression
							_003C_003E7__wrap2 = ex;
							return ct.IsCancellationRequested || diceGameBoardPresentation.IsCancelled();
						}).Invoke())
						{
							_003C_003E7__wrap3 = 1;
						}
						catch (DiceGameActionExecutionException ex2)
						{
							_003C_003E7__wrap2 = ex2;
							_003C_003E7__wrap3 = 2;
						}
						catch (Exception value2)
						{
							Log.Instance.Error((ELogModule)202, (ELogAuthor)59, $"[DiceGame] dice effect degraded Operation=AddDice/SpawnEffect Target={_003C_003E8__1.id} Token={diceGameBoardPresentation.Token} MatchVersion={diceGameBoardPresentation.Version} Error={value2}", default(ReadOnlySpan<(string, object)>));
						}
						int num2 = _003C_003E7__wrap3;
						if (num2 == 1)
						{
							goto case 1;
						}
						if (num2 != 2)
						{
							goto IL_037b;
						}
						val = _003Cmotion_003E5__2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 2);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CAddDiceAsync_003Ed__87>(ref val, ref this);
							return;
						}
						goto IL_0355;
					}
					case 1:
						try
						{
							if (num != 1)
							{
								val = _003Cmotion_003E5__2.GetAwaiter();
								if (!val.IsCompleted)
								{
									num = (_003C_003E1__state = 1);
									_003C_003Eu__1 = val;
									_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CAddDiceAsync_003Ed__87>(ref val, ref this);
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
						catch (OperationCanceledException)
						{
						}
						ExceptionDispatchInfo.Capture((_003C_003E7__wrap2 as Exception) ?? throw _003C_003E7__wrap2).Throw();
						goto IL_037b;
					case 2:
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0355;
					case 3:
						{
							val = _003C_003Eu__1;
							_003C_003Eu__1 = default;
							num = (_003C_003E1__state = -1);
							break;
						}
						IL_037b:
						_003C_003E7__wrap2 = null;
						val = _003Cmotion_003E5__2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 3);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CAddDiceAsync_003Ed__87>(ref val, ref this);
							return;
						}
						break;
						IL_0355:
						val.GetResult();
						ExceptionDispatchInfo.Capture((_003C_003E7__wrap2 as Exception) ?? throw _003C_003E7__wrap2).Throw();
						goto IL_037b;
					}
					val.GetResult();
					diceGameBoardPresentation.CaptureGroundedHaloHeights(new _003C_003Ez__ReadOnlySingleElementList<long>(_003C_003E8__1.id));
					diceGameBoardPresentation.RefreshSelectionHaloPositions();
					_003Cmotion_003E5__2 = default;
				}
				finally
				{
					if (num < 0)
					{
						diceGameBoardPresentation.AppearanceSource = null;
					}
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003E8__1 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003E8__1 = null;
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
	private struct _003CAddDiceToPrepareAreaAsync_003Ed__88 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DiceGameBoardPresentation _003C_003E4__this;

		public IReadOnlyList<long> selfIds;

		public IReadOnlyList<long> opponentIds;

		public float? playRate;

		public CancellationToken ct;

		private _003C_003Ec__DisplayClass88_0 _003C_003E8__1;

		private UniTask _003Cmotion_003E5__2;

		private object _003C_003E7__wrap2;

		private int _003C_003E7__wrap3;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_034c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0351: Unknown result type (might be due to invalid IL or missing references)
			//IL_03d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_03d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0381: Unknown result type (might be due to invalid IL or missing references)
			//IL_0386: Unknown result type (might be due to invalid IL or missing references)
			//IL_038e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0405: Unknown result type (might be due to invalid IL or missing references)
			//IL_040a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0412: Unknown result type (might be due to invalid IL or missing references)
			//IL_011d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0122: Unknown result type (might be due to invalid IL or missing references)
			//IL_02fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0302: Unknown result type (might be due to invalid IL or missing references)
			//IL_030a: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_02cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0366: Unknown result type (might be due to invalid IL or missing references)
			//IL_0368: Unknown result type (might be due to invalid IL or missing references)
			//IL_043f: Unknown result type (might be due to invalid IL or missing references)
			//IL_03ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_03ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d5: Expected Obj, but got Unknown
			//IL_02e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_02e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0188: Unknown result type (might be due to invalid IL or missing references)
			//IL_018d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0195: Unknown result type (might be due to invalid IL or missing references)
			//IL_014a: Unknown result type (might be due to invalid IL or missing references)
			//IL_014f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0153: Unknown result type (might be due to invalid IL or missing references)
			//IL_0158: Unknown result type (might be due to invalid IL or missing references)
			//IL_016d: Unknown result type (might be due to invalid IL or missing references)
			//IL_016f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameBoardPresentation diceGameBoardPresentation = _003C_003E4__this;
			try
			{
				if ((uint)num <= 3u)
				{
					goto IL_00d6;
				}
				_003C_003E8__1 = new _003C_003Ec__DisplayClass88_0();
				_003C_003E8__1._003C_003E4__this = _003C_003E4__this;
				_003C_003E8__1.selfIds = selfIds;
				_003C_003E8__1.opponentIds = opponentIds;
				float value = playRate ?? DiceGameMatchModel.Instance.PlaybackSpeed;
				if (diceGameBoardPresentation.Native != null)
				{
					_003C_003E8__1.ids = new List<long>();
					_003C_003E8__1.ids.AddRange(_003C_003E8__1.selfIds);
					_003C_003E8__1.ids.AddRange(_003C_003E8__1.opponentIds);
					diceGameBoardPresentation.AppearanceSource = new UniTaskCompletionSource();
					goto IL_00d6;
				}
				goto end_IL_000e;
				IL_00d6:
				try
				{
					Awaiter val;
					switch (num)
					{
					default:
						_003Cmotion_003E5__2 = diceGameBoardPresentation.RunAsync(NativeCompletion.Idle, () => _003C_003E8__1._003C_003E4__this.Native.BeginAddInPrepare(_003C_003E8__1._003C_003E4__this.Token, _003C_003E8__1.selfIds, _003C_003E8__1.opponentIds), ct, () =>
						{
							foreach (long item in _003C_003E8__1.ids)
							{
								_003C_003E8__1._003C_003E4__this.ApplyVisualPath(item);
							}
						}, value);
						_003C_003E7__wrap3 = 0;
						goto case 0;
					case 0:
					{
						try
						{
							if (num != 0)
							{
								UniTask val2 = diceGameBoardPresentation.PlayAddedEffectsAsync(_003C_003E8__1.ids, ct, value);
								val = val2.GetAwaiter();
								if (!val.IsCompleted)
								{
									num = (_003C_003E1__state = 0);
									_003C_003Eu__1 = val;
									_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CAddDiceToPrepareAreaAsync_003Ed__88>(ref val, ref this);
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
						catch (OperationCanceledException ex) when (((Func<bool>)delegate
						{
							// Could not convert BlockContainer to single expression
							_003C_003E7__wrap2 = ex;
							return ct.IsCancellationRequested || diceGameBoardPresentation.IsCancelled();
						}).Invoke())
						{
							_003C_003E7__wrap3 = 1;
						}
						catch (DiceGameActionExecutionException ex2)
						{
							_003C_003E7__wrap2 = ex2;
							_003C_003E7__wrap3 = 2;
						}
						catch (Exception value2)
						{
							Log.Instance.Error((ELogModule)202, (ELogAuthor)59, $"[DiceGame] dice effect degraded Operation=AddDiceToPrepareArea/SpawnEffect Targets={string.Join(",", _003C_003E8__1.ids)} Token={diceGameBoardPresentation.Token} MatchVersion={diceGameBoardPresentation.Version} Error={value2}", default(ReadOnlySpan<(string, object)>));
						}
						int num2 = _003C_003E7__wrap3;
						if (num2 == 1)
						{
							goto case 1;
						}
						if (num2 != 2)
						{
							goto IL_03c3;
						}
						val = _003Cmotion_003E5__2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 2);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CAddDiceToPrepareAreaAsync_003Ed__88>(ref val, ref this);
							return;
						}
						goto IL_039d;
					}
					case 1:
						try
						{
							if (num != 1)
							{
								val = _003Cmotion_003E5__2.GetAwaiter();
								if (!val.IsCompleted)
								{
									num = (_003C_003E1__state = 1);
									_003C_003Eu__1 = val;
									_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CAddDiceToPrepareAreaAsync_003Ed__88>(ref val, ref this);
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
						catch (OperationCanceledException)
						{
						}
						ExceptionDispatchInfo.Capture((_003C_003E7__wrap2 as Exception) ?? throw _003C_003E7__wrap2).Throw();
						goto IL_03c3;
					case 2:
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_039d;
					case 3:
						{
							val = _003C_003Eu__1;
							_003C_003Eu__1 = default;
							num = (_003C_003E1__state = -1);
							break;
						}
						IL_03c3:
						_003C_003E7__wrap2 = null;
						val = _003Cmotion_003E5__2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 3);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CAddDiceToPrepareAreaAsync_003Ed__88>(ref val, ref this);
							return;
						}
						break;
						IL_039d:
						val.GetResult();
						ExceptionDispatchInfo.Capture((_003C_003E7__wrap2 as Exception) ?? throw _003C_003E7__wrap2).Throw();
						goto IL_03c3;
					}
					val.GetResult();
					diceGameBoardPresentation.CaptureGroundedHaloHeights(_003C_003E8__1.ids);
					_003Cmotion_003E5__2 = default;
				}
				finally
				{
					if (num < 0)
					{
						diceGameBoardPresentation.AppearanceSource = null;
					}
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003E8__1 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003E8__1 = null;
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
	private struct _003CArrangeDiceAsync_003Ed__75 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DiceGameBoardPresentation _003C_003E4__this;

		public bool expandScoreOnStart;

		public float? playRate;

		public CancellationToken ct;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameBoardPresentation diceGameBoardPresentation = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00df;
				}
				DiceGameBoardPresentation diceGameBoardPresentation2 = _003C_003E4__this;
				bool expandScoreOnStart = this.expandScoreOnStart;
				float value = playRate ?? DiceGameMatchModel.Instance.PlaybackSpeed;
				if (diceGameBoardPresentation.Native != null)
				{
					UniTask val2 = diceGameBoardPresentation.RunAsync(NativeCompletion.Arranged, () => diceGameBoardPresentation2.Native.BeginArrange(diceGameBoardPresentation2.Token), ct, () =>
					{
						AudioSystem.Instance.PostEvent("play_ui_dice_game_reselect");
						if (expandScoreOnStart)
						{
							bool isSelfTurn = DiceGameMatchModel.Instance.IsSelfTurn;
							DiceGameMatchController.Instance.BattleMainView?.ExpandScoreForArrangedDice(isSelfTurn, isSelfTurn);
						}
					}, value);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CArrangeDiceAsync_003Ed__75>(ref val, ref this);
						return;
					}
					goto IL_00df;
				}
				goto end_IL_000e;
				IL_00df:
				val.GetResult();
				diceGameBoardPresentation.RefreshSelectionHaloPositions();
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
	private struct _003CClearRoundDiceEffectsAsync_003Ed__106 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DiceGameBoardPresentation _003C_003E4__this;

		public CancellationToken ct;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameBoardPresentation diceGameBoardPresentation = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = diceGameBoardPresentation.ClearSelectionAndSyncedEffectsAsync(ct);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CClearRoundDiceEffectsAsync_003Ed__106>(ref val2, ref this);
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
				IEnumerator<DiceGameDiceEffectComponent> enumerator = diceGameBoardPresentation.GetEffectComponents().GetEnumerator();
				try
				{
					while (enumerator.MoveNext())
					{
						DiceGameDiceEffectComponent current = enumerator.Current;
						current.ClearActionLoops((DiceGameDiceShowClearType)1);
						current.ClearActionLoops((DiceGameDiceShowClearType)2);
					}
				}
				finally
				{
					if (num < 0)
					{
						enumerator?.Dispose();
					}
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
	private struct _003CCollectDiceAsync_003Ed__79 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DiceGameBoardPresentation _003C_003E4__this;

		public IReadOnlyList<long> ids;

		public float? playRate;

		public CancellationToken ct;

		private _003C_003Ec__DisplayClass79_0 _003C_003E8__1;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_0104: Unknown result type (might be due to invalid IL or missing references)
			//IL_010c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameBoardPresentation diceGameBoardPresentation = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_011b;
				}
				_003C_003E8__1 = new _003C_003Ec__DisplayClass79_0();
				_003C_003E8__1._003C_003E4__this = _003C_003E4__this;
				_003C_003E8__1.ids = ids;
				float value = playRate ?? DiceGameMatchModel.Instance.PlaybackSpeed;
				if (diceGameBoardPresentation.Native != null && _003C_003E8__1.ids.Count > 0)
				{
					UniTask val2 = diceGameBoardPresentation.RunAsync(NativeCompletion.Ready, () => _003C_003E8__1._003C_003E4__this.Native.BeginCollect(_003C_003E8__1._003C_003E4__this.Token, _003C_003E8__1.ids), ct, () =>
					{
						AudioSystem.Instance.PostEvent("play_ui_dice_game_side");
					}, value);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCollectDiceAsync_003Ed__79>(ref val, ref this);
						return;
					}
					goto IL_011b;
				}
				goto end_IL_000e;
				IL_011b:
				val.GetResult();
				diceGameBoardPresentation.ClearOnSideActionLoops(_003C_003E8__1.ids);
				diceGameBoardPresentation.RefreshSelectionHaloPositions();
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003E8__1 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003E8__1 = null;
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
	private struct _003CCollectSelectedDiceAsync_003Ed__78 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CancellationToken ct;

		public DiceGameBoardPresentation _003C_003E4__this;

		public IReadOnlyList<int> ids;

		private float _003CplayRate_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_0169: Unknown result type (might be due to invalid IL or missing references)
			//IL_016e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0172: Unknown result type (might be due to invalid IL or missing references)
			//IL_0177: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_018c: Unknown result type (might be due to invalid IL or missing references)
			//IL_018e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0271: Unknown result type (might be due to invalid IL or missing references)
			//IL_0276: Unknown result type (might be due to invalid IL or missing references)
			//IL_027a: Unknown result type (might be due to invalid IL or missing references)
			//IL_027f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0294: Unknown result type (might be due to invalid IL or missing references)
			//IL_0296: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameBoardPresentation diceGameBoardPresentation = _003C_003E4__this;
			try
			{
				bool flag;
				UniTask val2;
				Awaiter val;
				List<long> list;
				IEnumerator<int> enumerator;
				switch (num)
				{
				default:
					_003CplayRate_003E5__2 = DiceGameMatchModel.Instance.PlaybackSpeed;
					ct.ThrowIfCancellationRequested();
					if (diceGameBoardPresentation.Native != null && ids.Count != 0)
					{
						if (!diceGameBoardPresentation.Enabled)
						{
							throw new DiceGameActionExecutionException(DiceGameActionAbortReason.RuntimeMissing, "Native flow session unavailable during Grab.");
						}
						flag = false;
						if (diceGameBoardPresentation.IsSettled())
						{
							diceGameBoardPresentation.SyncSortPoints(DiceGameMatchModel.Instance);
							val2 = diceGameBoardPresentation.ArrangeDiceAsync(ct, _003CplayRate_003E5__2, expandScoreOnStart: true);
							val = val2.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCollectSelectedDiceAsync_003Ed__78>(ref val, ref this);
								return;
							}
							goto IL_00ef;
						}
						bool isSelfTurn = DiceGameMatchModel.Instance.IsSelfTurn;
						DiceGameMatchController.Instance.BattleMainView?.SetScoreCollapsed(isSelfTurn, collapsed: false);
						goto IL_011e;
					}
					goto end_IL_000e;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00ef;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01c3;
				case 2:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_01c3:
					val.GetResult();
					goto IL_01ca;
					IL_01ca:
					diceGameBoardPresentation.CheckCurrent(ct);
					list = new List<long>(ids.Count);
					enumerator = ids.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							int current = enumerator.Current;
							list.Add(current);
						}
					}
					finally
					{
						if (num < 0)
						{
							enumerator?.Dispose();
						}
					}
					enumerator = ids.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							int current2 = enumerator.Current;
							diceGameBoardPresentation.ReturnSelectionHalo(current2);
						}
					}
					finally
					{
						if (num < 0)
						{
							enumerator?.Dispose();
						}
					}
					val2 = diceGameBoardPresentation.CollectDiceAsync(list, ct, _003CplayRate_003E5__2);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCollectSelectedDiceAsync_003Ed__78>(ref val, ref this);
						return;
					}
					break;
					IL_00ef:
					val.GetResult();
					flag = true;
					goto IL_011e;
					IL_011e:
					diceGameBoardPresentation.SyncDiceInteraction(ids, legal: true);
					if (flag || !DiceGameMatchModel.Instance.IsSelfTurn)
					{
						DiceGameMatchController.Instance.BattleMainView?.RefreshDicePresentation(ids);
						val2 = DiceGameMatchModel.Instance.WaitPresentationAsync(diceGameBoardPresentation.GetSelectionConfirmDurationMs(), ct);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCollectSelectedDiceAsync_003Ed__78>(ref val, ref this);
							return;
						}
						goto IL_01c3;
					}
					goto IL_01ca;
				}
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
	private struct _003CCompleteSelectionHaloBindingAsync_003Ed__132 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public int incId;

		public SelectionHaloBinding binding;

		public DiceGameBoardPresentation _003C_003E4__this;

		private int _003Chandle_003E5__2;

		private int _003CtargetId_003E5__3;

		private SelectionHaloBinding _003Ctarget_003E5__4;

		private Awaiter<int> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameBoardPresentation diceGameBoardPresentation = _003C_003E4__this;
			try
			{
				if (num != 0)
				{
					_003Chandle_003E5__2 = 0;
					_003CtargetId_003E5__3 = incId;
					_003Ctarget_003E5__4 = binding;
				}
				try
				{
					Awaiter<int> val;
					if (num != 0)
					{
						val = diceGameBoardPresentation.CreateSelectionHaloAsync().GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<int>, _003CCompleteSelectionHaloBindingAsync_003Ed__132>(ref val, ref this);
							return;
						}
					}
					else
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
					}
					int result = val.GetResult();
					_003Chandle_003E5__2 = result;
					if (!diceGameBoardPresentation.IsCancelled())
					{
						if (!diceGameBoardPresentation.SelectionHaloByDice.TryGetValue(incId, out SelectionHaloBinding value) || value != binding)
						{
							value = null;
							Dictionary<int, SelectionHaloBinding>.Enumerator enumerator = diceGameBoardPresentation.SelectionHaloByDice.GetEnumerator();
							try
							{
								while (enumerator.MoveNext())
								{
									KeyValuePair<int, SelectionHaloBinding> current = enumerator.Current;
									if (current.Value.Handle == 0)
									{
										_003CtargetId_003E5__3 = current.Key;
										value = current.Value;
										break;
									}
								}
							}
							finally
							{
								if (num < 0)
								{
									((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
								}
							}
						}
						if (value == null)
						{
							diceGameBoardPresentation.AvailableSelectionHalos.Add(_003Chandle_003E5__2);
						}
						else
						{
							_003Ctarget_003E5__4 = value;
							value.Handle = _003Chandle_003E5__2;
							diceGameBoardPresentation.ApplySelectionHalo(value, diceGameBoardPresentation.GroundedHaloHeights[_003CtargetId_003E5__3]);
						}
						diceGameBoardPresentation.CreatingSelectionHalos.Remove(_003Chandle_003E5__2);
					}
				}
				catch (Exception value2)
				{
					if (!diceGameBoardPresentation.IsCancelled())
					{
						if (_003Chandle_003E5__2 != 0)
						{
							diceGameBoardPresentation.CreatingSelectionHalos.Remove(_003Chandle_003E5__2);
							if (EffectSystem.Instance.IsValid(_003Chandle_003E5__2))
							{
								EffectSystem.Instance.StopEffectById(_003Chandle_003E5__2, "[DiceGame][SelectionHaloPool]", immediately: true);
							}
						}
						if (diceGameBoardPresentation.SelectionHaloByDice.TryGetValue(_003CtargetId_003E5__3, out SelectionHaloBinding value3) && value3 == _003Ctarget_003E5__4)
						{
							diceGameBoardPresentation.SelectionHaloByDice.Remove(_003CtargetId_003E5__3);
						}
						Log.Instance.Error((ELogModule)202, (ELogAuthor)59, $"[DiceGame] halo creation failed IncId={incId} Error={value2}", default(ReadOnlySpan<(string, object)>));
					}
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Ctarget_003E5__4 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Ctarget_003E5__4 = null;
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
	private struct _003CCreateSelectionHaloAsync_003Ed__126 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<int> _003C_003Et__builder;

		public DiceGameBoardPresentation _003C_003E4__this;

		private int _003Chandle_003E5__2;

		private Awaiter<int> _003C_003Eu__1;

		private Awaiter _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_0205: Unknown result type (might be due to invalid IL or missing references)
			//IL_020a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0212: Unknown result type (might be due to invalid IL or missing references)
			//IL_0267: Unknown result type (might be due to invalid IL or missing references)
			//IL_026c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0274: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_02cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_02d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0229: Unknown result type (might be due to invalid IL or missing references)
			//IL_022e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0232: Unknown result type (might be due to invalid IL or missing references)
			//IL_0237: Unknown result type (might be due to invalid IL or missing references)
			//IL_028a: Unknown result type (might be due to invalid IL or missing references)
			//IL_028f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0293: Unknown result type (might be due to invalid IL or missing references)
			//IL_0298: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_024c: Unknown result type (might be due to invalid IL or missing references)
			//IL_024e: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_02af: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0101: Unknown result type (might be due to invalid IL or missing references)
			//IL_0105: Unknown result type (might be due to invalid IL or missing references)
			//IL_010a: Unknown result type (might be due to invalid IL or missing references)
			//IL_010e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0113: Unknown result type (might be due to invalid IL or missing references)
			//IL_0120: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameBoardPresentation diceGameBoardPresentation = _003C_003E4__this;
			int result;
			try
			{
				_003C_003Ec__DisplayClass126_0 obj = default;
				if ((uint)num > 2u)
				{
					obj = new _003C_003Ec__DisplayClass126_0();
					if (diceGameBoardPresentation.IsCancelled())
					{
						throw new OperationCanceledException();
					}
					int num2 = 0;
					Dictionary<int, SelectionHaloBinding>.ValueCollection.Enumerator enumerator = diceGameBoardPresentation.SelectionHaloByDice.Values.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							if (enumerator.Current.Handle != 0)
							{
								num2++;
							}
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						}
					}
					if (diceGameBoardPresentation.AvailableSelectionHalos.Count + num2 + diceGameBoardPresentation.CreatingSelectionHalos.Count >= 16)
					{
						throw new InvalidOperationException("Dice halo pool exceeded the board capacity.");
					}
					obj.loaded = new UniTaskCompletionSource<int>();
					FRotator val = new FRotator(0f, 0f, 0f);
					FVectorDouble val2 = new FVectorDouble(0.0, 0.0, 0.0);
					FVectorDouble val3 = new FVectorDouble(1.0, 1.0, 1.0);
					FVector val4 = FVectorDouble.op_Implicit(ref val3);
					FTransformDouble value = new FTransformDouble(ref val, ref val2, ref val4);
					_003Chandle_003E5__2 = EffectSystem.Instance.SpawnEffect((UObject?)(object)GlobalData.World, new Nullable(value), diceGameBoardPresentation.SelectionHaloPath, "[DiceGame][SelectionHaloPool]", new SkeletalMeshEffectContext(null, (UObject?)(object)GlobalData.World), EEffectType.UiScene3D, (int id) =>
					{
						EffectSystem.Instance.SetEffectHidden(id, bHidden: true, "[DiceGame][SelectionHaloPool]");
						EffectSystem.Instance.FreezeHandle(id, freeze: true);
						EffectSystem.Instance.SetTimeScale(id, DiceGameMatchModel.Instance.PlaybackSpeed);
					}, obj._003CCreateSelectionHaloAsync_003Eb__1, null, prepare: false, forceCreateActor: true);
					if (_003Chandle_003E5__2 == 0)
					{
						throw new InvalidOperationException("Dice halo failed to spawn.");
					}
					diceGameBoardPresentation.CreatingSelectionHalos.Add(_003Chandle_003E5__2, obj.loaded);
				}
				try
				{
					Awaiter<int> val6;
					Awaiter val5;
					UniTask val7;
					switch (num)
					{
					default:
						val6 = obj.loaded.Task.GetAwaiter();
						if (!val6.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val6;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<int>, _003CCreateSelectionHaloAsync_003Ed__126>(ref val6, ref this);
							return;
						}
						goto IL_0221;
					case 0:
						val6 = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0221;
					case 1:
						val5 = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0283;
					case 2:
						{
							val5 = _003C_003Eu__2;
							_003C_003Eu__2 = default;
							num = (_003C_003E1__state = -1);
							break;
						}
						IL_0283:
						val5.GetResult();
						val7 = UniTaskEx.NextFrame();
						val5 = val7.GetAwaiter();
						if (!val5.IsCompleted)
						{
							num = (_003C_003E1__state = 2);
							_003C_003Eu__2 = val5;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateSelectionHaloAsync_003Ed__126>(ref val5, ref this);
							return;
						}
						break;
						IL_0221:
						val6.GetResult();
						val7 = UniTaskEx.NextFrame();
						val5 = val7.GetAwaiter();
						if (!val5.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__2 = val5;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateSelectionHaloAsync_003Ed__126>(ref val5, ref this);
							return;
						}
						goto IL_0283;
					}
					val5.GetResult();
					if (diceGameBoardPresentation.IsCancelled())
					{
						throw new OperationCanceledException();
					}
					if (!EffectSystem.Instance.HandleSeekToTime(_003Chandle_003E5__2, diceGameBoardPresentation.HaloWarmupSeconds, autoLoop: false))
					{
						throw new InvalidOperationException("Dice halo must be a loop effect.");
					}
					UNiagaraComponent sureNiagaraComponent = EffectSystem.Instance.GetSureNiagaraComponent(_003Chandle_003E5__2);
					diceGameBoardPresentation.WarmupSelectionHaloNiagara(sureNiagaraComponent, pauseAfterWarmup: true);
					result = _003Chandle_003E5__2;
				}
				catch
				{
					if (!diceGameBoardPresentation.IsCancelled() && EffectSystem.Instance.IsValid(_003Chandle_003E5__2))
					{
						EffectSystem.Instance.StopEffectById(_003Chandle_003E5__2, "[DiceGame][SelectionHaloPool]", immediately: true);
					}
					diceGameBoardPresentation.CreatingSelectionHalos.Remove(_003Chandle_003E5__2);
					throw;
				}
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
	private struct _003CDriveLastDiePlaybackRateAsync_003Ed__58 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DiceGameBoardPresentation _003C_003E4__this;

		public CancellationToken ct;

		public double startTimeMs;

		public float initialTimelineSeconds;

		public float baseRate;

		public DiceGameLastDieTimeline timeline;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_011b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0120: Unknown result type (might be due to invalid IL or missing references)
			//IL_0128: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_0103: Unknown result type (might be due to invalid IL or missing references)
			//IL_0105: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameBoardPresentation diceGameBoardPresentation = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0137;
				}
				if (diceGameBoardPresentation.Native != null && diceGameBoardPresentation.Native.ClientDriven)
				{
					goto IL_013e;
				}
				goto end_IL_000e;
				IL_013e:
				if (!ct.IsCancellationRequested)
				{
					diceGameBoardPresentation.CheckCurrent(ct);
					double num2 = ((GlobalData.GameInstance != null) ? Time.Instance.Now : ((double)Environment.TickCount64));
					float num3 = (float)(Math.Max(0.0, num2 - startTimeMs) * 0.001);
					float elapsedSeconds = initialTimelineSeconds + num3 * baseRate;
					float playRate = baseRate * timeline.EvaluateSpeed(elapsedSeconds);
					if (diceGameBoardPresentation.Native.IsSessionValid(diceGameBoardPresentation.Token))
					{
						diceGameBoardPresentation.Native.SetPlaybackRate(diceGameBoardPresentation.Token, playRate);
					}
					UniTask val2 = UniTaskExtensions.AttachExternalCancellation(UniTaskEx.Delay(16, true, (PlayerLoopTiming)0, default(CancellationToken), false), ct);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CDriveLastDiePlaybackRateAsync_003Ed__58>(ref val, ref this);
						return;
					}
					goto IL_0137;
				}
				goto end_IL_000e;
				IL_0137:
				val.GetResult();
				goto IL_013e;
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
	private struct _003CEnsureDicePreparedForThrowAsync_003Ed__59 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DiceGameBoardPresentation _003C_003E4__this;

		public bool self;

		public CancellationToken ct;

		public float rate;

		public int targetCount;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_0173: Unknown result type (might be due to invalid IL or missing references)
			//IL_0178: Unknown result type (might be due to invalid IL or missing references)
			//IL_017f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_013a: Unknown result type (might be due to invalid IL or missing references)
			//IL_013f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0143: Unknown result type (might be due to invalid IL or missing references)
			//IL_0148: Unknown result type (might be due to invalid IL or missing references)
			//IL_015c: Unknown result type (might be due to invalid IL or missing references)
			//IL_015d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameBoardPresentation diceGameBoardPresentation = _003C_003E4__this;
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
						goto IL_018e;
					}
					val2 = diceGameBoardPresentation.PrepareRollAsync(self, ct, rate);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CEnsureDicePreparedForThrowAsync_003Ed__59>(ref val, ref this);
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
				if (diceGameBoardPresentation.Native != null && targetCount != diceGameBoardPresentation.Native.GetActiveDiceCount(diceGameBoardPresentation.Token, self))
				{
					int num2 = 0;
					IEnumerator<DiceGameDiceEntityRecord> enumerator = diceGameBoardPresentation.Native.GetDiceInfos(diceGameBoardPresentation.Token).GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							if (enumerator.Current.IsPlayer1 == self)
							{
								num2++;
							}
						}
					}
					finally
					{
						if (num < 0)
						{
							enumerator?.Dispose();
						}
					}
					if (targetCount != num2)
					{
						throw new InvalidOperationException("Throw target count differs from native dice set.");
					}
					val2 = diceGameBoardPresentation.RestoreAllDiceForRollAsync(self, ct, rate);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CEnsureDicePreparedForThrowAsync_003Ed__59>(ref val, ref this);
						return;
					}
					goto IL_018e;
				}
				goto end_IL_000e;
				IL_018e:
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
	private struct _003CExecuteDropUntilSettledAsync_003Ed__62 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DiceGameBoardPresentation _003C_003E4__this;

		public DiceGameBattleMainView lastDieCameraView;

		public IReadOnlyList<DiceGameDiceFaceTarget> targets;

		public CancellationToken ct;

		public float rate;

		private _003C_003Ec__DisplayClass62_0 _003C_003E8__1;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0110: Unknown result type (might be due to invalid IL or missing references)
			//IL_0115: Unknown result type (might be due to invalid IL or missing references)
			//IL_011d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00db: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameBoardPresentation diceGameBoardPresentation = _003C_003E4__this;
			try
			{
				Action afterBegin = default;
				if (num != 0)
				{
					_003C_003E8__1 = new _003C_003Ec__DisplayClass62_0();
					_003C_003E8__1._003C_003E4__this = _003C_003E4__this;
					_003C_003E8__1.lastDieCameraView = lastDieCameraView;
					_003C_003E8__1.targets = targets;
					_003C_003E8__1.trackedDieIncId = _003C_003E8__1.targets[0].IncId;
					_003C_003E8__1.shouldPlayMultiRollAudio = _003C_003E8__1.targets.Count >= 2;
					afterBegin = () =>
					{
						_003C_003E8__1._003C_003E4__this.StopShakeLoopAudio();
						_003C_003E8__1.lastDieCameraView?.BeginLastDieSpringArmFollow(_003C_003E8__1.trackedDieIncId);
						if (_003C_003E8__1.shouldPlayMultiRollAudio)
						{
							_003C_003E8__1._003C_003E4__this.StopActiveRollAudio();
							_003C_003E8__1._003C_003E4__this.ActiveRollAudioHandle = AudioSystem.Instance.PostEvent("play_ui_dice_game_move_all");
						}
					};
				}
				try
				{
					Awaiter val2;
					if (num != 0)
					{
						UniTask val = diceGameBoardPresentation.RunAsync(NativeCompletion.Settled, () => _003C_003E8__1._003C_003E4__this.Native.BeginThrow(_003C_003E8__1._003C_003E4__this.Token, _003C_003E8__1.targets), ct, afterBegin, rate);
						val2 = val.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CExecuteDropUntilSettledAsync_003Ed__62>(ref val2, ref this);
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
				finally
				{
					if (num < 0)
					{
						if (ct.IsCancellationRequested || diceGameBoardPresentation.IsCancelled())
						{
							diceGameBoardPresentation.StopActiveRollAudio();
						}
						else if (_003C_003E8__1.shouldPlayMultiRollAudio)
						{
							diceGameBoardPresentation.ActiveRollAudioHandle = 0;
						}
					}
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003E8__1 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003E8__1 = null;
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
	private struct _003CFlushSwipeHoverPoseBeforeOperationAsync_003Ed__171 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DiceGameBoardPresentation _003C_003E4__this;

		public CancellationToken ct;

		private int _003CflushStart_003E5__2;

		private Awaiter _003C_003Eu__1;

		private long _003CbeforeClearFrame_003E5__3;

		private int _003CclearStart_003E5__4;

		private void MoveNext()
		{
			//IL_010c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0111: Unknown result type (might be due to invalid IL or missing references)
			//IL_0118: Unknown result type (might be due to invalid IL or missing references)
			//IL_02eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_02f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_02f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00de: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_02bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_02d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_02d5: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameBoardPresentation diceGameBoardPresentation = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0127;
				}
				if (num == 1)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0306;
				}
				FDiceGameNativePlaybackState val2;
				if (diceGameBoardPresentation.Native == null || !diceGameBoardPresentation.Native.ClientDriven)
				{
					diceGameBoardPresentation.AppliedPoseLiftIds.Clear();
				}
				else
				{
					val2 = diceGameBoardPresentation.Native.CapturePlayback(diceGameBoardPresentation.Token);
					if (!val2.bValid)
					{
						diceGameBoardPresentation.AppliedPoseLiftIds.Clear();
					}
					else if (diceGameBoardPresentation.AppliedPoseLiftIds.Count != 0 || !val2.bPoseFinished)
					{
						_003CflushStart_003E5__2 = Environment.TickCount;
						goto IL_0164;
					}
				}
				goto end_IL_000e;
				IL_0306:
				val.GetResult();
				goto IL_0243;
				IL_0164:
				UniTask val3;
				if (!val2.bPoseFinished)
				{
					diceGameBoardPresentation.CheckCurrent(ct);
					if (Environment.TickCount - _003CflushStart_003E5__2 < 1000)
					{
						val3 = UniTaskExtensions.AttachExternalCancellation(UniTaskEx.Delay(16, true, (PlayerLoopTiming)0, default(CancellationToken), false), ct);
						val = val3.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CFlushSwipeHoverPoseBeforeOperationAsync_003Ed__171>(ref val, ref this);
							return;
						}
						goto IL_0127;
					}
				}
				if (diceGameBoardPresentation.AppliedPoseLiftIds.Count != 0)
				{
					diceGameBoardPresentation.ScratchPoseTargetIds.Clear();
					HashSet<int>.Enumerator enumerator = diceGameBoardPresentation.AppliedPoseLiftIds.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							int current = enumerator.Current;
							diceGameBoardPresentation.ScratchPoseTargetIds.Add(current);
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						}
					}
					diceGameBoardPresentation.AppliedPoseLiftIds.Clear();
					diceGameBoardPresentation.RefreshEffectiveNativeHoveredDie();
					if (val2.bPoseFinished && (val2.bSettled || val2.bArranged))
					{
						_003CbeforeClearFrame_003E5__3 = val2.AppliedFrame;
						if (diceGameBoardPresentation.Native.BeginPose(diceGameBoardPresentation.Token, diceGameBoardPresentation.ScratchPoseTargetIds, DiceGameDicePose.Clear, 0f, 1f, 0.001f, hold: false) != 0L)
						{
							_003CclearStart_003E5__4 = Environment.TickCount;
							goto IL_0243;
						}
					}
				}
				goto end_IL_000e;
				IL_0243:
				diceGameBoardPresentation.CheckCurrent(ct);
				val2 = diceGameBoardPresentation.Native.CapturePlayback(diceGameBoardPresentation.Token);
				if (val2.bValid && (val2.AppliedFrame <= _003CbeforeClearFrame_003E5__3 || !val2.bPoseFinished) && Environment.TickCount - _003CclearStart_003E5__4 < 1000)
				{
					val3 = UniTaskExtensions.AttachExternalCancellation(UniTaskEx.Delay(16, true, (PlayerLoopTiming)0, default(CancellationToken), false), ct);
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CFlushSwipeHoverPoseBeforeOperationAsync_003Ed__171>(ref val, ref this);
						return;
					}
					goto IL_0306;
				}
				goto end_IL_000e;
				IL_0127:
				val.GetResult();
				diceGameBoardPresentation.CheckCurrent(ct);
				val2 = diceGameBoardPresentation.Native.CapturePlayback(diceGameBoardPresentation.Token);
				if (val2.bValid)
				{
					goto IL_0164;
				}
				diceGameBoardPresentation.AppliedPoseLiftIds.Clear();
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
	private struct _003CHoldShakeAsync_003Ed__72 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CancellationToken ct;

		public DiceGameBoardPresentation _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameBoardPresentation diceGameBoardPresentation = _003C_003E4__this;
			try
			{
				try
				{
					if (num != 0)
					{
						goto IL_0014;
					}
					Awaiter val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0087;
					IL_0087:
					val.GetResult();
					diceGameBoardPresentation.CheckCurrent(ct);
					if (diceGameBoardPresentation.PendingOperation == 0L && diceGameBoardPresentation.Native.CapturePlayback(diceGameBoardPresentation.Token).bShaking && !diceGameBoardPresentation.Native.StartShake(diceGameBoardPresentation.Token))
					{
						throw new InvalidOperationException("Dice shake acceleration was rejected.");
					}
					goto IL_0014;
					IL_0014:
					UniTask val2 = UniTaskExtensions.AttachExternalCancellation(UniTaskEx.Delay(600, true, (PlayerLoopTiming)0, default(CancellationToken), false), ct);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CHoldShakeAsync_003Ed__72>(ref val, ref this);
						return;
					}
					goto IL_0087;
				}
				catch (OperationCanceledException)
				{
				}
				catch (Exception value)
				{
					Log.Instance.Error((ELogModule)202, (ELogAuthor)59, $"[DiceGame] shake hold failed: {value}", default(ReadOnlySpan<(string, object)>));
					diceGameBoardPresentation.Cancel();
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
	private struct _003CPlayAddedEffectsAsync_003Ed__90 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public float? playRate;

		public DiceGameBoardPresentation _003C_003E4__this;

		public IReadOnlyList<long> ids;

		public CancellationToken ct;

		private float _003Crate_003E5__2;

		private List<(DiceGameDiceEffectComponent Component, int Handle)> _003Cprepared_003E5__3;

		private Awaiter _003C_003Eu__1;

		private IEnumerator<long> _003C_003E7__wrap3;

		private List<(DiceGameDiceEffectComponent Component, int Handle)> _003C_003E7__wrap4;

		private DiceGameDiceEffectComponent _003C_003E7__wrap5;

		private Awaiter<int> _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0318: Unknown result type (might be due to invalid IL or missing references)
			//IL_031d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0325: Unknown result type (might be due to invalid IL or missing references)
			//IL_03aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_03af: Unknown result type (might be due to invalid IL or missing references)
			//IL_03b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_04cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_04d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_04d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_0187: Unknown result type (might be due to invalid IL or missing references)
			//IL_018c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0194: Unknown result type (might be due to invalid IL or missing references)
			//IL_02da: Unknown result type (might be due to invalid IL or missing references)
			//IL_02df: Unknown result type (might be due to invalid IL or missing references)
			//IL_02e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_02e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_02fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_0348: Unknown result type (might be due to invalid IL or missing references)
			//IL_034d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0351: Unknown result type (might be due to invalid IL or missing references)
			//IL_0357: Invalid comparison between Unknown and I4
			//IL_0149: Unknown result type (might be due to invalid IL or missing references)
			//IL_014e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0152: Unknown result type (might be due to invalid IL or missing references)
			//IL_0157: Unknown result type (might be due to invalid IL or missing references)
			//IL_016c: Unknown result type (might be due to invalid IL or missing references)
			//IL_016e: Unknown result type (might be due to invalid IL or missing references)
			//IL_022a: Unknown result type (might be due to invalid IL or missing references)
			//IL_022f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0233: Unknown result type (might be due to invalid IL or missing references)
			//IL_036c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0371: Unknown result type (might be due to invalid IL or missing references)
			//IL_0375: Unknown result type (might be due to invalid IL or missing references)
			//IL_037a: Unknown result type (might be due to invalid IL or missing references)
			//IL_038f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0391: Unknown result type (might be due to invalid IL or missing references)
			//IL_024a: Unknown result type (might be due to invalid IL or missing references)
			//IL_024f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0251: Unknown result type (might be due to invalid IL or missing references)
			//IL_0254: Unknown result type (might be due to invalid IL or missing references)
			//IL_0256: Invalid comparison between Unknown and I4
			//IL_026a: Unknown result type (might be due to invalid IL or missing references)
			//IL_026f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0273: Unknown result type (might be due to invalid IL or missing references)
			//IL_0278: Unknown result type (might be due to invalid IL or missing references)
			//IL_0466: Unknown result type (might be due to invalid IL or missing references)
			//IL_028d: Unknown result type (might be due to invalid IL or missing references)
			//IL_028f: Unknown result type (might be due to invalid IL or missing references)
			//IL_048e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0493: Unknown result type (might be due to invalid IL or missing references)
			//IL_0497: Unknown result type (might be due to invalid IL or missing references)
			//IL_049c: Unknown result type (might be due to invalid IL or missing references)
			//IL_04b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_04b3: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameBoardPresentation diceGameBoardPresentation = _003C_003E4__this;
			try
			{
				if ((uint)num > 5u)
				{
					_003Crate_003E5__2 = playRate ?? DiceGameMatchModel.Instance.PlaybackSpeed;
					_003Cprepared_003E5__3 = new List<(DiceGameDiceEffectComponent, int)>();
				}
				try
				{
					UniTask val2;
					Awaiter val;
					List<UniTask> list;
					List<(DiceGameDiceEffectComponent, int)>.Enumerator enumerator;
					UniTaskCompletionSource? appearanceSource;
					bool flag;
					switch (num)
					{
					default:
						val2 = diceGameBoardPresentation.WaitAddedVisualsReadyAsync(ids, ct);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayAddedEffectsAsync_003Ed__90>(ref val, ref this);
							return;
						}
						goto IL_00cc;
					case 0:
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_00cc;
					case 1:
						try
						{
							if (num != 1)
							{
								goto IL_01d2;
							}
							Awaiter<int> val3 = _003C_003Eu__2;
							_003C_003Eu__2 = default;
							num = (_003C_003E1__state = -1);
							goto IL_01a3;
							IL_01a3:
							int result = val3.GetResult();
							_003C_003E7__wrap4.Add((_003C_003E7__wrap5, result));
							_003C_003E7__wrap4 = null;
							_003C_003E7__wrap5 = null;
							goto IL_01d2;
							IL_01d2:
							if (_003C_003E7__wrap3.MoveNext())
							{
								long current = _003C_003E7__wrap3.Current;
								DiceGameDiceEffectComponent effectComponent = diceGameBoardPresentation.GetEffectComponent(current);
								if (effectComponent == null)
								{
									throw new InvalidOperationException("Added dice effect component missing.");
								}
								_003C_003E7__wrap4 = _003Cprepared_003E5__3;
								_003C_003E7__wrap5 = effectComponent;
								val3 = effectComponent.PrepareAsync(DiceGameDiceFx.Spawn, ct, _003Crate_003E5__2).GetAwaiter();
								if (!val3.IsCompleted)
								{
									num = (_003C_003E1__state = 1);
									_003C_003Eu__2 = val3;
									_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<int>, _003CPlayAddedEffectsAsync_003Ed__90>(ref val3, ref this);
									return;
								}
								goto IL_01a3;
							}
						}
						finally
						{
							if (num < 0 && _003C_003E7__wrap3 != null)
							{
								_003C_003E7__wrap3.Dispose();
							}
						}
						_003C_003E7__wrap3 = null;
						goto IL_033b;
					case 2:
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_02c4;
					case 3:
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0334;
					case 4:
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_03c6;
					case 5:
						{
							val = _003C_003Eu__1;
							_003C_003Eu__1 = default;
							num = (_003C_003E1__state = -1);
							break;
						}
						IL_03c6:
						val.GetResult();
						goto IL_03cd;
						IL_00cc:
						val.GetResult();
						_003C_003E7__wrap3 = ids.GetEnumerator();
						goto case 1;
						IL_03cd:
						enumerator = _003Cprepared_003E5__3.GetEnumerator();
						try
						{
							while (enumerator.MoveNext())
							{
								(DiceGameDiceEffectComponent, int) current2 = enumerator.Current;
								current2.Item1.StartPrepared(current2.Item2);
							}
						}
						finally
						{
							if (num < 0)
							{
								((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
							}
						}
						if (_003Cprepared_003E5__3.Count > 0)
						{
							AudioSystem.Instance.PostEvent("play_ui_dice_game_skill_add");
						}
						list = new List<UniTask>();
						enumerator = _003Cprepared_003E5__3.GetEnumerator();
						try
						{
							while (enumerator.MoveNext())
							{
								(DiceGameDiceEffectComponent, int) current3 = enumerator.Current;
								list.Add(current3.Item1.WaitFinishedAsync(current3.Item2, ct));
							}
						}
						finally
						{
							if (num < 0)
							{
								((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
							}
						}
						val2 = UniTask.WhenAll((IEnumerable<UniTask>)list);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 5);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayAddedEffectsAsync_003Ed__90>(ref val, ref this);
							return;
						}
						break;
						IL_033b:
						appearanceSource = diceGameBoardPresentation.AppearanceSource;
						if (appearanceSource != null)
						{
							val2 = appearanceSource.Task;
							if ((int)val2.Status == 0)
							{
								diceGameBoardPresentation.CheckCurrent(ct);
								UniTaskCompletionSource? operationSource = diceGameBoardPresentation.OperationSource;
								Nullable val4;
								if (operationSource == null)
								{
									val4 = null;
								}
								else
								{
									val2 = operationSource.Task;
									val4 = val2.Status;
								}
								Nullable val5 = val4;
								if (val5.HasValue)
								{
									UniTaskStatus valueOrDefault = val5.GetValueOrDefault();
									if (valueOrDefault - 2 <= 1)
									{
										flag = true;
										goto IL_0260;
									}
								}
								flag = false;
								goto IL_0260;
							}
						}
						if (diceGameBoardPresentation.AppearanceSource != null)
						{
							val2 = diceGameBoardPresentation.AppearanceSource.Task;
							val = val2.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 4);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayAddedEffectsAsync_003Ed__90>(ref val, ref this);
								return;
							}
							goto IL_03c6;
						}
						goto IL_03cd;
						IL_02c4:
						val.GetResult();
						goto IL_02cb;
						IL_02cb:
						val2 = UniTaskEx.Delay(16, true, (PlayerLoopTiming)0, default(CancellationToken), false);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 3);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayAddedEffectsAsync_003Ed__90>(ref val, ref this);
							return;
						}
						goto IL_0334;
						IL_0334:
						val.GetResult();
						goto IL_033b;
						IL_0260:
						if (flag)
						{
							val2 = diceGameBoardPresentation.OperationSource.Task;
							val = val2.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 2);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayAddedEffectsAsync_003Ed__90>(ref val, ref this);
								return;
							}
							goto IL_02c4;
						}
						goto IL_02cb;
					}
					val.GetResult();
				}
				finally
				{
					if (num < 0)
					{
						List<(DiceGameDiceEffectComponent, int)>.Enumerator enumerator = _003Cprepared_003E5__3.GetEnumerator();
						try
						{
							while (enumerator.MoveNext())
							{
								(DiceGameDiceEffectComponent, int) current4 = enumerator.Current;
								current4.Item1.Release(current4.Item2);
							}
						}
						finally
						{
							if (num < 0)
							{
								((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
							}
						}
					}
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cprepared_003E5__3 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cprepared_003E5__3 = null;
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
	private struct _003CPlayCopyAsync_003Ed__99 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DiceGameBoardPresentation _003C_003E4__this;

		public CancellationToken ct;

		public long sourceIncId;

		public long targetIncId;

		private DiceGameDiceEffectComponent _003Ccomponent_003E5__2;

		private int _003Chandle_003E5__3;

		private Awaiter<int> _003C_003Eu__1;

		private Awaiter _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_017c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0181: Unknown result type (might be due to invalid IL or missing references)
			//IL_0189: Unknown result type (might be due to invalid IL or missing references)
			//IL_0141: Unknown result type (might be due to invalid IL or missing references)
			//IL_0146: Unknown result type (might be due to invalid IL or missing references)
			//IL_014a: Unknown result type (might be due to invalid IL or missing references)
			//IL_014f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_0164: Unknown result type (might be due to invalid IL or missing references)
			//IL_0166: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameBoardPresentation diceGameBoardPresentation = _003C_003E4__this;
			try
			{
				Awaiter<int> val2;
				if (num != 0)
				{
					if (num == 1)
					{
						goto IL_00fe;
					}
					diceGameBoardPresentation.CheckCurrent(ct);
					_003Ccomponent_003E5__2 = diceGameBoardPresentation.GetEffectComponent(sourceIncId) ?? throw new InvalidOperationException("Copy source die is unavailable.");
					FVectorDouble val = ((USceneComponent)(diceGameBoardPresentation.GetDiceMesh(targetIncId) ?? throw new InvalidOperationException("Copy target die is unavailable."))).D_K2_GetComponentLocation();
					FVector value = FVectorDouble.op_Implicit(ref val);
					DiceGameDiceEffectComponent diceGameDiceEffectComponent = _003Ccomponent_003E5__2;
					CancellationToken cancellationToken = ct;
					Nullable copyStartPosition = value;
					val2 = diceGameDiceEffectComponent.PrepareAsync(DiceGameDiceFx.Copy, cancellationToken, null, copyStartPosition).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<int>, _003CPlayCopyAsync_003Ed__99>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				int result = val2.GetResult();
				_003Chandle_003E5__3 = result;
				goto IL_00fe;
				IL_00fe:
				try
				{
					Awaiter val4;
					if (num != 1)
					{
						diceGameBoardPresentation.CheckCurrent(ct);
						_003Ccomponent_003E5__2.StartPrepared(_003Chandle_003E5__3);
						AudioSystem.Instance.PostEvent("play_ui_dice_game_skill_transmit");
						UniTask val3 = _003Ccomponent_003E5__2.WaitFinishedAsync(_003Chandle_003E5__3, ct);
						val4 = val3.GetAwaiter();
						if (!val4.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__2 = val4;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayCopyAsync_003Ed__99>(ref val4, ref this);
							return;
						}
					}
					else
					{
						val4 = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
					}
					val4.GetResult();
				}
				finally
				{
					if (num < 0)
					{
						_003Ccomponent_003E5__2.Release(_003Chandle_003E5__3);
					}
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Ccomponent_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Ccomponent_003E5__2 = null;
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
	private struct _003CPlayEffectBatchAsync_003Ed__101 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public float? playRate;

		public IReadOnlyList<long> ids;

		public DiceGameBoardPresentation _003C_003E4__this;

		public DiceGameDiceFx fx;

		public CancellationToken ct;

		private float _003Crate_003E5__2;

		private List<(DiceGameDiceEffectComponent Component, int Handle)> _003Cprepared_003E5__3;

		private IEnumerator<long> _003C_003E7__wrap3;

		private List<(DiceGameDiceEffectComponent Component, int Handle)> _003C_003E7__wrap4;

		private DiceGameDiceEffectComponent _003C_003E7__wrap5;

		private Awaiter<int> _003C_003Eu__1;

		private Awaiter _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_02ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_02bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0109: Unknown result type (might be due to invalid IL or missing references)
			//IL_010e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0116: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_0254: Unknown result type (might be due to invalid IL or missing references)
			//IL_027c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0281: Unknown result type (might be due to invalid IL or missing references)
			//IL_0285: Unknown result type (might be due to invalid IL or missing references)
			//IL_028a: Unknown result type (might be due to invalid IL or missing references)
			//IL_029f: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a1: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameBoardPresentation diceGameBoardPresentation = _003C_003E4__this;
			try
			{
				if ((uint)num > 1u)
				{
					_003Crate_003E5__2 = playRate ?? DiceGameMatchModel.Instance.PlaybackSpeed;
					_003Cprepared_003E5__3 = new List<(DiceGameDiceEffectComponent, int)>();
				}
				try
				{
					Awaiter val;
					if (num != 0)
					{
						if (num == 1)
						{
							val = _003C_003Eu__2;
							_003C_003Eu__2 = default;
							num = (_003C_003E1__state = -1);
							goto IL_02d6;
						}
						_003C_003E7__wrap3 = ids.GetEnumerator();
					}
					try
					{
						if (num != 0)
						{
							goto IL_0154;
						}
						Awaiter<int> val2 = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0125;
						IL_0125:
						int result = val2.GetResult();
						_003C_003E7__wrap4.Add((_003C_003E7__wrap5, result));
						_003C_003E7__wrap4 = null;
						_003C_003E7__wrap5 = null;
						goto IL_0154;
						IL_0154:
						if (_003C_003E7__wrap3.MoveNext())
						{
							long current = _003C_003E7__wrap3.Current;
							DiceGameDiceEffectComponent effectComponent = diceGameBoardPresentation.GetEffectComponent(current);
							if (effectComponent == null)
							{
								throw new InvalidOperationException("Dice effect target missing.");
							}
							_003C_003E7__wrap4 = _003Cprepared_003E5__3;
							_003C_003E7__wrap5 = effectComponent;
							val2 = effectComponent.PrepareAsync(fx, ct, _003Crate_003E5__2).GetAwaiter();
							if (!val2.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val2;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<int>, _003CPlayEffectBatchAsync_003Ed__101>(ref val2, ref this);
								return;
							}
							goto IL_0125;
						}
					}
					finally
					{
						if (num < 0 && _003C_003E7__wrap3 != null)
						{
							_003C_003E7__wrap3.Dispose();
						}
					}
					_003C_003E7__wrap3 = null;
					List<(DiceGameDiceEffectComponent, int)>.Enumerator enumerator = _003Cprepared_003E5__3.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							(DiceGameDiceEffectComponent, int) current2 = enumerator.Current;
							current2.Item1.StartPrepared(current2.Item2);
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						}
					}
					if (_003Cprepared_003E5__3.Count > 0)
					{
						if (fx == DiceGameDiceFx.SphereBurstRed)
						{
							AudioSystem.Instance.PostEvent("play_ui_dice_game_skill_light_gold");
						}
						else
						{
							DiceGameDiceFx diceGameDiceFx = fx;
							if ((uint)(diceGameDiceFx - 3) <= 1u)
							{
								AudioSystem.Instance.PostEvent("play_ui_dice_game_skill_light_purple");
							}
						}
					}
					List<UniTask> list = new List<UniTask>();
					enumerator = _003Cprepared_003E5__3.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							(DiceGameDiceEffectComponent, int) current3 = enumerator.Current;
							list.Add(current3.Item1.WaitFinishedAsync(current3.Item2, ct));
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						}
					}
					UniTask val3 = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__2 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayEffectBatchAsync_003Ed__101>(ref val, ref this);
						return;
					}
					goto IL_02d6;
					IL_02d6:
					val.GetResult();
				}
				finally
				{
					if (num < 0)
					{
						List<(DiceGameDiceEffectComponent, int)>.Enumerator enumerator = _003Cprepared_003E5__3.GetEnumerator();
						try
						{
							while (enumerator.MoveNext())
							{
								(DiceGameDiceEffectComponent, int) current4 = enumerator.Current;
								current4.Item1.Release(current4.Item2);
							}
						}
						finally
						{
							if (num < 0)
							{
								((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
							}
						}
					}
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cprepared_003E5__3 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cprepared_003E5__3 = null;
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
	private struct _003CPlayFaceChangeAsync_003Ed__74 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DiceGameBoardPresentation _003C_003E4__this;

		public IReadOnlyList<DiceGameDiceFaceTarget> targets;

		public DiceGameDiceFx? effect;

		public CancellationToken ct;

		private _003C_003Ec__DisplayClass74_0 _003C_003E8__1;

		private float _003Crate_003E5__2;

		private Awaiter _003C_003Eu__1;

		private IEnumerator<DiceGameDiceFaceTarget> _003C_003E7__wrap2;

		private DiceGameDiceEffectComponent _003Ccomponent_003E5__4;

		private Awaiter<int> _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_0368: Unknown result type (might be due to invalid IL or missing references)
			//IL_036d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0374: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0202: Unknown result type (might be due to invalid IL or missing references)
			//IL_020a: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0303: Unknown result type (might be due to invalid IL or missing references)
			//IL_032c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0331: Unknown result type (might be due to invalid IL or missing references)
			//IL_0335: Unknown result type (might be due to invalid IL or missing references)
			//IL_033a: Unknown result type (might be due to invalid IL or missing references)
			//IL_034e: Unknown result type (might be due to invalid IL or missing references)
			//IL_034f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameBoardPresentation diceGameBoardPresentation = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00f7;
				}
				if ((uint)(num - 1) <= 1u)
				{
					goto IL_0140;
				}
				_003C_003E8__1 = new _003C_003Ec__DisplayClass74_0();
				_003C_003E8__1._003C_003E4__this = _003C_003E4__this;
				_003C_003E8__1.targets = targets;
				_003C_003E8__1.effect = effect;
				UniTask val2;
				if (diceGameBoardPresentation.Native != null)
				{
					if (!_003C_003E8__1.effect.HasValue)
					{
						val2 = diceGameBoardPresentation.RunAsync(NativeCompletion.Settled, () => _003C_003E8__1._003C_003E4__this.Native.BeginFaceChange(_003C_003E8__1._003C_003E4__this.Token, _003C_003E8__1.targets), ct);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayFaceChangeAsync_003Ed__74>(ref val, ref this);
							return;
						}
						goto IL_00f7;
					}
					diceGameBoardPresentation.CheckCurrent(ct);
					_003Crate_003E5__2 = DiceGameMatchModel.Instance.PlaybackSpeed;
					_003C_003E8__1.prepared = new List<(DiceGameDiceEffectComponent, int)>(_003C_003E8__1.targets.Count);
					goto IL_0140;
				}
				goto end_IL_000e;
				IL_0140:
				try
				{
					if (num != 1)
					{
						if (num == 2)
						{
							val = _003C_003Eu__1;
							_003C_003Eu__1 = default;
							num = (_003C_003E1__state = -1);
							goto IL_0383;
						}
						_003C_003E7__wrap2 = _003C_003E8__1.targets.GetEnumerator();
					}
					try
					{
						if (num != 1)
						{
							goto IL_0246;
						}
						Awaiter<int> val3 = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0219;
						IL_0219:
						int result = val3.GetResult();
						_003C_003E8__1.prepared.Add((_003Ccomponent_003E5__4, result));
						_003Ccomponent_003E5__4 = null;
						goto IL_0246;
						IL_0246:
						if (_003C_003E7__wrap2.MoveNext())
						{
							_003Ccomponent_003E5__4 = diceGameBoardPresentation.GetEffectComponent(_003C_003E7__wrap2.Current.IncId);
							val3 = _003Ccomponent_003E5__4.PrepareAsync(_003C_003E8__1.effect.Value, ct, _003Crate_003E5__2).GetAwaiter();
							if (!val3.IsCompleted)
							{
								num = (_003C_003E1__state = 1);
								_003C_003Eu__2 = val3;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<int>, _003CPlayFaceChangeAsync_003Ed__74>(ref val3, ref this);
								return;
							}
							goto IL_0219;
						}
					}
					finally
					{
						if (num < 0 && _003C_003E7__wrap2 != null)
						{
							_003C_003E7__wrap2.Dispose();
						}
					}
					_003C_003E7__wrap2 = null;
					List<UniTask> list = new List<UniTask>(_003C_003E8__1.prepared.Count + 1) { diceGameBoardPresentation.RunAsync(NativeCompletion.Settled, () => _003C_003E8__1._003C_003E4__this.Native.BeginFaceChange(_003C_003E8__1._003C_003E4__this.Token, _003C_003E8__1.targets), ct, () =>
					{
						foreach (var item in _003C_003E8__1.prepared)
						{
							item.Component.StartPrepared(item.Handle);
						}
						if (_003C_003E8__1.effect == DiceGameDiceFx.SphereBurstRed && _003C_003E8__1.prepared.Count > 0)
						{
							AudioSystem.Instance.PostEvent("play_ui_dice_game_skill_light_gold");
						}
					}, _003Crate_003E5__2) };
					List<(DiceGameDiceEffectComponent, int)>.Enumerator enumerator = _003C_003E8__1.prepared.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							(DiceGameDiceEffectComponent, int) current = enumerator.Current;
							list.Add(current.Item1.WaitFinishedAsync(current.Item2, ct));
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						}
					}
					val2 = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayFaceChangeAsync_003Ed__74>(ref val, ref this);
						return;
					}
					goto IL_0383;
					IL_0383:
					val.GetResult();
				}
				finally
				{
					if (num < 0)
					{
						List<(DiceGameDiceEffectComponent, int)>.Enumerator enumerator = _003C_003E8__1.prepared.GetEnumerator();
						try
						{
							while (enumerator.MoveNext())
							{
								(DiceGameDiceEffectComponent, int) current2 = enumerator.Current;
								current2.Item1.Release(current2.Item2);
							}
						}
						finally
						{
							if (num < 0)
							{
								((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
							}
						}
					}
				}
				goto end_IL_000e;
				IL_00f7:
				val.GetResult();
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003E8__1 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003E8__1 = null;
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
	private struct _003CPlayInitialAppearanceAsync_003Ed__53 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DiceGameBoardPresentation _003C_003E4__this;

		public CancellationToken ct;

		public bool animate;

		private long _003Cframe_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_014b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0150: Unknown result type (might be due to invalid IL or missing references)
			//IL_0157: Unknown result type (might be due to invalid IL or missing references)
			//IL_0107: Unknown result type (might be due to invalid IL or missing references)
			//IL_0112: Unknown result type (might be due to invalid IL or missing references)
			//IL_0117: Unknown result type (might be due to invalid IL or missing references)
			//IL_011b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0120: Unknown result type (might be due to invalid IL or missing references)
			//IL_0134: Unknown result type (might be due to invalid IL or missing references)
			//IL_0135: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameBoardPresentation diceGameBoardPresentation = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0166;
				}
				if (diceGameBoardPresentation.Native != null && diceGameBoardPresentation.Native.ClientDriven && !diceGameBoardPresentation.InitialAppearanceStarted)
				{
					diceGameBoardPresentation.CheckCurrent(ct);
					diceGameBoardPresentation.InitialAppearanceStarted = true;
					diceGameBoardPresentation.Native.SetPlaybackRate(diceGameBoardPresentation.Token, DiceGameMatchModel.Instance.PlaybackSpeed);
					_003Cframe_003E5__2 = diceGameBoardPresentation.Native.CapturePlayback(diceGameBoardPresentation.Token).AppliedFrame;
					if (!diceGameBoardPresentation.Native.BeginInitialAppearance(diceGameBoardPresentation.Token, animate))
					{
						throw new InvalidOperationException("Initial dice appearance was rejected.");
					}
					goto IL_00a4;
				}
				goto end_IL_000e;
				IL_00a4:
				diceGameBoardPresentation.CheckCurrent(ct);
				FDiceGameNativePlaybackState val2 = diceGameBoardPresentation.Native.CapturePlayback(diceGameBoardPresentation.Token);
				if (val2.AppliedFrame <= _003Cframe_003E5__2 || val2.bInitialAppearance)
				{
					if (val2.bVisualsFailed || val2.Error != 0)
					{
						throw new InvalidOperationException("Initial dice appearance failed.");
					}
					UniTask val3 = UniTaskExtensions.AttachExternalCancellation(UniTaskEx.Delay(16, true, (PlayerLoopTiming)0, default(CancellationToken), false), ct);
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayInitialAppearanceAsync_003Ed__53>(ref val, ref this);
						return;
					}
					goto IL_0166;
				}
				goto end_IL_000e;
				IL_0166:
				val.GetResult();
				goto IL_00a4;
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
	private struct _003CPlayLastDieThrowAsync_003Ed__57 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DiceGameBoardPresentation _003C_003E4__this;

		public float baseRate;

		public CancellationToken ct;

		public IReadOnlyList<DiceGameDiceFaceTarget> targets;

		public DiceGameBattleMainView lastDieCameraView;

		private _003C_003Ec__DisplayClass57_0 _003C_003E8__1;

		private CancellationTokenSource _003CspeedCts_003E5__2;

		private UniTask _003CspeedTask_003E5__3;

		private object _003C_003E7__wrap3;

		private int _003C_003E7__wrap4;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_037e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0271: Unknown result type (might be due to invalid IL or missing references)
			//IL_0276: Unknown result type (might be due to invalid IL or missing references)
			//IL_027e: Unknown result type (might be due to invalid IL or missing references)
			//IL_023c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0241: Unknown result type (might be due to invalid IL or missing references)
			//IL_0171: Unknown result type (might be due to invalid IL or missing references)
			//IL_0176: Unknown result type (might be due to invalid IL or missing references)
			//IL_0256: Unknown result type (might be due to invalid IL or missing references)
			//IL_0258: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_0202: Unknown result type (might be due to invalid IL or missing references)
			//IL_019b: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01da: Unknown result type (might be due to invalid IL or missing references)
			//IL_01dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_03af: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameBoardPresentation diceGameBoardPresentation = _003C_003E4__this;
			try
			{
				float initialTimelineSeconds = default;
				double startTimeMs = default;
				if ((uint)num > 1u)
				{
					_003C_003E8__1 = new _003C_003Ec__DisplayClass57_0();
					_003C_003E8__1._003C_003E4__this = _003C_003E4__this;
					_003C_003E8__1.baseRate = baseRate;
					_003C_003E8__1.ct = ct;
					_003C_003E8__1.targets = targets;
					_003C_003E8__1.lastDieCameraView = lastDieCameraView;
					_003C_003E8__1.timeline = DiceGameBattleMainView.LastDieTimeline;
					_003C_003E8__1.trackedDieIncId = _003C_003E8__1.targets[0].IncId;
					initialTimelineSeconds = ((diceGameBoardPresentation.Native.ClientDriven && diceGameBoardPresentation.Native.CapturePlayback(diceGameBoardPresentation.Token).bShaking && !diceGameBoardPresentation.Native.CapturePlayback(diceGameBoardPresentation.Token).bShakeRising) ? _003C_003E8__1.timeline.DiceRiseDurationSeconds : 0f);
					startTimeMs = ((GlobalData.GameInstance != null) ? Time.Instance.Now : ((double)Environment.TickCount64));
					_003C_003E8__1.diceSettled = false;
					_003CspeedCts_003E5__2 = CancellationTokenSource.CreateLinkedTokenSource(_003C_003E8__1.ct);
				}
				try
				{
					if (num != 0)
					{
						if (num == 1)
						{
							goto IL_0232;
						}
						_003CspeedTask_003E5__3 = diceGameBoardPresentation.DriveLastDiePlaybackRateAsync(_003C_003E8__1.timeline, _003C_003E8__1.baseRate, initialTimelineSeconds, startTimeMs, _003CspeedCts_003E5__2.Token);
						_003C_003E7__wrap3 = null;
						_003C_003E7__wrap4 = 0;
					}
					Awaiter val2;
					try
					{
						if (num != 0)
						{
							UniTask val = UniTask.WhenAll(new UniTask[2]
							{
								RunDiceTrackAsync(),
								RunCameraTrackAsync()
							});
							val2 = val.GetAwaiter();
							if (!val2.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val2;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayLastDieThrowAsync_003Ed__57>(ref val2, ref this);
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
					catch (object obj)
					{
						_003C_003E7__wrap3 = obj;
					}
					_003CspeedCts_003E5__2.Cancel();
					goto IL_0232;
					IL_0232:
					try
					{
						if (num != 1)
						{
							val2 = _003CspeedTask_003E5__3.GetAwaiter();
							if (!val2.IsCompleted)
							{
								num = (_003C_003E1__state = 1);
								_003C_003Eu__1 = val2;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayLastDieThrowAsync_003Ed__57>(ref val2, ref this);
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
					catch (OperationCanceledException)
					{
					}
					if (diceGameBoardPresentation.Native != null && diceGameBoardPresentation.Native.ClientDriven && diceGameBoardPresentation.Native.IsSessionValid(diceGameBoardPresentation.Token))
					{
						diceGameBoardPresentation.Native.SetPlaybackRate(diceGameBoardPresentation.Token, DiceGameMatchModel.Instance.PlaybackSpeed);
					}
					if (_003C_003E8__1.ct.IsCancellationRequested || diceGameBoardPresentation.IsCancelled())
					{
						_003C_003E8__1.lastDieCameraView.EndLastDieCamera(blend: false);
					}
					else
					{
						_003C_003E8__1.lastDieCameraView.StopLastDieFollow();
					}
					object obj2 = _003C_003E7__wrap3;
					if (obj2 != null)
					{
						ExceptionDispatchInfo.Capture((obj2 as Exception) ?? throw obj2).Throw();
					}
					_003C_003E7__wrap3 = null;
				}
				finally
				{
					if (num < 0 && _003CspeedCts_003E5__2 != null)
					{
						((IDisposable)_003CspeedCts_003E5__2).Dispose();
					}
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003E8__1 = null;
				_003CspeedCts_003E5__2 = null;
				_003CspeedTask_003E5__3 = default;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003E8__1 = null;
			_003CspeedCts_003E5__2 = null;
			_003CspeedTask_003E5__3 = default;
			_003C_003Et__builder.SetResult();
			[AsyncStateMachine(typeof(_003C_003Ec__DisplayClass57_0._003C_003CPlayLastDieThrowAsync_003Eg__RunCameraTrackAsync_007C1_003Ed))]
			UniTask RunCameraTrackAsync()
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0007: Unknown result type (might be due to invalid IL or missing references)
				//IL_0031: Unknown result type (might be due to invalid IL or missing references)
				_003C_003Ec__DisplayClass57_0._003C_003CPlayLastDieThrowAsync_003Eg__RunCameraTrackAsync_007C1_003Ed obj3 = default;
				obj3._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
				obj3._003C_003E4__this = this;
				obj3._003C_003E1__state = -1;
				obj3._003C_003Et__builder.Start<_003C_003Ec__DisplayClass57_0._003C_003CPlayLastDieThrowAsync_003Eg__RunCameraTrackAsync_007C1_003Ed>(ref obj3);
				return obj3._003C_003Et__builder.Task;
			}
			[AsyncStateMachine(typeof(_003C_003Ec__DisplayClass57_0._003C_003CPlayLastDieThrowAsync_003Eg__RunDiceTrackAsync_007C0_003Ed))]
			UniTask RunDiceTrackAsync()
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0007: Unknown result type (might be due to invalid IL or missing references)
				//IL_0031: Unknown result type (might be due to invalid IL or missing references)
				_003C_003Ec__DisplayClass57_0._003C_003CPlayLastDieThrowAsync_003Eg__RunDiceTrackAsync_007C0_003Ed obj3 = default;
				obj3._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
				obj3._003C_003E4__this = this;
				obj3._003C_003E1__state = -1;
				obj3._003C_003Et__builder.Start<_003C_003Ec__DisplayClass57_0._003C_003CPlayLastDieThrowAsync_003Eg__RunDiceTrackAsync_007C0_003Ed>(ref obj3);
				return obj3._003C_003Et__builder.Task;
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CPlayOneShotAsync_003Ed__102 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DiceGameBoardPresentation _003C_003E4__this;

		public long id;

		public DiceGameDiceFx fx;

		public CancellationToken ct;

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
			DiceGameBoardPresentation diceGameBoardPresentation = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = (diceGameBoardPresentation.GetEffectComponent(id) ?? throw new InvalidOperationException("Dice effect target missing.")).PlayOneShotAsync(fx, ct);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayOneShotAsync_003Ed__102>(ref val2, ref this);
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
	private struct _003CPlayOpeningDiceRefreshAsync_003Ed__42 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DiceGameBoardPresentation _003C_003E4__this;

		public CancellationToken ct;

		public IReadOnlyDictionary<int, DiceGameMatchUnit> targetEntities;

		public DiceGameMatchRefreshType refreshType;

		private IReadOnlyList<DiceGameDiceEntityRecord> _003Crecords_003E5__2;

		private DiceGameMatchModel _003Cmodel_003E5__3;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0394: Unknown result type (might be due to invalid IL or missing references)
			//IL_0399: Unknown result type (might be due to invalid IL or missing references)
			//IL_03a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0356: Unknown result type (might be due to invalid IL or missing references)
			//IL_035b: Unknown result type (might be due to invalid IL or missing references)
			//IL_035f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0364: Unknown result type (might be due to invalid IL or missing references)
			//IL_0379: Unknown result type (might be due to invalid IL or missing references)
			//IL_037b: Unknown result type (might be due to invalid IL or missing references)
			//IL_05ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_05bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_05c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_057c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0581: Unknown result type (might be due to invalid IL or missing references)
			//IL_0585: Unknown result type (might be due to invalid IL or missing references)
			//IL_058a: Unknown result type (might be due to invalid IL or missing references)
			//IL_059f: Unknown result type (might be due to invalid IL or missing references)
			//IL_05a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0291: Unknown result type (might be due to invalid IL or missing references)
			//IL_0297: Invalid comparison between Unknown and I4
			//IL_03c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_06cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0603: Unknown result type (might be due to invalid IL or missing references)
			//IL_0212: Unknown result type (might be due to invalid IL or missing references)
			//IL_0217: Unknown result type (might be due to invalid IL or missing references)
			//IL_024c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0251: Unknown result type (might be due to invalid IL or missing references)
			//IL_0259: Unknown result type (might be due to invalid IL or missing references)
			//IL_0266: Unknown result type (might be due to invalid IL or missing references)
			//IL_0272: Expected Obj, but got Unknown
			//IL_047f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0484: Unknown result type (might be due to invalid IL or missing references)
			//IL_048c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0494: Unknown result type (might be due to invalid IL or missing references)
			//IL_04a0: Expected Obj, but got Unknown
			int num = _003C_003E1__state;
			DiceGameBoardPresentation diceGameBoardPresentation = _003C_003E4__this;
			try
			{
				if (num == 0)
				{
					goto IL_0329;
				}
				if (num == 1)
				{
					goto IL_0547;
				}
				_003C_003Ec__DisplayClass42_0 obj = new _003C_003Ec__DisplayClass42_0();
				obj._003C_003E4__this = _003C_003E4__this;
				diceGameBoardPresentation.CheckCurrent(ct);
				_003Crecords_003E5__2 = diceGameBoardPresentation.Native.GetDiceInfos(diceGameBoardPresentation.Token);
				if (targetEntities.Count != _003Crecords_003E5__2.Count)
				{
					throw new InvalidOperationException("Opening refresh must preserve the complete dice set.");
				}
				_003Cmodel_003E5__3 = DiceGameMatchModel.Instance;
				obj.selfIndices = new List<int>();
				obj.opponentIndices = new List<int>();
				Dictionary<long, FKMDDiceScrambleTarget> dictionary = new Dictionary<long, FKMDDiceScrambleTarget>();
				bool[,] array = new bool[2, 8];
				IEnumerator<DiceGameDiceEntityRecord> enumerator = _003Crecords_003E5__2.GetEnumerator();
				checked
				{
					try
					{
						while (enumerator.MoveNext())
						{
							DiceGameDiceEntityRecord current = enumerator.Current;
							if (!targetEntities.TryGetValue((int)current.IncId, out DiceGameMatchUnit value))
							{
								throw new InvalidOperationException($"Opening refresh lost die {current.IncId}.");
							}
							int num2;
							if (value.OwnerIncId == _003Cmodel_003E5__3.SelfPlayer.IncId)
							{
								num2 = 0;
							}
							else
							{
								if (value.OwnerIncId != _003Cmodel_003E5__3.NpcPlayer.IncId)
								{
									throw new InvalidOperationException($"Opening refresh has invalid owner {value.OwnerIncId}.");
								}
								num2 = 1;
							}
							int num3 = 1;
							if (current.IsPlayer1)
							{
								num3 = 0;
							}
							if (num2 != num3)
							{
								if (current.IsPlayer1)
								{
									obj.selfIndices.Add(current.LocalIndex);
								}
								else
								{
									obj.opponentIndices.Add(current.LocalIndex);
								}
							}
							DiceGameDiceDataComponent diceGameDiceDataComponent = _003Cmodel_003E5__3.GetEntity((int)current.IncId).CheckGetComponent<DiceGameDiceDataComponent>();
							DiceGameDice val = DiceGameConfig.Instance.GetDice(diceGameDiceDataComponent.ConfId) ?? throw new InvalidOperationException("Dice config missing for opening refresh.");
							if (val.IsRed)
							{
								if (num2 != num3)
								{
									throw new InvalidOperationException("Opening refresh cannot transfer a red die.");
								}
								array[num2, current.LocalIndex] = true;
								dictionary.Add(current.IncId, new FKMDDiceScrambleTarget
								{
									TargetPlayerIndex = num2,
									TargetPositionIndex = current.LocalIndex,
									bParticipates = false
								});
							}
						}
					}
					finally
					{
						if (num < 0)
						{
							enumerator?.Dispose();
						}
					}
				}
				_003C_003Ec__DisplayClass42_1 obj2 = default;
				if ((int)refreshType != 1)
				{
					if ((int)refreshType == 0)
					{
						obj2 = new _003C_003Ec__DisplayClass42_1();
						obj2.CS_0024_003C_003E8__locals1 = obj;
						enumerator = _003Crecords_003E5__2.GetEnumerator();
						try
						{
							while (enumerator.MoveNext())
							{
								DiceGameDiceEntityRecord current2 = enumerator.Current;
								if (!dictionary.ContainsKey(current2.IncId))
								{
									int num4 = 1;
									if (targetEntities[checked((int)current2.IncId)].OwnerIncId == _003Cmodel_003E5__3.SelfPlayer.IncId)
									{
										num4 = 0;
									}
									int i;
									for (i = 0; i < 8 && array[num4, i]; i++)
									{
									}
									if (i == 8)
									{
										throw new InvalidOperationException("Opening refresh exceeds board capacity.");
									}
									array[num4, i] = true;
									dictionary.Add(current2.IncId, new FKMDDiceScrambleTarget
									{
										TargetPlayerIndex = num4,
										TargetPositionIndex = i,
										bParticipates = true
									});
								}
							}
						}
						finally
						{
							if (num < 0)
							{
								enumerator?.Dispose();
							}
						}
						obj2.selfTargets = new List<FKMDDiceScrambleTarget>();
						obj2.opponentTargets = new List<FKMDDiceScrambleTarget>();
						enumerator = _003Crecords_003E5__2.GetEnumerator();
						try
						{
							while (enumerator.MoveNext())
							{
								DiceGameDiceEntityRecord current3 = enumerator.Current;
								if (current3.IsPlayer1)
								{
									obj2.selfTargets.Add(dictionary[current3.IncId]);
								}
								else
								{
									obj2.opponentTargets.Add(dictionary[current3.IncId]);
								}
							}
						}
						finally
						{
							if (num < 0)
							{
								enumerator?.Dispose();
							}
						}
						goto IL_0547;
					}
					throw new InvalidOperationException($"Unsupported opening refresh type {refreshType}.");
				}
				if (obj.selfIndices.Count != 0 || obj.opponentIndices.Count != 0)
				{
					if (obj.selfIndices.Count != obj.opponentIndices.Count)
					{
						throw new InvalidOperationException("Opening exchange requires balanced pairs from the server.");
					}
					goto IL_0329;
				}
				Log.Instance.Error((ELogModule)202, (ELogAuthor)59, $"[DiceGame][OpeningRefresh] Exchange origin unavailable: Init.Units already contains the final ownership. MatchId={_003Cmodel_003E5__3.MatchId}", default(ReadOnlySpan<(string, object)>));
				goto end_IL_000e;
				IL_0329:
				UniTask val2;
				Awaiter val3;
				try
				{
					if (num != 0)
					{
						val2 = diceGameBoardPresentation.RunAsync(NativeCompletion.Idle, obj._003CPlayOpeningDiceRefreshAsync_003Eb__0, ct, obj._003CPlayOpeningDiceRefreshAsync_003Eb__1);
						val3 = val2.GetAwaiter();
						if (!val3.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val3;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayOpeningDiceRefreshAsync_003Ed__42>(ref val3, ref this);
							return;
						}
					}
					else
					{
						val3 = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
					}
					val3.GetResult();
				}
				finally
				{
					if (num < 0)
					{
						diceGameBoardPresentation.StopActiveRefreshAudio();
					}
				}
				goto IL_0626;
				IL_0547:
				try
				{
					if (num != 1)
					{
						val2 = diceGameBoardPresentation.RunAsync(NativeCompletion.Idle, obj2._003CPlayOpeningDiceRefreshAsync_003Eb__2, ct, () =>
						{
							obj2.CS_0024_003C_003E8__locals1._003C_003E4__this.StartRefreshAudio("play_ui_dice_game_shuffle");
						});
						val3 = val2.GetAwaiter();
						if (!val3.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__1 = val3;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayOpeningDiceRefreshAsync_003Ed__42>(ref val3, ref this);
							return;
						}
					}
					else
					{
						val3 = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
					}
					val3.GetResult();
				}
				finally
				{
					if (num < 0)
					{
						diceGameBoardPresentation.StopActiveRefreshAudio();
					}
				}
				goto IL_0626;
				IL_0626:
				enumerator = diceGameBoardPresentation.Native.GetDiceInfos(diceGameBoardPresentation.Token).GetEnumerator();
				try
				{
					while (enumerator.MoveNext())
					{
						DiceGameDiceEntityRecord current4 = enumerator.Current;
						bool flag = targetEntities[checked((int)current4.IncId)].OwnerIncId == _003Cmodel_003E5__3.SelfPlayer.IncId;
						if (current4.IsPlayer1 != flag)
						{
							throw new InvalidOperationException("Opening presentation owner differs from server result.");
						}
					}
				}
				finally
				{
					if (num < 0)
					{
						enumerator?.Dispose();
					}
				}
				Log.Instance.Info((ELogModule)202, (ELogAuthor)59, $"[DiceGame][OpeningRefresh] Type={refreshType} Dice={_003Crecords_003E5__2.Count} MatchId={_003Cmodel_003E5__3.MatchId} Completed=True", default(ReadOnlySpan<(string, object)>));
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Crecords_003E5__2 = null;
				_003Cmodel_003E5__3 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Crecords_003E5__2 = null;
			_003Cmodel_003E5__3 = null;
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
	private struct _003CPlayRageAsync_003Ed__76 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DiceGameBoardPresentation _003C_003E4__this;

		public long id;

		public CancellationToken ct;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameBoardPresentation diceGameBoardPresentation = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00aa;
				}
				DiceGameBoardPresentation diceGameBoardPresentation2 = _003C_003E4__this;
				long id = this.id;
				if (diceGameBoardPresentation.Native != null)
				{
					UniTask val2 = diceGameBoardPresentation.RunAsync(NativeCompletion.Settled, () => diceGameBoardPresentation2.Native.BeginRage(diceGameBoardPresentation2.Token, id), ct);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayRageAsync_003Ed__76>(ref val, ref this);
						return;
					}
					goto IL_00aa;
				}
				goto end_IL_000e;
				IL_00aa:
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
	private struct _003CPlayRageAsync_003Ed__77 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DiceGameBoardPresentation _003C_003E4__this;

		public IReadOnlyList<long> ids;

		public CancellationToken ct;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameBoardPresentation diceGameBoardPresentation = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00aa;
				}
				DiceGameBoardPresentation diceGameBoardPresentation2 = _003C_003E4__this;
				IReadOnlyList<long> ids = this.ids;
				if (diceGameBoardPresentation.Native != null)
				{
					UniTask val2 = diceGameBoardPresentation.RunAsync(NativeCompletion.Settled, () => diceGameBoardPresentation2.Native.BeginPose(diceGameBoardPresentation2.Token, ids, DiceGameDicePose.TremblingWithRage, 0f, 1f, 0f, hold: false), ct);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayRageAsync_003Ed__77>(ref val, ref this);
						return;
					}
					goto IL_00aa;
				}
				goto end_IL_000e;
				IL_00aa:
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
	private struct _003CPlayShakeRiseToApexAsync_003Ed__61 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DiceGameBoardPresentation _003C_003E4__this;

		public DiceGameBattleMainView lastDieCameraView;

		public CancellationToken ct;

		public float rate;

		public float riseDuration;

		public bool playMultiShakeLoopAudio;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0160: Unknown result type (might be due to invalid IL or missing references)
			//IL_0165: Unknown result type (might be due to invalid IL or missing references)
			//IL_016c: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_0201: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_0196: Unknown result type (might be due to invalid IL or missing references)
			//IL_019b: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_0125: Unknown result type (might be due to invalid IL or missing references)
			//IL_012a: Unknown result type (might be due to invalid IL or missing references)
			//IL_012d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0132: Unknown result type (might be due to invalid IL or missing references)
			//IL_01de: Unknown result type (might be due to invalid IL or missing references)
			//IL_01df: Unknown result type (might be due to invalid IL or missing references)
			//IL_0146: Unknown result type (might be due to invalid IL or missing references)
			//IL_0147: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameBoardPresentation diceGameBoardPresentation = _003C_003E4__this;
			try
			{
				Awaiter val;
				switch (num)
				{
				default:
					if (diceGameBoardPresentation.Native != null)
					{
						UniTask val2;
						if (diceGameBoardPresentation.Native.ClientDriven)
						{
							if (!diceGameBoardPresentation.Native.CapturePlayback(diceGameBoardPresentation.Token).bShaking)
							{
								diceGameBoardPresentation.Native.SetPlaybackRate(diceGameBoardPresentation.Token, rate);
								if (!diceGameBoardPresentation.Native.StartShake(diceGameBoardPresentation.Token, riseDuration))
								{
									throw new InvalidOperationException("Native shake was rejected.");
								}
							}
							if (playMultiShakeLoopAudio)
							{
								diceGameBoardPresentation.StartShakeLoopAudio();
							}
							if (lastDieCameraView == null)
							{
								val2 = diceGameBoardPresentation.WaitShakeRiseAsync(ct);
								val = val2.GetAwaiter();
								if (!val.IsCompleted)
								{
									num = (_003C_003E1__state = 1);
									_003C_003Eu__1 = val;
									_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayShakeRiseToApexAsync_003Ed__61>(ref val, ref this);
									return;
								}
								goto IL_017b;
							}
							val2 = UniTask.WhenAll(new UniTask[2]
							{
								diceGameBoardPresentation.WaitShakeRiseAsync(ct),
								lastDieCameraView.WaitLastDieZoomInFinishedAsync(ct)
							});
							val = val2.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 2);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayShakeRiseToApexAsync_003Ed__61>(ref val, ref this);
								return;
							}
							break;
						}
						if (lastDieCameraView != null)
						{
							val2 = lastDieCameraView.WaitLastDieZoomInFinishedAsync(ct);
							val = val2.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayShakeRiseToApexAsync_003Ed__61>(ref val, ref this);
								return;
							}
							goto IL_00a9;
						}
					}
					goto end_IL_000e;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00a9;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_017b;
				case 2:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_00a9:
					val.GetResult();
					goto end_IL_000e;
					IL_017b:
					val.GetResult();
					goto end_IL_000e;
				}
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
	private struct _003CPlayThrowAsync_003Ed__56 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public float? playRate;

		public DiceGameBoardPresentation _003C_003E4__this;

		public IReadOnlyList<DiceGameDiceFaceTarget> targets;

		public bool self;

		public CancellationToken ct;

		private float _003Crate_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0159: Unknown result type (might be due to invalid IL or missing references)
			//IL_015e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0166: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_0263: Unknown result type (might be due to invalid IL or missing references)
			//IL_0268: Unknown result type (might be due to invalid IL or missing references)
			//IL_0270: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0228: Unknown result type (might be due to invalid IL or missing references)
			//IL_022d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0231: Unknown result type (might be due to invalid IL or missing references)
			//IL_0236: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_011b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0120: Unknown result type (might be due to invalid IL or missing references)
			//IL_0124: Unknown result type (might be due to invalid IL or missing references)
			//IL_0129: Unknown result type (might be due to invalid IL or missing references)
			//IL_024b: Unknown result type (might be due to invalid IL or missing references)
			//IL_024d: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_013e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0140: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d8: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameBoardPresentation diceGameBoardPresentation = _003C_003E4__this;
			try
			{
				if ((uint)num <= 3u)
				{
					goto IL_0049;
				}
				_003Crate_003E5__2 = playRate ?? DiceGameMatchModel.Instance.PlaybackSpeed;
				if (diceGameBoardPresentation.Native != null)
				{
					goto IL_0049;
				}
				goto end_IL_000e;
				IL_0049:
				try
				{
					UniTask val2;
					Awaiter val;
					DiceGameBattleMainView diceGameBattleMainView;
					bool flag;
					switch (num)
					{
					default:
						val2 = diceGameBoardPresentation.EnsureDicePreparedForThrowAsync(targets.Count, self, _003Crate_003E5__2, ct);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayThrowAsync_003Ed__56>(ref val, ref this);
							return;
						}
						goto IL_00d7;
					case 0:
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_00d7;
					case 1:
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0175;
					case 2:
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_020d;
					case 3:
						{
							val = _003C_003Eu__1;
							_003C_003Eu__1 = default;
							num = (_003C_003E1__state = -1);
							break;
						}
						IL_020d:
						val.GetResult();
						val2 = diceGameBoardPresentation.ExecuteDropUntilSettledAsync(targets, _003Crate_003E5__2, null, ct);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 3);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayThrowAsync_003Ed__56>(ref val, ref this);
							return;
						}
						break;
						IL_00d7:
						val.GetResult();
						diceGameBoardPresentation.StopShakeHold();
						diceGameBattleMainView = TryAcquireLastDieCameraView(self, targets.Count);
						if (diceGameBattleMainView != null)
						{
							diceGameBoardPresentation.StopShakeLoopAudio();
							val2 = diceGameBoardPresentation.PlayLastDieThrowAsync(targets, _003Crate_003E5__2, diceGameBattleMainView, ct);
							val = val2.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 1);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayThrowAsync_003Ed__56>(ref val, ref this);
								return;
							}
							goto IL_0175;
						}
						flag = targets.Count >= 2;
						if (!flag)
						{
							diceGameBoardPresentation.StopShakeLoopAudio();
						}
						val2 = diceGameBoardPresentation.PlayShakeRiseToApexAsync(_003Crate_003E5__2, null, ct, 0f, flag);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 2);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayThrowAsync_003Ed__56>(ref val, ref this);
							return;
						}
						goto IL_020d;
						IL_0175:
						val.GetResult();
						goto end_IL_0049;
					}
					val.GetResult();
					end_IL_0049:;
				}
				finally
				{
					if (num < 0)
					{
						diceGameBoardPresentation.StopShakeLoopAudio();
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
	private struct _003CPlayUpGrowGoldAsync_003Ed__100 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DiceGameBoardPresentation _003C_003E4__this;

		public IReadOnlyList<long> ids;

		public CancellationToken ct;

		public DiceGameDiceShowClearType clearType;

		private _003C_003Ec__DisplayClass100_0 _003C_003E8__1;

		private float _003Crate_003E5__2;

		private List<(DiceGameDiceEffectComponent Component, int PreparedHandle, bool AddedOwner)> _003Cloops_003E5__3;

		private IEnumerator<long> _003C_003E7__wrap3;

		private DiceGameDiceEffectComponent _003Ccomponent_003E5__5;

		private Awaiter<(int PreparedHandle, bool AddedOwner)> _003C_003Eu__1;

		private Awaiter _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_02b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_0260: Unknown result type (might be due to invalid IL or missing references)
			//IL_0265: Unknown result type (might be due to invalid IL or missing references)
			//IL_026d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0122: Unknown result type (might be due to invalid IL or missing references)
			//IL_0127: Unknown result type (might be due to invalid IL or missing references)
			//IL_012f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0107: Unknown result type (might be due to invalid IL or missing references)
			//IL_0109: Unknown result type (might be due to invalid IL or missing references)
			//IL_0222: Unknown result type (might be due to invalid IL or missing references)
			//IL_0227: Unknown result type (might be due to invalid IL or missing references)
			//IL_022b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0230: Unknown result type (might be due to invalid IL or missing references)
			//IL_0245: Unknown result type (might be due to invalid IL or missing references)
			//IL_0247: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameBoardPresentation diceGameBoardPresentation = _003C_003E4__this;
			try
			{
				if ((uint)num > 1u)
				{
					_003C_003E8__1 = new _003C_003Ec__DisplayClass100_0();
					_003C_003E8__1._003C_003E4__this = _003C_003E4__this;
					_003C_003E8__1.ids = ids;
					diceGameBoardPresentation.CheckCurrent(ct);
					_003Crate_003E5__2 = DiceGameMatchModel.Instance.PlaybackSpeed;
					_003Cloops_003E5__3 = new List<(DiceGameDiceEffectComponent, int, bool)>(_003C_003E8__1.ids.Count);
				}
				try
				{
					Awaiter val;
					if (num != 0)
					{
						if (num == 1)
						{
							val = _003C_003Eu__2;
							_003C_003Eu__2 = default;
							num = (_003C_003E1__state = -1);
							goto IL_027c;
						}
						_003C_003E7__wrap3 = _003C_003E8__1.ids.GetEnumerator();
					}
					try
					{
						if (num != 0)
						{
							goto IL_016f;
						}
						Awaiter<(int, bool)> val2 = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_013e;
						IL_013e:
						(int, bool) result = val2.GetResult();
						_003Cloops_003E5__3.Add((_003Ccomponent_003E5__5, result.Item1, result.Item2));
						_003Ccomponent_003E5__5 = null;
						goto IL_016f;
						IL_016f:
						if (_003C_003E7__wrap3.MoveNext())
						{
							long current = _003C_003E7__wrap3.Current;
							_003Ccomponent_003E5__5 = diceGameBoardPresentation.GetEffectComponent(current) ?? throw new InvalidOperationException("Gold effect target die is unavailable.");
							val2 = _003Ccomponent_003E5__5.PrepareActionLoopAsync(DiceGameDiceFx.Gold, clearType, ct, _003Crate_003E5__2).GetAwaiter();
							if (!val2.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val2;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<(int, bool)>, _003CPlayUpGrowGoldAsync_003Ed__100>(ref val2, ref this);
								return;
							}
							goto IL_013e;
						}
					}
					finally
					{
						if (num < 0 && _003C_003E7__wrap3 != null)
						{
							_003C_003E7__wrap3.Dispose();
						}
					}
					_003C_003E7__wrap3 = null;
					diceGameBoardPresentation.CheckCurrent(ct);
					List<(DiceGameDiceEffectComponent, int, bool)>.Enumerator enumerator = _003Cloops_003E5__3.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							(DiceGameDiceEffectComponent, int, bool) current2 = enumerator.Current;
							if (current2.Item2 != 0)
							{
								current2.Item1.StartPrepared(current2.Item2);
							}
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						}
					}
					UniTask val3 = diceGameBoardPresentation.RunAsync(NativeCompletion.Idle, () => _003C_003E8__1._003C_003E4__this.Native.BeginPose(_003C_003E8__1._003C_003E4__this.Token, _003C_003E8__1.ids, DiceGameDicePose.StageFourWobble, 0f, 1f, 0f, hold: false), ct, null, _003Crate_003E5__2);
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__2 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayUpGrowGoldAsync_003Ed__100>(ref val, ref this);
						return;
					}
					goto IL_027c;
					IL_027c:
					val.GetResult();
				}
				catch
				{
					List<(DiceGameDiceEffectComponent, int, bool)>.Enumerator enumerator = _003Cloops_003E5__3.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							(DiceGameDiceEffectComponent, int, bool) current3 = enumerator.Current;
							if (current3.Item3)
							{
								current3.Item1.RemoveActionLoop(DiceGameDiceFx.Gold, clearType);
							}
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						}
					}
					throw;
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003E8__1 = null;
				_003Cloops_003E5__3 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003E8__1 = null;
			_003Cloops_003E5__3 = null;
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
	private struct _003CPrepareRollAsync_003Ed__54 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DiceGameBoardPresentation _003C_003E4__this;

		public bool self;

		public float? playRate;

		public CancellationToken ct;

		private _003C_003Ec__DisplayClass54_0 _003C_003E8__1;

		public bool playSideAudio;

		private float _003Crate_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_023f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0244: Unknown result type (might be due to invalid IL or missing references)
			//IL_024b: Unknown result type (might be due to invalid IL or missing references)
			//IL_02d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_02da: Unknown result type (might be due to invalid IL or missing references)
			//IL_02e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0396: Unknown result type (might be due to invalid IL or missing references)
			//IL_039b: Unknown result type (might be due to invalid IL or missing references)
			//IL_03a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0203: Unknown result type (might be due to invalid IL or missing references)
			//IL_0208: Unknown result type (might be due to invalid IL or missing references)
			//IL_020c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0211: Unknown result type (might be due to invalid IL or missing references)
			//IL_0299: Unknown result type (might be due to invalid IL or missing references)
			//IL_029e: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_035a: Unknown result type (might be due to invalid IL or missing references)
			//IL_035f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0363: Unknown result type (might be due to invalid IL or missing references)
			//IL_0368: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00af: Unknown result type (might be due to invalid IL or missing references)
			//IL_0225: Unknown result type (might be due to invalid IL or missing references)
			//IL_0226: Unknown result type (might be due to invalid IL or missing references)
			//IL_02bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_02bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_037c: Unknown result type (might be due to invalid IL or missing references)
			//IL_037d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameBoardPresentation diceGameBoardPresentation = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				switch (num)
				{
				default:
					_003C_003E8__1 = new _003C_003Ec__DisplayClass54_0();
					_003C_003E8__1._003C_003E4__this = _003C_003E4__this;
					_003C_003E8__1.self = self;
					_003Crate_003E5__2 = playRate ?? DiceGameMatchModel.Instance.PlaybackSpeed;
					diceGameBoardPresentation.CheckCurrent(ct);
					if (diceGameBoardPresentation.Native != null)
					{
						diceGameBoardPresentation.ClearSelectionHalos();
						val2 = diceGameBoardPresentation.PlayInitialAppearanceAsync(animate: false, ct);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPrepareRollAsync_003Ed__54>(ref val, ref this);
							return;
						}
						goto IL_00f8;
					}
					goto end_IL_000e;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00f8;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_025a;
				case 2:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_02f0;
				case 3:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_03b1;
					}
					IL_02f0:
					val.GetResult();
					if (!diceGameBoardPresentation.Native.ClientDriven)
					{
						break;
					}
					diceGameBoardPresentation.Native.SetPlaybackRate(diceGameBoardPresentation.Token, _003Crate_003E5__2);
					if (!diceGameBoardPresentation.Native.BeginVisibility(diceGameBoardPresentation.Token, _003C_003E8__1.self, visible: true))
					{
						throw new InvalidOperationException("Reroll dice visibility was rejected.");
					}
					val2 = diceGameBoardPresentation.WaitVisibilityAsync(_003C_003E8__1.self, ct);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 3);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPrepareRollAsync_003Ed__54>(ref val, ref this);
						return;
					}
					goto IL_03b1;
					IL_03b1:
					val.GetResult();
					break;
					IL_00f8:
					val.GetResult();
					if (!diceGameBoardPresentation.TurnPrepared || diceGameBoardPresentation.PreparedSelf != _003C_003E8__1.self || (!diceGameBoardPresentation.Native.IsRollReady(diceGameBoardPresentation.Token) && !diceGameBoardPresentation.Native.IsShaking(diceGameBoardPresentation.Token)))
					{
						Action afterBegin = null;
						if (playSideAudio)
						{
							afterBegin = ((diceGameBoardPresentation.TurnPrepared && diceGameBoardPresentation.PreparedSelf == _003C_003E8__1.self && (diceGameBoardPresentation.Native.IsSettled(diceGameBoardPresentation.Token) || diceGameBoardPresentation.Native.IsSelectionReady(diceGameBoardPresentation.Token))) ? ((Action)(() =>
							{
								AudioSystem.Instance.PostEvent("play_ui_dice_game_side");
							})) : ((Action)(() =>
							{
								AudioSystem.Instance.PostEvent("play_ui_dice_game_fadein");
							})));
						}
						val2 = diceGameBoardPresentation.RunAsync(NativeCompletion.Ready, () => _003C_003E8__1._003C_003E4__this.Native.BeginPrepare(_003C_003E8__1._003C_003E4__this.Token, _003C_003E8__1.self), ct, afterBegin, _003Crate_003E5__2);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPrepareRollAsync_003Ed__54>(ref val, ref this);
							return;
						}
						goto IL_025a;
					}
					goto IL_0268;
					IL_025a:
					val.GetResult();
					diceGameBoardPresentation.CaptureGroundedHaloHeights();
					goto IL_0268;
					IL_0268:
					if (diceGameBoardPresentation.DisplayMode != DiceGameDisplayMode.HideCurrentDice)
					{
						break;
					}
					val2 = diceGameBoardPresentation.RunAsync(NativeCompletion.Immediate, () => _003C_003E8__1._003C_003E4__this.Native.BeginDisplay(_003C_003E8__1._003C_003E4__this.Token, DiceGameDisplayMode.Normal), ct, null, _003Crate_003E5__2);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPrepareRollAsync_003Ed__54>(ref val, ref this);
						return;
					}
					goto IL_02f0;
				}
				diceGameBoardPresentation.DisplayMode = DiceGameDisplayMode.Normal;
				diceGameBoardPresentation.RefreshDiceLoopVisibility();
				diceGameBoardPresentation.TurnPrepared = true;
				diceGameBoardPresentation.PreparedSelf = _003C_003E8__1.self;
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003E8__1 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003E8__1 = null;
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
	private struct _003CPrepareSelectionHaloResourcesAsync_003Ed__121 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DiceGameBoardPresentation _003C_003E4__this;

		public UniTaskCompletionSource completion;

		private UEffectModelNiagara _003Cgreen_003E5__2;

		private Awaiter<UEffectModelNiagara> _003C_003Eu__1;

		private int _003Cindex_003E5__3;

		private Awaiter<int> _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_023a: Unknown result type (might be due to invalid IL or missing references)
			//IL_023f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0247: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_0144: Unknown result type (might be due to invalid IL or missing references)
			//IL_0149: Unknown result type (might be due to invalid IL or missing references)
			//IL_0150: Unknown result type (might be due to invalid IL or missing references)
			//IL_0155: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0201: Unknown result type (might be due to invalid IL or missing references)
			//IL_0205: Unknown result type (might be due to invalid IL or missing references)
			//IL_020a: Unknown result type (might be due to invalid IL or missing references)
			//IL_021f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0221: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameBoardPresentation diceGameBoardPresentation = _003C_003E4__this;
			try
			{
				_ = 2;
				try
				{
					Awaiter<UEffectModelNiagara> val2;
					Awaiter<int> val;
					UEffectModelNiagara result;
					int result2;
					UEffectModelNiagara result3;
					switch (num)
					{
					default:
						val2 = diceGameBoardPresentation.LoadSelectionHaloModelAsync("DA_Fx_Dice_HaloGreen").GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<UEffectModelNiagara>, _003CPrepareSelectionHaloResourcesAsync_003Ed__121>(ref val2, ref this);
							return;
						}
						goto IL_0085;
					case 0:
						val2 = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0085;
					case 1:
						val2 = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_00f4;
					case 2:
						{
							val = _003C_003Eu__2;
							_003C_003Eu__2 = default;
							num = (_003C_003E1__state = -1);
							goto IL_0256;
						}
						IL_028d:
						if (_003Cindex_003E5__3 < 2)
						{
							val = diceGameBoardPresentation.CreateSelectionHaloAsync().GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 2);
								_003C_003Eu__2 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<int>, _003CPrepareSelectionHaloResourcesAsync_003Ed__121>(ref val, ref this);
								return;
							}
							goto IL_0256;
						}
						completion.TrySetResult();
						_003Cgreen_003E5__2 = null;
						break;
						IL_0085:
						result = val2.GetResult();
						_003Cgreen_003E5__2 = result;
						val2 = diceGameBoardPresentation.LoadSelectionHaloModelAsync("DA_Fx_Dice_HaloRed").GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<UEffectModelNiagara>, _003CPrepareSelectionHaloResourcesAsync_003Ed__121>(ref val2, ref this);
							return;
						}
						goto IL_00f4;
						IL_0256:
						result2 = val.GetResult();
						diceGameBoardPresentation.AvailableSelectionHalos.Add(result2);
						diceGameBoardPresentation.CreatingSelectionHalos.Remove(result2);
						_003Cindex_003E5__3++;
						goto IL_028d;
						IL_00f4:
						result3 = val2.GetResult();
						if (diceGameBoardPresentation.IsCancelled())
						{
							throw new OperationCanceledException();
						}
						if (_003Cgreen_003E5__2.NiagaraRef != result3.NiagaraRef)
						{
							throw new InvalidOperationException("Dice red/green halos must use the same Niagara system.");
						}
						diceGameBoardPresentation.SelectionHaloPath = UiResourceConfig.Instance.GetResourcePath("DA_Fx_Dice_HaloGreen");
						diceGameBoardPresentation.GreenHaloColor = ReadSelectionHaloColor(_003Cgreen_003E5__2);
						diceGameBoardPresentation.RedHaloColor = ReadSelectionHaloColor(result3);
						diceGameBoardPresentation.HaloWarmupTickSeconds = _003Cgreen_003E5__2.NiagaraRef.WarmupTickDelta;
						if (diceGameBoardPresentation.HaloWarmupTickSeconds <= 1E-08f)
						{
							diceGameBoardPresentation.HaloWarmupTickSeconds = 1f / 60f;
						}
						diceGameBoardPresentation.HaloWarmupSeconds = Math.Max(_003Cgreen_003E5__2.NiagaraRef.WarmupTime, (float)_003Cgreen_003E5__2.NiagaraRef.WarmupTickCount * diceGameBoardPresentation.HaloWarmupTickSeconds);
						diceGameBoardPresentation.HaloWarmupSeconds = Math.Max(diceGameBoardPresentation.HaloWarmupSeconds, ((UEffectModelBase)_003Cgreen_003E5__2).StartTime);
						if (diceGameBoardPresentation.HaloWarmupSeconds <= 1E-08f)
						{
							diceGameBoardPresentation.HaloWarmupSeconds = 0.5f;
						}
						_003Cindex_003E5__3 = 0;
						goto IL_028d;
					}
				}
				catch (OperationCanceledException)
				{
					completion.TrySetCanceled(default(CancellationToken));
				}
				catch (Exception ex2)
				{
					completion.TrySetException(ex2);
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
	private struct _003CRemoveDiceAsync_003Ed__93 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DiceGameBoardPresentation _003C_003E4__this;

		public long id;

		public float? playRate;

		public CancellationToken ct;

		private _003C_003Ec__DisplayClass93_0 _003C_003E8__1;

		private DiceGameDiceEffectComponent _003Ccomponent_003E5__2;

		private Nullable _003Ceffect_003E5__3;

		private object _003C_003E7__wrap3;

		private int _003C_003E7__wrap4;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0234: Unknown result type (might be due to invalid IL or missing references)
			//IL_0239: Unknown result type (might be due to invalid IL or missing references)
			//IL_0241: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fb: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_0204: Unknown result type (might be due to invalid IL or missing references)
			//IL_0166: Unknown result type (might be due to invalid IL or missing references)
			//IL_016b: Unknown result type (might be due to invalid IL or missing references)
			//IL_016f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0174: Unknown result type (might be due to invalid IL or missing references)
			//IL_0219: Unknown result type (might be due to invalid IL or missing references)
			//IL_021b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0189: Unknown result type (might be due to invalid IL or missing references)
			//IL_018b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0107: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameBoardPresentation diceGameBoardPresentation = _003C_003E4__this;
			try
			{
				if (num == 0)
				{
					goto IL_0125;
				}
				if (num == 1)
				{
					goto IL_01ec;
				}
				_003C_003E8__1 = new _003C_003Ec__DisplayClass93_0();
				_003C_003E8__1._003C_003E4__this = _003C_003E4__this;
				_003C_003E8__1.id = id;
				if (_003C_003E8__1.id >= int.MinValue && _003C_003E8__1.id <= int.MaxValue)
				{
					diceGameBoardPresentation.ReturnSelectionHalo((int)_003C_003E8__1.id);
				}
				diceGameBoardPresentation.GroundedHaloHeights.Remove(_003C_003E8__1.id);
				float value = playRate ?? DiceGameMatchModel.Instance.PlaybackSpeed;
				if (diceGameBoardPresentation.Native != null)
				{
					_003Ccomponent_003E5__2 = diceGameBoardPresentation.GetEffectComponent(_003C_003E8__1.id);
					_003Ceffect_003E5__3 = null;
					if (_003Ccomponent_003E5__2 != null)
					{
						_003Ceffect_003E5__3 = _003Ccomponent_003E5__2.PlayOneShotAsync(DiceGameDiceFx.Xiaosan, ct, value);
					}
					_003C_003E7__wrap3 = null;
					_003C_003E7__wrap4 = 0;
					goto IL_0125;
				}
				goto end_IL_000e;
				IL_0125:
				UniTask val;
				Awaiter val2;
				try
				{
					if (num != 0)
					{
						val = diceGameBoardPresentation.RunAsync(NativeCompletion.Remove, () => _003C_003E8__1._003C_003E4__this.Native.BeginRemove(_003C_003E8__1._003C_003E4__this.Token, _003C_003E8__1.id), ct, () =>
						{
							AudioSystem.Instance.PostEvent("play_ui_dice_game_skill_delete");
						}, value);
						val2 = val.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRemoveDiceAsync_003Ed__93>(ref val2, ref this);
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
					diceGameBoardPresentation.RefreshSelectionHaloPositions();
				}
				catch (object obj)
				{
					_003C_003E7__wrap3 = obj;
				}
				if (_003Ceffect_003E5__3.HasValue)
				{
					goto IL_01ec;
				}
				goto IL_02f8;
				IL_02f8:
				_003Ccomponent_003E5__2?.Clear();
				object obj2 = _003C_003E7__wrap3;
				if (obj2 != null)
				{
					ExceptionDispatchInfo.Capture((obj2 as Exception) ?? throw obj2).Throw();
				}
				_003C_003E7__wrap3 = null;
				goto end_IL_000e;
				IL_01ec:
				try
				{
					if (num != 1)
					{
						val = _003Ceffect_003E5__3.Value;
						val2 = val.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRemoveDiceAsync_003Ed__93>(ref val2, ref this);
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
				catch (OperationCanceledException) when (ct.IsCancellationRequested)
				{
					throw;
				}
				catch (Exception value2)
				{
					Log.Instance.Error((ELogModule)202, (ELogAuthor)59, $"[DiceGame] remove dice VFX failed Target={_003C_003E8__1.id} Token={diceGameBoardPresentation.Token} Error={value2}", default(ReadOnlySpan<(string, object)>));
				}
				goto IL_02f8;
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003E8__1 = null;
				_003Ccomponent_003E5__2 = null;
				_003Ceffect_003E5__3 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003E8__1 = null;
			_003Ccomponent_003E5__2 = null;
			_003Ceffect_003E5__3 = null;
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
	private struct _003CResetTurnAsync_003Ed__36 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DiceGameBoardPresentation _003C_003E4__this;

		public bool self;

		public CancellationToken ct;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameBoardPresentation diceGameBoardPresentation = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					diceGameBoardPresentation.TurnPrepared = false;
					UniTask val = diceGameBoardPresentation.PrepareRollAsync(self, ct);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CResetTurnAsync_003Ed__36>(ref val2, ref this);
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
	private struct _003CRestoreAllDiceForRollAsync_003Ed__55 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public float? playRate;

		public DiceGameBoardPresentation _003C_003E4__this;

		public bool self;

		public CancellationToken ct;

		private float _003Crate_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_013f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0144: Unknown result type (might be due to invalid IL or missing references)
			//IL_014b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0106: Unknown result type (might be due to invalid IL or missing references)
			//IL_010b: Unknown result type (might be due to invalid IL or missing references)
			//IL_010f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0114: Unknown result type (might be due to invalid IL or missing references)
			//IL_0128: Unknown result type (might be due to invalid IL or missing references)
			//IL_0129: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameBoardPresentation CS_0024_003C_003E8__locals8 = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00c1;
				}
				if (num == 1)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_015a;
				}
				_003Crate_003E5__2 = playRate ?? DiceGameMatchModel.Instance.PlaybackSpeed;
				UniTask val2;
				if (CS_0024_003C_003E8__locals8.Native != null)
				{
					val2 = CS_0024_003C_003E8__locals8.PrepareRollAsync(self, ct, _003Crate_003E5__2, playSideAudio: false);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRestoreAllDiceForRollAsync_003Ed__55>(ref val, ref this);
						return;
					}
					goto IL_00c1;
				}
				goto end_IL_000e;
				IL_00c1:
				val.GetResult();
				val2 = CS_0024_003C_003E8__locals8.RunAsync(NativeCompletion.Ready, () => CS_0024_003C_003E8__locals8.Native.BeginRestore(CS_0024_003C_003E8__locals8.Token), ct, () =>
				{
					AudioSystem.Instance.PostEvent("play_ui_dice_game_side");
				}, _003Crate_003E5__2);
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRestoreAllDiceForRollAsync_003Ed__55>(ref val, ref this);
					return;
				}
				goto IL_015a;
				IL_015a:
				val.GetResult();
				CS_0024_003C_003E8__locals8.TurnPrepared = true;
				CS_0024_003C_003E8__locals8.PreparedSelf = self;
				CS_0024_003C_003E8__locals8.AwaitingPrepareAdd = false;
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
	private struct _003CRunAsync_003Ed__51 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DiceGameBoardPresentation _003C_003E4__this;

		public CancellationToken ct;

		public float? playRate;

		public Func<long> begin;

		public Action afterBegin;

		public NativeCompletion completion;

		private UniTaskCompletionSource _003Csource_003E5__2;

		private long _003CpreviousFrame_003E5__3;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0307: Unknown result type (might be due to invalid IL or missing references)
			//IL_030c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0313: Unknown result type (might be due to invalid IL or missing references)
			//IL_03ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_03b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_03b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0427: Unknown result type (might be due to invalid IL or missing references)
			//IL_042c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0433: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_03d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_03d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_03dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Expected Obj, but got Unknown
			//IL_0366: Unknown result type (might be due to invalid IL or missing references)
			//IL_0371: Unknown result type (might be due to invalid IL or missing references)
			//IL_0376: Unknown result type (might be due to invalid IL or missing references)
			//IL_0379: Unknown result type (might be due to invalid IL or missing references)
			//IL_037e: Unknown result type (might be due to invalid IL or missing references)
			//IL_03ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_03f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_03f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_03f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0392: Unknown result type (might be due to invalid IL or missing references)
			//IL_0393: Unknown result type (might be due to invalid IL or missing references)
			//IL_040d: Unknown result type (might be due to invalid IL or missing references)
			//IL_040e: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_02cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_02d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_02d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_02d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ee: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameBoardPresentation diceGameBoardPresentation = _003C_003E4__this;
			try
			{
				if ((uint)num <= 3u)
				{
					goto IL_006d;
				}
				diceGameBoardPresentation.CheckCurrent(ct);
				if (diceGameBoardPresentation.Native != null)
				{
					if (diceGameBoardPresentation.OperationSource != null)
					{
						throw new DiceGameActionExecutionException(DiceGameActionAbortReason.RuntimeMissing, "Conflicting native dice operation.");
					}
					DiceGameMatchController.Instance.BattleMainView?.HideDieLabels();
					_003Csource_003E5__2 = new UniTaskCompletionSource();
					diceGameBoardPresentation.OperationSource = _003Csource_003E5__2;
					goto IL_006d;
				}
				goto end_IL_000e;
				IL_006d:
				try
				{
					UniTask val2;
					Awaiter val;
					FDiceGameNativePlaybackState val3;
					switch (num)
					{
					default:
						if (diceGameBoardPresentation.PrepareSwipeHoverBeforeOperation())
						{
							val2 = diceGameBoardPresentation.FlushSwipeHoverPoseBeforeOperationAsync(ct);
							val = val2.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRunAsync_003Ed__51>(ref val, ref this);
								return;
							}
							goto IL_00e8;
						}
						goto IL_00ef;
					case 0:
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_00e8;
					case 1:
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0322;
					case 2:
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_03c7;
					case 3:
						{
							val = _003C_003Eu__1;
							_003C_003Eu__1 = default;
							num = (_003C_003E1__state = -1);
							break;
						}
						IL_03ce:
						val2 = _003Csource_003E5__2.Task;
						if ((int)val2.Status == 0)
						{
							diceGameBoardPresentation.CheckCurrent(ct);
							val2 = UniTaskExtensions.AttachExternalCancellation(UniTaskEx.Delay(16, true, (PlayerLoopTiming)0, default(CancellationToken), false), ct);
							val = val2.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 2);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRunAsync_003Ed__51>(ref val, ref this);
								return;
							}
							goto IL_03c7;
						}
						val2 = _003Csource_003E5__2.Task;
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 3);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRunAsync_003Ed__51>(ref val, ref this);
							return;
						}
						break;
						IL_01df:
						diceGameBoardPresentation.CheckCurrent(ct);
						val3 = diceGameBoardPresentation.Native.CapturePlayback(diceGameBoardPresentation.Token);
						if (!val3.bValid || val3.Receipt != diceGameBoardPresentation.PendingOperation)
						{
							throw new InvalidOperationException("Native playback receipt is no longer valid.");
						}
						if (val3.Error != 0 || val3.bVisualsFailed)
						{
							throw new InvalidOperationException($"Native playback failed: {val3.Error}.");
						}
						if (val3.bAddedAppeared && val3.bVisualsReady)
						{
							UniTaskCompletionSource? appearanceSource = diceGameBoardPresentation.AppearanceSource;
							if (appearanceSource != null)
							{
								appearanceSource.TrySetResult();
							}
						}
						if (val3.AppliedFrame <= _003CpreviousFrame_003E5__3 || !IsNativeComplete(completion, val3))
						{
							val2 = UniTaskExtensions.AttachExternalCancellation(UniTaskEx.Delay(16, true, (PlayerLoopTiming)0, default(CancellationToken), false), ct);
							val = val2.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 1);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRunAsync_003Ed__51>(ref val, ref this);
								return;
							}
							goto IL_0322;
						}
						diceGameBoardPresentation.CheckCurrent(ct);
						_003Csource_003E5__2.TrySetResult();
						goto end_IL_006d;
						IL_00e8:
						val.GetResult();
						goto IL_00ef;
						IL_00ef:
						_003CpreviousFrame_003E5__3 = (diceGameBoardPresentation.Native.ClientDriven ? diceGameBoardPresentation.Native.CapturePlayback(diceGameBoardPresentation.Token).AppliedFrame : 0);
						if (diceGameBoardPresentation.Native.ClientDriven)
						{
							diceGameBoardPresentation.Native.SetPlaybackRate(diceGameBoardPresentation.Token, playRate ?? DiceGameMatchModel.Instance.PlaybackSpeed);
						}
						diceGameBoardPresentation.PendingOperation = begin();
						if (diceGameBoardPresentation.PendingOperation == 0L)
						{
							throw new InvalidOperationException($"Native dice operation rejected: {diceGameBoardPresentation.Native.GetError(diceGameBoardPresentation.Token)}.");
						}
						afterBegin?.Invoke();
						if (diceGameBoardPresentation.Native.ClientDriven)
						{
							goto IL_01df;
						}
						goto IL_03ce;
						IL_03c7:
						val.GetResult();
						goto IL_03ce;
						IL_0322:
						val.GetResult();
						goto IL_01df;
					}
					val.GetResult();
					diceGameBoardPresentation.CheckCurrent(ct);
					end_IL_006d:;
				}
				catch (Exception ex)
				{
					UniTaskCompletionSource? appearanceSource2 = diceGameBoardPresentation.AppearanceSource;
					if (appearanceSource2 != null)
					{
						appearanceSource2.TrySetException(ex);
					}
					if (diceGameBoardPresentation.PendingOperation != 0L)
					{
						diceGameBoardPresentation.Native.AbortSession(diceGameBoardPresentation.Token, diceGameBoardPresentation.PendingOperation);
					}
					if (ex is OperationCanceledException)
					{
						throw;
					}
					throw new DiceGameActionExecutionException(DiceGameActionAbortReason.RuntimeMissing, $"Native dice operation failed Token={diceGameBoardPresentation.Token} OperationId={diceGameBoardPresentation.PendingOperation}.", ex);
				}
				finally
				{
					if (num < 0)
					{
						diceGameBoardPresentation.PendingOperation = 0L;
						diceGameBoardPresentation.OperationSource = null;
					}
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Csource_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Csource_003E5__2 = null;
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
	private struct _003CSetDiceDisplayModeAsync_003Ed__82 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DiceGameBoardPresentation _003C_003E4__this;

		public DiceGameDisplayMode mode;

		public CancellationToken ct;

		private _003C_003Ec__DisplayClass82_0 _003C_003E8__1;

		private float _003CplayRate_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0175: Unknown result type (might be due to invalid IL or missing references)
			//IL_017a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0182: Unknown result type (might be due to invalid IL or missing references)
			//IL_0249: Unknown result type (might be due to invalid IL or missing references)
			//IL_024e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0256: Unknown result type (might be due to invalid IL or missing references)
			//IL_02cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_02d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_02d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0291: Unknown result type (might be due to invalid IL or missing references)
			//IL_0296: Unknown result type (might be due to invalid IL or missing references)
			//IL_029a: Unknown result type (might be due to invalid IL or missing references)
			//IL_029f: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0137: Unknown result type (might be due to invalid IL or missing references)
			//IL_013c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0140: Unknown result type (might be due to invalid IL or missing references)
			//IL_0145: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0201: Unknown result type (might be due to invalid IL or missing references)
			//IL_0206: Unknown result type (might be due to invalid IL or missing references)
			//IL_020b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0210: Unknown result type (might be due to invalid IL or missing references)
			//IL_0214: Unknown result type (might be due to invalid IL or missing references)
			//IL_0219: Unknown result type (might be due to invalid IL or missing references)
			//IL_015a: Unknown result type (might be due to invalid IL or missing references)
			//IL_015c: Unknown result type (might be due to invalid IL or missing references)
			//IL_022e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0230: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameBoardPresentation diceGameBoardPresentation = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				switch (num)
				{
				default:
					_003C_003E8__1 = new _003C_003Ec__DisplayClass82_0();
					_003C_003E8__1._003C_003E4__this = _003C_003E4__this;
					_003C_003E8__1.mode = mode;
					DiceGameMatchController.Instance.BattleMainView?.HideDieLabels();
					if (diceGameBoardPresentation.Native != null)
					{
						diceGameBoardPresentation.CheckCurrent(ct);
						_003CplayRate_003E5__2 = DiceGameMatchModel.Instance.PlaybackSpeed;
						if (diceGameBoardPresentation.Native.ClientDriven && _003C_003E8__1.mode >= DiceGameDisplayMode.HideCurrentDice)
						{
							if (diceGameBoardPresentation.OperationSource != null)
							{
								throw new InvalidOperationException("Conflicting dice motion during visibility.");
							}
							diceGameBoardPresentation.Native.SetPlaybackRate(diceGameBoardPresentation.Token, _003CplayRate_003E5__2);
							bool visible = _003C_003E8__1.mode == DiceGameDisplayMode.ShowSelfDice;
							bool visible2 = _003C_003E8__1.mode == DiceGameDisplayMode.ShowNpcDice;
							if (_003C_003E8__1.mode == DiceGameDisplayMode.HideCurrentDice)
							{
								if (!diceGameBoardPresentation.Native.BeginVisibility(diceGameBoardPresentation.Token, diceGameBoardPresentation.PreparedSelf, visible: false))
								{
									throw new InvalidOperationException("Current-side dice hide was rejected.");
								}
								val2 = diceGameBoardPresentation.WaitVisibilityAsync(diceGameBoardPresentation.PreparedSelf, ct);
								val = val2.GetAwaiter();
								if (!val.IsCompleted)
								{
									num = (_003C_003E1__state = 0);
									_003C_003Eu__1 = val;
									_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CSetDiceDisplayModeAsync_003Ed__82>(ref val, ref this);
									return;
								}
								goto IL_0191;
							}
							if (!diceGameBoardPresentation.Native.BeginVisibility(diceGameBoardPresentation.Token, self: true, visible))
							{
								throw new InvalidOperationException("Player dice visibility was rejected.");
							}
							if (!diceGameBoardPresentation.Native.BeginVisibility(diceGameBoardPresentation.Token, self: false, visible2))
							{
								throw new InvalidOperationException("Npc dice visibility was rejected.");
							}
							val2 = UniTask.WhenAll(new UniTask[2]
							{
								diceGameBoardPresentation.WaitVisibilityAsync(self: true, ct),
								diceGameBoardPresentation.WaitVisibilityAsync(self: false, ct)
							});
							val = val2.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 1);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CSetDiceDisplayModeAsync_003Ed__82>(ref val, ref this);
								return;
							}
							goto IL_0265;
						}
						goto IL_026c;
					}
					goto end_IL_000e;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0191;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0265;
				case 2:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_0265:
					val.GetResult();
					goto IL_026c;
					IL_026c:
					val2 = diceGameBoardPresentation.RunAsync(NativeCompletion.Immediate, () => _003C_003E8__1._003C_003E4__this.Native.BeginDisplay(_003C_003E8__1._003C_003E4__this.Token, _003C_003E8__1.mode), ct, null, _003CplayRate_003E5__2);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CSetDiceDisplayModeAsync_003Ed__82>(ref val, ref this);
						return;
					}
					break;
					IL_0191:
					val.GetResult();
					goto IL_026c;
				}
				val.GetResult();
				diceGameBoardPresentation.DisplayMode = _003C_003E8__1.mode;
				diceGameBoardPresentation.RefreshDiceLoopVisibility();
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003E8__1 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003E8__1 = null;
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
	private struct _003CSyncDiceOwnersAsync_003Ed__41 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DiceGameBoardPresentation _003C_003E4__this;

		public IReadOnlyList<DiceGameEntityDataComponent> entities;

		private _003C_003Ec__DisplayClass41_0 _003C_003E8__1;

		public CancellationToken ct;

		private List<DiceGameEntityDataComponent>.Enumerator _003C_003E7__wrap1;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_03ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_03b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_03bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_02d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_02d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_02dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0489: Unknown result type (might be due to invalid IL or missing references)
			//IL_048e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0496: Unknown result type (might be due to invalid IL or missing references)
			//IL_044b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0450: Unknown result type (might be due to invalid IL or missing references)
			//IL_0454: Unknown result type (might be due to invalid IL or missing references)
			//IL_0459: Unknown result type (might be due to invalid IL or missing references)
			//IL_046e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0470: Unknown result type (might be due to invalid IL or missing references)
			//IL_0292: Unknown result type (might be due to invalid IL or missing references)
			//IL_0297: Unknown result type (might be due to invalid IL or missing references)
			//IL_029b: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_0370: Unknown result type (might be due to invalid IL or missing references)
			//IL_0375: Unknown result type (might be due to invalid IL or missing references)
			//IL_0379: Unknown result type (might be due to invalid IL or missing references)
			//IL_037e: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0393: Unknown result type (might be due to invalid IL or missing references)
			//IL_0395: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameBoardPresentation diceGameBoardPresentation = _003C_003E4__this;
			try
			{
				Awaiter val;
				UniTask val2;
				switch (num)
				{
				default:
					_003C_003E8__1 = new _003C_003Ec__DisplayClass41_0();
					_003C_003E8__1._003C_003E4__this = _003C_003E4__this;
					if (diceGameBoardPresentation.Native != null)
					{
						Dictionary<long, DiceGameDiceEntityRecord> dictionary = new Dictionary<long, DiceGameDiceEntityRecord>();
						IEnumerator<DiceGameDiceEntityRecord> enumerator = diceGameBoardPresentation.Native.GetDiceInfos(diceGameBoardPresentation.Token).GetEnumerator();
						try
						{
							while (enumerator.MoveNext())
							{
								DiceGameDiceEntityRecord current = enumerator.Current;
								dictionary[current.IncId] = current;
							}
						}
						finally
						{
							if (num < 0)
							{
								enumerator?.Dispose();
							}
						}
						_003C_003E8__1.transferred = new List<DiceGameEntityDataComponent>();
						_003C_003E8__1.selfIds = new List<long>();
						_003C_003E8__1.opponentIds = new List<long>();
						IEnumerator<DiceGameEntityDataComponent> enumerator2 = entities.GetEnumerator();
						try
						{
							while (enumerator2.MoveNext())
							{
								DiceGameEntityDataComponent current2 = enumerator2.Current;
								DiceGamePlayerDataComponent ownerPlayer = current2.OwnerPlayer;
								if (ownerPlayer == null || !dictionary.TryGetValue(current2.IncId, out var value))
								{
									Log.Instance.Error((ELogModule)202, (ELogAuthor)59, $"[DiceGame] refresh dice owner binding missing IncId={current2.IncId}", default(ReadOnlySpan<(string, object)>));
									continue;
								}
								bool flag = !ownerPlayer.IsNpc();
								if (value.IsPlayer1 != flag)
								{
									_003C_003E8__1.transferred.Add(current2);
									if (flag)
									{
										_003C_003E8__1.selfIds.Add(current2.IncId);
									}
									else
									{
										_003C_003E8__1.opponentIds.Add(current2.IncId);
									}
								}
							}
						}
						finally
						{
							if (num < 0)
							{
								enumerator2?.Dispose();
							}
						}
						if (_003C_003E8__1.transferred.Count != 0)
						{
							_003C_003E7__wrap1 = _003C_003E8__1.transferred.GetEnumerator();
							goto case 0;
						}
					}
					goto end_IL_000e;
				case 0:
					try
					{
						if (num != 0)
						{
							goto IL_02f3;
						}
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_02ec;
						IL_02ec:
						val.GetResult();
						goto IL_02f3;
						IL_02f3:
						if (_003C_003E7__wrap1.MoveNext())
						{
							_003C_003Ec__DisplayClass41_0 obj = _003C_003E8__1;
							DiceGameEntityDataComponent entityData = _003C_003E7__wrap1.Current;
							diceGameBoardPresentation.ReturnSelectionHalo(entityData.IncId);
							diceGameBoardPresentation.GroundedHaloHeights.Remove(entityData.IncId);
							entityData.GetEntity()?.GetComponent<DiceGameDiceEffectComponent>()?.Clear();
							val2 = diceGameBoardPresentation.RunAsync(NativeCompletion.Remove, () => obj._003C_003E4__this.Native.BeginRemove(obj._003C_003E4__this.Token, entityData.IncId), ct);
							val = val2.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CSyncDiceOwnersAsync_003Ed__41>(ref val, ref this);
								return;
							}
							goto IL_02ec;
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)_003C_003E7__wrap1/*cast due to constrained. prefix*/).Dispose();
						}
					}
					_003C_003E7__wrap1 = default;
					if (DiceGameMatchModel.Instance.Fsm.DicePhase == DiceGameDicePhase.WaitingRoundStart)
					{
						val2 = diceGameBoardPresentation.RunAsync(NativeCompletion.Idle, () => _003C_003E8__1._003C_003E4__this.Native.BeginAddInPrepare(_003C_003E8__1._003C_003E4__this.Token, _003C_003E8__1.selfIds, _003C_003E8__1.opponentIds), ct, () =>
						{
							foreach (DiceGameEntityDataComponent item in _003C_003E8__1.transferred)
							{
								_003C_003E8__1._003C_003E4__this.ApplyVisualPath(item.IncId);
							}
						});
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CSyncDiceOwnersAsync_003Ed__41>(ref val, ref this);
							return;
						}
						goto IL_03ca;
					}
					_003C_003E7__wrap1 = _003C_003E8__1.transferred.GetEnumerator();
					goto case 2;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_03ca;
				case 2:
					{
						try
						{
							if (num != 2)
							{
								goto IL_04ac;
							}
							val = _003C_003Eu__1;
							_003C_003Eu__1 = default;
							num = (_003C_003E1__state = -1);
							goto IL_04a5;
							IL_04a5:
							val.GetResult();
							goto IL_04ac;
							IL_04ac:
							if (_003C_003E7__wrap1.MoveNext())
							{
								_003C_003Ec__DisplayClass41_0 obj2 = _003C_003E8__1;
								DiceGameEntityDataComponent entityData2 = _003C_003E7__wrap1.Current;
								val2 = diceGameBoardPresentation.RunAsync(NativeCompletion.Idle, () => obj2._003C_003E4__this.Native.BeginAdd(obj2._003C_003E4__this.Token, !entityData2.OwnerPlayer.IsNpc(), entityData2.IncId, 5), ct, () =>
								{
									obj2._003C_003E4__this.ApplyVisualPath(entityData2.IncId);
								});
								val = val2.GetAwaiter();
								if (!val.IsCompleted)
								{
									num = (_003C_003E1__state = 2);
									_003C_003Eu__1 = val;
									_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CSyncDiceOwnersAsync_003Ed__41>(ref val, ref this);
									return;
								}
								goto IL_04a5;
							}
						}
						finally
						{
							if (num < 0)
							{
								((IDisposable)_003C_003E7__wrap1/*cast due to constrained. prefix*/).Dispose();
							}
						}
						_003C_003E7__wrap1 = default;
						break;
					}
					IL_03ca:
					val.GetResult();
					break;
				}
				diceGameBoardPresentation.CaptureGroundedHaloHeights(_003C_003E8__1.selfIds);
				diceGameBoardPresentation.CaptureGroundedHaloHeights(_003C_003E8__1.opponentIds);
				diceGameBoardPresentation.RefreshSelectionHaloPositions();
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003E8__1 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003E8__1 = null;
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
	private struct _003CSyncLessScoreAsync_003Ed__103 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public IReadOnlyCollection<int> ids;

		public DiceGameBoardPresentation _003C_003E4__this;

		public CancellationToken ct;

		private HashSet<int> _003Cdesired_003E5__2;

		private bool _003CanySpawned_003E5__3;

		private IEnumerator<int> _003C_003E7__wrap3;

		private int _003Cid_003E5__5;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameBoardPresentation diceGameBoardPresentation = _003C_003E4__this;
			try
			{
				if (num != 0)
				{
					_003Cdesired_003E5__2 = new HashSet<int>(ids);
					_003CanySpawned_003E5__3 = false;
					_003C_003E7__wrap3 = DiceGameMatchModel.Instance.EntitiesByIncId.Keys.GetEnumerator();
				}
				try
				{
					if (num == 0)
					{
						goto IL_0072;
					}
					goto IL_0191;
					IL_0191:
					DiceGameDiceEffectComponent effectComponent = default;
					while (_003C_003E7__wrap3.MoveNext())
					{
						_003Cid_003E5__5 = _003C_003E7__wrap3.Current;
						effectComponent = diceGameBoardPresentation.GetEffectComponent(_003Cid_003E5__5);
						if (effectComponent == null)
						{
							continue;
						}
						goto IL_0072;
					}
					goto end_IL_0044;
					IL_0072:
					try
					{
						Awaiter<bool> val;
						if (num != 0)
						{
							val = effectComponent.SetSyncedLoopAsync(DiceGameDiceFx.DeBuffLoop, _003Cdesired_003E5__2.Contains(_003Cid_003E5__5), ct).GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CSyncLessScoreAsync_003Ed__103>(ref val, ref this);
								return;
							}
						}
						else
						{
							val = _003C_003Eu__1;
							_003C_003Eu__1 = default;
							num = (_003C_003E1__state = -1);
						}
						if (val.GetResult())
						{
							_003CanySpawned_003E5__3 = true;
						}
					}
					catch (OperationCanceledException) when (ct.IsCancellationRequested)
					{
						throw;
					}
					catch (Exception value)
					{
						Log.Instance.Error((ELogModule)202, (ELogAuthor)59, $"[DiceGame] dice VFX failed Operation=LessScore/Target={_003Cid_003E5__5} Token={diceGameBoardPresentation.Token} Error={value}", default(ReadOnlySpan<(string, object)>));
					}
					goto IL_0191;
					end_IL_0044:;
				}
				finally
				{
					if (num < 0 && _003C_003E7__wrap3 != null)
					{
						_003C_003E7__wrap3.Dispose();
					}
				}
				_003C_003E7__wrap3 = null;
				if (_003CanySpawned_003E5__3)
				{
					AudioSystem.Instance.PostEvent("play_ui_dice_game_skill_debuff");
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cdesired_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cdesired_003E5__2 = null;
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
	private struct _003CUpdateDiceVisualsAsync_003Ed__44 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DiceGameBoardPresentation _003C_003E4__this;

		public IEnumerable<DiceGameEntityDataComponent> entities;

		public CancellationToken ct;

		private _003C_003Ec__DisplayClass44_0 _003C_003E8__1;

		private Awaiter _003C_003Eu__1;

		private List<long>.Enumerator _003C_003E7__wrap1;

		private void MoveNext()
		{
			//IL_0223: Unknown result type (might be due to invalid IL or missing references)
			//IL_0228: Unknown result type (might be due to invalid IL or missing references)
			//IL_0230: Unknown result type (might be due to invalid IL or missing references)
			//IL_0360: Unknown result type (might be due to invalid IL or missing references)
			//IL_0365: Unknown result type (might be due to invalid IL or missing references)
			//IL_036d: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_02cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_02d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0289: Unknown result type (might be due to invalid IL or missing references)
			//IL_028e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0292: Unknown result type (might be due to invalid IL or missing references)
			//IL_0297: Unknown result type (might be due to invalid IL or missing references)
			//IL_0325: Unknown result type (might be due to invalid IL or missing references)
			//IL_032a: Unknown result type (might be due to invalid IL or missing references)
			//IL_032e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0333: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_0348: Unknown result type (might be due to invalid IL or missing references)
			//IL_034a: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_0208: Unknown result type (might be due to invalid IL or missing references)
			//IL_020a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0116: Unknown result type (might be due to invalid IL or missing references)
			//IL_011b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameBoardPresentation diceGameBoardPresentation = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				switch (num)
				{
				default:
					_003C_003E8__1 = new _003C_003Ec__DisplayClass44_0();
					_003C_003E8__1._003C_003E4__this = _003C_003E4__this;
					if (diceGameBoardPresentation.Native != null)
					{
						HashSet<long> hashSet = new HashSet<long>();
						IEnumerator<DiceGameDiceEntityRecord> enumerator = diceGameBoardPresentation.Native.GetDiceInfos(diceGameBoardPresentation.Token).GetEnumerator();
						try
						{
							while (enumerator.MoveNext())
							{
								hashSet.Add(enumerator.Current.IncId);
							}
						}
						finally
						{
							if (num < 0)
							{
								enumerator?.Dispose();
							}
						}
						_003C_003E8__1.ids = new List<long>();
						_003C_003E8__1.paths = new List<string>();
						IEnumerator<DiceGameEntityDataComponent> enumerator2 = entities.GetEnumerator();
						try
						{
							while (enumerator2.MoveNext())
							{
								DiceGameEntityDataComponent current = enumerator2.Current;
								if (current.IsDice() && hashSet.Contains(current.IncId))
								{
									Nullable dice = DiceGameConfig.Instance.GetDice(current.ConfId);
									object obj;
									if (!dice.HasValue)
									{
										obj = null;
									}
									else
									{
										DiceGameDice valueOrDefault = dice.GetValueOrDefault();
										obj = valueOrDefault.DiceBP;
									}
									string text = (string)obj;
									if (string.IsNullOrWhiteSpace(text))
									{
										throw new InvalidOperationException($"Dice blueprint missing: {current.IncId}.");
									}
									_003C_003E8__1.ids.Add(current.IncId);
									_003C_003E8__1.paths.Add(text);
									diceGameBoardPresentation.ReturnSelectionHalo(current.IncId);
								}
							}
						}
						finally
						{
							if (num < 0)
							{
								enumerator2?.Dispose();
							}
						}
						val2 = diceGameBoardPresentation.RunAsync(NativeCompletion.Visuals, () => _003C_003E8__1._003C_003E4__this.Native.BeginLoadVisuals(_003C_003E8__1._003C_003E4__this.Token, _003C_003E8__1.ids, _003C_003E8__1.paths), ct);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CUpdateDiceVisualsAsync_003Ed__44>(ref val, ref this);
							return;
						}
						goto IL_023f;
					}
					goto end_IL_000e;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_023f;
				case 1:
					try
					{
						if (num != 1)
						{
							goto IL_02ea;
						}
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_02e3;
						IL_02e3:
						val.GetResult();
						goto IL_02ea;
						IL_02ea:
						while (_003C_003E7__wrap1.MoveNext())
						{
							long current2 = _003C_003E7__wrap1.Current;
							DiceGameDiceEffectComponent effectComponent = diceGameBoardPresentation.GetEffectComponent(current2);
							if (effectComponent == null)
							{
								continue;
							}
							val2 = effectComponent.RebindLoopsAsync(ct);
							val = val2.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 1);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CUpdateDiceVisualsAsync_003Ed__44>(ref val, ref this);
								return;
							}
							goto IL_02e3;
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)_003C_003E7__wrap1/*cast due to constrained. prefix*/).Dispose();
						}
					}
					_003C_003E7__wrap1 = default;
					val2 = diceGameBoardPresentation.PrepareSelectionHaloPoolAsync(ct);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CUpdateDiceVisualsAsync_003Ed__44>(ref val, ref this);
						return;
					}
					break;
				case 2:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_023f:
					val.GetResult();
					_003C_003E7__wrap1 = _003C_003E8__1.ids.GetEnumerator();
					goto case 1;
				}
				val.GetResult();
				DiceGameMatchModel instance = DiceGameMatchModel.Instance;
				diceGameBoardPresentation.SyncDiceInteraction(instance.SelectionState.Snapshot(), instance.PreviewConfirmed);
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003E8__1 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003E8__1 = null;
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
	private struct _003CWaitAddedVisualsReadyAsync_003Ed__91 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DiceGameBoardPresentation _003C_003E4__this;

		public CancellationToken ct;

		public IReadOnlyList<long> ids;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_0171: Unknown result type (might be due to invalid IL or missing references)
			//IL_0176: Unknown result type (might be due to invalid IL or missing references)
			//IL_017e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0224: Unknown result type (might be due to invalid IL or missing references)
			//IL_0229: Unknown result type (might be due to invalid IL or missing references)
			//IL_0231: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Invalid comparison between Unknown and I4
			//IL_01de: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0115: Unknown result type (might be due to invalid IL or missing references)
			//IL_011a: Unknown result type (might be due to invalid IL or missing references)
			//IL_011b: Unknown result type (might be due to invalid IL or missing references)
			//IL_011d: Unknown result type (might be due to invalid IL or missing references)
			//IL_011f: Invalid comparison between Unknown and I4
			//IL_020c: Unknown result type (might be due to invalid IL or missing references)
			//IL_020e: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c6: Invalid comparison between Unknown and I4
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0133: Unknown result type (might be due to invalid IL or missing references)
			//IL_0138: Unknown result type (might be due to invalid IL or missing references)
			//IL_013c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0141: Unknown result type (might be due to invalid IL or missing references)
			//IL_0156: Unknown result type (might be due to invalid IL or missing references)
			//IL_0158: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameBoardPresentation diceGameBoardPresentation = _003C_003E4__this;
			try
			{
				UniTask val3;
				Awaiter val;
				bool flag;
				UniTaskCompletionSource? appearanceSource2;
				Nullable val5;
				Nullable val4;
				switch (num)
				{
				default:
				{
					diceGameBoardPresentation.CheckCurrent(ct);
					UniTaskCompletionSource? operationSource = diceGameBoardPresentation.OperationSource;
					Nullable val2;
					if (operationSource == null)
					{
						val2 = null;
					}
					else
					{
						val3 = operationSource.Task;
						val2 = val3.Status;
					}
					val4 = val2;
					if (val4.HasValue)
					{
						UniTaskStatus valueOrDefault = val4.GetValueOrDefault();
						if (valueOrDefault - 2 <= 1)
						{
							flag = true;
							goto IL_0075;
						}
					}
					flag = false;
					goto IL_0075;
				}
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00d9;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_018d;
				case 2:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0240;
					}
					IL_0240:
					val.GetResult();
					goto default;
					IL_00d9:
					val.GetResult();
					goto IL_00e0;
					IL_018d:
					val.GetResult();
					goto IL_0194;
					IL_0194:
					if (diceGameBoardPresentation.AreAddedVisualsReady(ids))
					{
						break;
					}
					if (diceGameBoardPresentation.OperationSource == null)
					{
						UniTaskCompletionSource? appearanceSource = diceGameBoardPresentation.AppearanceSource;
						if (appearanceSource == null)
						{
							break;
						}
						val3 = appearanceSource.Task;
						if ((int)val3.Status > 0)
						{
							break;
						}
					}
					val3 = UniTaskExtensions.AttachExternalCancellation(UniTaskEx.Delay(16, true, (PlayerLoopTiming)0, default(CancellationToken), false), ct);
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CWaitAddedVisualsReadyAsync_003Ed__91>(ref val, ref this);
						return;
					}
					goto IL_0240;
					IL_0129:
					if (flag)
					{
						val3 = diceGameBoardPresentation.AppearanceSource.Task;
						val = val3.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CWaitAddedVisualsReadyAsync_003Ed__91>(ref val, ref this);
							return;
						}
						goto IL_018d;
					}
					goto IL_0194;
					IL_00e0:
					appearanceSource2 = diceGameBoardPresentation.AppearanceSource;
					if (appearanceSource2 == null)
					{
						val5 = null;
					}
					else
					{
						val3 = appearanceSource2.Task;
						val5 = val3.Status;
					}
					val4 = val5;
					if (val4.HasValue)
					{
						UniTaskStatus valueOrDefault = val4.GetValueOrDefault();
						if (valueOrDefault - 2 <= 1)
						{
							flag = true;
							goto IL_0129;
						}
					}
					flag = false;
					goto IL_0129;
					IL_0075:
					if (flag)
					{
						val3 = diceGameBoardPresentation.OperationSource.Task;
						val = val3.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CWaitAddedVisualsReadyAsync_003Ed__91>(ref val, ref this);
							return;
						}
						goto IL_00d9;
					}
					goto IL_00e0;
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
	private struct _003CWaitForLessScoreReadyAsync_003Ed__109 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DiceGameBoardPresentation _003C_003E4__this;

		public CancellationToken ct;

		private IEnumerator<DiceGameDiceEffectComponent> _003C_003E7__wrap1;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameBoardPresentation diceGameBoardPresentation = _003C_003E4__this;
			try
			{
				if (num != 0)
				{
					_003C_003E7__wrap1 = diceGameBoardPresentation.GetEffectComponents().GetEnumerator();
				}
				try
				{
					if (num == 0)
					{
						goto IL_0038;
					}
					goto IL_0120;
					IL_0120:
					DiceGameDiceEffectComponent current = default;
					if (_003C_003E7__wrap1.MoveNext())
					{
						current = _003C_003E7__wrap1.Current;
						goto IL_0038;
					}
					goto end_IL_0023;
					IL_0038:
					try
					{
						Awaiter val2;
						if (num != 0)
						{
							UniTask val = current.WaitLoopsReadyAsync(ct);
							val2 = val.GetAwaiter();
							if (!val2.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val2;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CWaitForLessScoreReadyAsync_003Ed__109>(ref val2, ref this);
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
					catch (OperationCanceledException) when (ct.IsCancellationRequested)
					{
						throw;
					}
					catch (Exception value)
					{
						Log.Instance.Error((ELogModule)202, (ELogAuthor)59, $"[DiceGame] dice VFX failed Operation=WaitLoopsReady Token={diceGameBoardPresentation.Token} Error={value}", default(ReadOnlySpan<(string, object)>));
					}
					goto IL_0120;
					end_IL_0023:;
				}
				finally
				{
					if (num < 0 && _003C_003E7__wrap1 != null)
					{
						_003C_003E7__wrap1.Dispose();
					}
				}
				_003C_003E7__wrap1 = null;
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
	private struct _003CWaitShakeRiseAsync_003Ed__73 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DiceGameBoardPresentation _003C_003E4__this;

		public CancellationToken ct;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameBoardPresentation diceGameBoardPresentation = _003C_003E4__this;
			try
			{
				if (num != 0)
				{
					goto IL_0011;
				}
				Awaiter val = _003C_003Eu__1;
				_003C_003Eu__1 = default;
				num = (_003C_003E1__state = -1);
				goto IL_00a7;
				IL_00a7:
				val.GetResult();
				goto IL_0011;
				IL_0011:
				diceGameBoardPresentation.CheckCurrent(ct);
				if (diceGameBoardPresentation.Native.CapturePlayback(diceGameBoardPresentation.Token).bShakeRising)
				{
					UniTask val2 = UniTaskExtensions.AttachExternalCancellation(UniTaskEx.Delay(16, true, (PlayerLoopTiming)0, default(CancellationToken), false), ct);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CWaitShakeRiseAsync_003Ed__73>(ref val, ref this);
						return;
					}
					goto IL_00a7;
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
	private struct _003CWaitVisibilityAsync_003Ed__84 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DiceGameBoardPresentation _003C_003E4__this;

		public CancellationToken ct;

		public bool self;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameBoardPresentation diceGameBoardPresentation = _003C_003E4__this;
			try
			{
				if (num != 0)
				{
					goto IL_0011;
				}
				Awaiter val = _003C_003Eu__1;
				_003C_003Eu__1 = default;
				num = (_003C_003E1__state = -1);
				goto IL_00a3;
				IL_00a3:
				val.GetResult();
				goto IL_0011;
				IL_0011:
				diceGameBoardPresentation.CheckCurrent(ct);
				if (!diceGameBoardPresentation.Native.IsVisibilityFinished(diceGameBoardPresentation.Token, self))
				{
					UniTask val2 = UniTaskExtensions.AttachExternalCancellation(UniTaskEx.Delay(16, true, (PlayerLoopTiming)0, default(CancellationToken), false), ct);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CWaitVisibilityAsync_003Ed__84>(ref val, ref this);
						return;
					}
					goto IL_00a3;
				}
				diceGameBoardPresentation.CheckCurrent(ct);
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
	private struct _003CWatchShakeLoopAudioAsync_003Ed__68 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public int watchVersion;

		public DiceGameBoardPresentation _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameBoardPresentation diceGameBoardPresentation = _003C_003E4__this;
			try
			{
				if (num != 0)
				{
					goto IL_00fd;
				}
				Awaiter val = _003C_003Eu__1;
				_003C_003Eu__1 = default;
				num = (_003C_003E1__state = -1);
				goto IL_007b;
				IL_007b:
				val.GetResult();
				if (watchVersion == diceGameBoardPresentation.ShakeLoopWatchVersion && diceGameBoardPresentation.ActiveShakeLoopAudioHandle != 0)
				{
					if (diceGameBoardPresentation.Native == null || !diceGameBoardPresentation.Enabled || diceGameBoardPresentation.IsCancelled())
					{
						diceGameBoardPresentation.StopShakeLoopAudio();
					}
					else
					{
						if (!diceGameBoardPresentation.Native.ClientDriven || (diceGameBoardPresentation.Native.IsSessionValid(diceGameBoardPresentation.Token) && diceGameBoardPresentation.Native.CapturePlayback(diceGameBoardPresentation.Token).bShaking))
						{
							goto IL_00fd;
						}
						diceGameBoardPresentation.StopShakeLoopAudio();
					}
				}
				goto end_IL_000e;
				IL_00fd:
				if (watchVersion == diceGameBoardPresentation.ShakeLoopWatchVersion && diceGameBoardPresentation.ActiveShakeLoopAudioHandle != 0)
				{
					UniTask val2 = UniTaskEx.Delay(16, true, (PlayerLoopTiming)0, default(CancellationToken), false);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CWatchShakeLoopAudioAsync_003Ed__68>(ref val, ref this);
						return;
					}
					goto IL_007b;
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

	internal const int MaxDicePerSide = 8;

	private readonly IDiceGameNativeBoardApi? Native;

	private readonly int Version;

	private int Token;

	private bool Enabled;

	private bool Ended;

	private bool InputEnabled;

	private bool TurnPrepared;

	private bool PreparedSelf;

	private DiceGameDisplayMode DisplayMode;

	private readonly UniTaskCompletionSource CancelledSource = new UniTaskCompletionSource();

	private UniTaskCompletionSource? OperationSource;

	private UniTaskCompletionSource? AppearanceSource;

	private long PendingOperation;

	private bool InitialAppearanceStarted;

	private CancellationTokenSource? ShakeCancellation;

	private int ActiveRollAudioHandle;

	private int ActiveShakeLoopAudioHandle;

	private int ActiveRefreshAudioHandle;

	private int ShakeLoopWatchVersion;

	private const string SelectionHaloReason = "[DiceGame][SelectionHaloPool]";

	private const double SelectionHaloTableClearance = 0.25;

	private static readonly FName SelectionHaloColorParameter = new FName("Color");

	private UniTaskCompletionSource? SelectionHaloPreparation;

	private string SelectionHaloPath = string.Empty;

	private FLinearColor GreenHaloColor;

	private FLinearColor RedHaloColor;

	private float HaloWarmupSeconds;

	private float HaloWarmupTickSeconds;

	private readonly HashSet<int> AvailableSelectionHalos = new HashSet<int>();

	private readonly Dictionary<int, UniTaskCompletionSource<int>> CreatingSelectionHalos = new Dictionary<int, UniTaskCompletionSource<int>>();

	private readonly Dictionary<long, double> GroundedHaloHeights = new Dictionary<long, double>();

	private readonly Dictionary<int, SelectionHaloBinding> SelectionHaloByDice = new Dictionary<int, SelectionHaloBinding>();

	private const float SwipeHoverLiftHeight = 1.7f;

	private const float SwipeHoverPoseDurationSeconds = 0.08f;

	private const float SwipeHoverImmediateClearDurationSeconds = 0.001f;

	private const int SwipeHoverFlushTimeoutMs = 1000;

	private static readonly FName DiceBoardOutlineWidthName = new FName("OutlineClipWidth");

	private static readonly FName DiceBoardOutlineColorName = new FName("OutlineColor");

	private static readonly FName DiceBoardOutlineColorTintName = new FName("OutlineColorTint");

	private readonly HashSet<int> SwipeHoveredDiceIds = new HashSet<int>();

	private readonly HashSet<int> CommittedSwipeHoverIds = new HashSet<int>();

	private readonly HashSet<int> AppliedPoseLiftIds = new HashSet<int>();

	private readonly List<long> ScratchPoseTargetIds = new List<long>(8);

	private readonly List<int> ScratchStaleSwipeIds = new List<int>(8);

	private readonly Dictionary<int, CachedDieHoverOutline> CachedHoverOutlines = new Dictionary<int, CachedDieHoverOutline>();

	private long RequestedHoveredDiceId = -1L;

	private long LastEffectiveNativeHoveredId = -1L;

	internal bool AwaitingPrepareAdd { get; private set; }

	internal int Generation => Version;

	internal bool FlowEnabled => Enabled;

	internal UniTask Cancelled
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			return CancelledSource.Task;
		}
	}

	internal DiceGameBoardPresentation(int generation, IDiceGameNativeBoardApi? native)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected Obj, but got Unknown
		Version = generation;
		Native = native;
		if (Native != null)
		{
			Native.OperationFinished += OnFinished;
			Native.OperationMilestone += OnMilestone;
		}
	}

	internal bool IsDiceMotionRunning()
	{
		return OperationSource != null;
	}

	internal bool IsNativeAvailable()
	{
		return Native != null;
	}

	internal int GetSelectionConfirmDurationMs()
	{
		return Native?.SelectionConfirmDurationMs ?? 0;
	}

	internal int GetContinueScoreDurationMs()
	{
		return Native?.ContinueScoreDurationMs ?? 0;
	}

	[AsyncStateMachine(typeof(_003CResetTurnAsync_003Ed__36))]
	internal UniTask ResetTurnAsync(bool self, CancellationToken ct)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CResetTurnAsync_003Ed__36 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.self = self;
		obj.ct = ct;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CResetTurnAsync_003Ed__36>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	internal bool IsCancelled()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Invalid comparison between Unknown and I4
		if (!Ended)
		{
			UniTask task = CancelledSource.Task;
			return (int)task.Status > 0;
		}
		return true;
	}

	internal bool IsInputEnabled()
	{
		if (InputEnabled && Enabled && !IsCancelled())
		{
			return PendingOperation == 0;
		}
		return false;
	}

	internal void BeginSession(IReadOnlyList<long> selfIds, IReadOnlyList<long> opponentIds)
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		if (Native == null)
		{
			return;
		}
		if (Native.ClientDriven)
		{
			UWorld val = GlobalData.World ?? throw new InvalidOperationException("Dice world is unavailable.");
			ULevel loadedSceneLevel = DiceGameBattleMainViewInfoDynamicData.GetLoadedSceneLevel(val);
			ADiceThrowActor anchor = null;
			TArray<AActor> val2 = new TArray<AActor>();
			UGameplayStatics.GetAllActorsOfClass((UObject)(object)val, TSubclassOf<AActor>.op_Implicit(ADiceThrowActor.StaticClass()), ref val2);
			for (int i = 0; i < val2.Num(); i++)
			{
				AActor val3 = val2.Get(i);
				ADiceThrowActor val4 = (ADiceThrowActor)(object)((val3 is ADiceThrowActor) ? val3 : null);
				if (val4 != null && loadedSceneLevel != null && ((AActor)val4).GetLevel() == loadedSceneLevel)
				{
					anchor = val4;
					break;
				}
			}
			if (!Native.ConfigureClient(val, anchor))
			{
				throw new InvalidOperationException("Native client presentation could not be configured.");
			}
		}
		Token = Native.CreateSession(selfIds, opponentIds);
		Enabled = Token > 0 && Native.IsSessionValid(Token);
		if (Enabled)
		{
			return;
		}
		throw new InvalidOperationException("Native dice board could not be created.");
	}

	internal void BindDiceView(DiceGameDiceViewComponent view)
	{
		view.Bind(this);
	}

	[AsyncStateMachine(typeof(_003CSyncDiceOwnersAsync_003Ed__41))]
	internal UniTask SyncDiceOwnersAsync(IReadOnlyList<DiceGameEntityDataComponent> entities, CancellationToken ct)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CSyncDiceOwnersAsync_003Ed__41 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.entities = entities;
		obj.ct = ct;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CSyncDiceOwnersAsync_003Ed__41>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPlayOpeningDiceRefreshAsync_003Ed__42))]
	internal UniTask PlayOpeningDiceRefreshAsync(DiceGameMatchRefreshType refreshType, IReadOnlyDictionary<int, DiceGameMatchUnit> targetEntities, CancellationToken ct)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayOpeningDiceRefreshAsync_003Ed__42 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.refreshType = refreshType;
		obj.targetEntities = targetEntities;
		obj.ct = ct;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayOpeningDiceRefreshAsync_003Ed__42>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	internal UniTask UpdateDiceVisualsAsync(IReadOnlyDictionary<int, DiceGameEntityDataComponent> entities, CancellationToken ct = default(CancellationToken))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		return UpdateDiceVisualsAsync(entities.Values, ct);
	}

	[AsyncStateMachine(typeof(_003CUpdateDiceVisualsAsync_003Ed__44))]
	internal UniTask UpdateDiceVisualsAsync(IEnumerable<DiceGameEntityDataComponent> entities, CancellationToken ct = default(CancellationToken))
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CUpdateDiceVisualsAsync_003Ed__44 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.entities = entities;
		obj.ct = ct;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CUpdateDiceVisualsAsync_003Ed__44>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	internal void Cancel()
	{
		CancelledSource.TrySetResult();
		StopShakeHold();
		StopShakeLoopAudio();
		StopActiveRollAudio();
		StopActiveRefreshAudio();
		InputEnabled = false;
		ResetSwipeHoverTracking();
		ClearDiceEffects();
		DestroySelectionHaloPool();
		if (Native != null && PendingOperation != 0L)
		{
			Native.AbortSession(Token, PendingOperation);
		}
		IDiceGameNativeBoardApi? native = Native;
		if (native != null && native.ClientDriven)
		{
			if (PendingOperation == 0L && Enabled)
			{
				Native.DestroySession(Token);
			}
			Enabled = false;
			UniTaskCompletionSource? operationSource = OperationSource;
			if (operationSource != null)
			{
				operationSource.TrySetCanceled(default(CancellationToken));
			}
		}
		else
		{
			UniTaskCompletionSource? operationSource2 = OperationSource;
			if (operationSource2 != null)
			{
				operationSource2.TrySetException((Exception)new OperationCanceledException());
			}
		}
		UniTaskCompletionSource? appearanceSource = AppearanceSource;
		if (appearanceSource != null)
		{
			appearanceSource.TrySetException((Exception)new OperationCanceledException());
		}
	}

	internal void EndSession()
	{
		Dispose();
	}

	public void Dispose()
	{
		if (Ended)
		{
			return;
		}
		Cancel();
		if (Native != null)
		{
			if (Token > 0)
			{
				Native.DestroySession(Token);
			}
			Native.OperationFinished -= OnFinished;
			Native.OperationMilestone -= OnMilestone;
			Native.Dispose();
		}
		Enabled = false;
		Token = 0;
		Ended = true;
	}

	private void OnFinished(int token, long id, int result, int error)
	{
		if (token == Token && id == PendingOperation && OperationSource != null)
		{
			switch (result)
			{
			case 0:
				OperationSource.TrySetResult();
				return;
			case 2:
				OperationSource.TrySetException((Exception)new OperationCanceledException());
				return;
			}
			OperationSource.TrySetException((Exception)new InvalidOperationException($"Native dice operation {id} failed: {error}."));
		}
	}

	private void OnMilestone(int token, long id, int milestone)
	{
		if (token == Token && id == PendingOperation && milestone == 0)
		{
			UniTaskCompletionSource? appearanceSource = AppearanceSource;
			if (appearanceSource != null)
			{
				appearanceSource.TrySetResult();
			}
		}
	}

	private void CheckCurrent(CancellationToken ct)
	{
		ct.ThrowIfCancellationRequested();
		if (IsCancelled())
		{
			throw new OperationCanceledException();
		}
		if (Native != null && (!Enabled || !Native.IsSessionValid(Token)))
		{
			throw new DiceGameActionExecutionException(DiceGameActionAbortReason.RuntimeMissing, "Native dice board is no longer available.");
		}
	}

	[AsyncStateMachine(typeof(_003CRunAsync_003Ed__51))]
	private UniTask RunAsync(NativeCompletion completion, Func<long> begin, CancellationToken ct, Action? afterBegin = null, float? playRate = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		_003CRunAsync_003Ed__51 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.completion = completion;
		obj.begin = begin;
		obj.ct = ct;
		obj.afterBegin = afterBegin;
		obj.playRate = playRate;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRunAsync_003Ed__51>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private static bool IsNativeComplete(NativeCompletion completion, FDiceGameNativePlaybackState state)
	{
		return completion switch
		{
			NativeCompletion.Ready => state.bRollReady, 
			NativeCompletion.Settled => state.bSettled, 
			NativeCompletion.Arranged => state.bArranged, 
			NativeCompletion.Idle => !state.bMoving && state.bVisualsReady, 
			NativeCompletion.Visuals => state.bVisualsReady, 
			NativeCompletion.Remove => state.bRemoveFinished && !state.bMoving, 
			NativeCompletion.Pose => state.bPoseFinished, 
			_ => true, 
		};
	}

	[AsyncStateMachine(typeof(_003CPlayInitialAppearanceAsync_003Ed__53))]
	internal UniTask PlayInitialAppearanceAsync(bool animate, CancellationToken ct)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayInitialAppearanceAsync_003Ed__53 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.animate = animate;
		obj.ct = ct;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayInitialAppearanceAsync_003Ed__53>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPrepareRollAsync_003Ed__54))]
	internal UniTask PrepareRollAsync(bool self, CancellationToken ct = default(CancellationToken), float? playRate = null, bool playSideAudio = true)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		_003CPrepareRollAsync_003Ed__54 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.self = self;
		obj.ct = ct;
		obj.playRate = playRate;
		obj.playSideAudio = playSideAudio;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPrepareRollAsync_003Ed__54>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRestoreAllDiceForRollAsync_003Ed__55))]
	internal UniTask RestoreAllDiceForRollAsync(bool self, CancellationToken ct = default(CancellationToken), float? playRate = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CRestoreAllDiceForRollAsync_003Ed__55 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.self = self;
		obj.ct = ct;
		obj.playRate = playRate;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRestoreAllDiceForRollAsync_003Ed__55>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPlayThrowAsync_003Ed__56))]
	internal UniTask PlayThrowAsync(IReadOnlyList<DiceGameDiceFaceTarget> targets, bool self, CancellationToken ct, float? playRate = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayThrowAsync_003Ed__56 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.targets = targets;
		obj.self = self;
		obj.ct = ct;
		obj.playRate = playRate;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayThrowAsync_003Ed__56>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPlayLastDieThrowAsync_003Ed__57))]
	private UniTask PlayLastDieThrowAsync(IReadOnlyList<DiceGameDiceFaceTarget> targets, float baseRate, DiceGameBattleMainView lastDieCameraView, CancellationToken ct)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayLastDieThrowAsync_003Ed__57 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.targets = targets;
		obj.baseRate = baseRate;
		obj.lastDieCameraView = lastDieCameraView;
		obj.ct = ct;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayLastDieThrowAsync_003Ed__57>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CDriveLastDiePlaybackRateAsync_003Ed__58))]
	private UniTask DriveLastDiePlaybackRateAsync(DiceGameLastDieTimeline timeline, float baseRate, float initialTimelineSeconds, double startTimeMs, CancellationToken ct)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		_003CDriveLastDiePlaybackRateAsync_003Ed__58 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.timeline = timeline;
		obj.baseRate = baseRate;
		obj.initialTimelineSeconds = initialTimelineSeconds;
		obj.startTimeMs = startTimeMs;
		obj.ct = ct;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CDriveLastDiePlaybackRateAsync_003Ed__58>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CEnsureDicePreparedForThrowAsync_003Ed__59))]
	private UniTask EnsureDicePreparedForThrowAsync(int targetCount, bool self, float rate, CancellationToken ct)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		_003CEnsureDicePreparedForThrowAsync_003Ed__59 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.targetCount = targetCount;
		obj.self = self;
		obj.rate = rate;
		obj.ct = ct;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CEnsureDicePreparedForThrowAsync_003Ed__59>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private static DiceGameBattleMainView? TryAcquireLastDieCameraView(bool self, int targetCount)
	{
		if (!self || targetCount != 1)
		{
			return null;
		}
		DiceGameBattleMainView battleMainView = DiceGameMatchController.Instance.BattleMainView;
		if (battleMainView == null || !battleMainView.TryBeginLastDieZoomIn())
		{
			return null;
		}
		return battleMainView;
	}

	[AsyncStateMachine(typeof(_003CPlayShakeRiseToApexAsync_003Ed__61))]
	private UniTask PlayShakeRiseToApexAsync(float rate, DiceGameBattleMainView? lastDieCameraView, CancellationToken ct, float riseDuration = 0f, bool playMultiShakeLoopAudio = false)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayShakeRiseToApexAsync_003Ed__61 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.rate = rate;
		obj.lastDieCameraView = lastDieCameraView;
		obj.ct = ct;
		obj.riseDuration = riseDuration;
		obj.playMultiShakeLoopAudio = playMultiShakeLoopAudio;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayShakeRiseToApexAsync_003Ed__61>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CExecuteDropUntilSettledAsync_003Ed__62))]
	private UniTask ExecuteDropUntilSettledAsync(IReadOnlyList<DiceGameDiceFaceTarget> targets, float rate, DiceGameBattleMainView? lastDieCameraView, CancellationToken ct)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		_003CExecuteDropUntilSettledAsync_003Ed__62 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.targets = targets;
		obj.rate = rate;
		obj.lastDieCameraView = lastDieCameraView;
		obj.ct = ct;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CExecuteDropUntilSettledAsync_003Ed__62>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void StopActiveRollAudio()
	{
		int activeRollAudioHandle = ActiveRollAudioHandle;
		ActiveRollAudioHandle = 0;
		if (activeRollAudioHandle != 0)
		{
			AudioSystem.Instance.ExecuteAction(activeRollAudioHandle, (EAudioActionType)0, (Nullable)null);
		}
	}

	private void StartRefreshAudio(string audioEvent)
	{
		StopActiveRefreshAudio();
		ActiveRefreshAudioHandle = AudioSystem.Instance.PostEvent(audioEvent);
	}

	private void StopActiveRefreshAudio()
	{
		int activeRefreshAudioHandle = ActiveRefreshAudioHandle;
		ActiveRefreshAudioHandle = 0;
		if (activeRefreshAudioHandle != 0)
		{
			AudioSystem.Instance.ExecuteAction(activeRefreshAudioHandle, (EAudioActionType)0, (Nullable)null);
		}
	}

	private void StartShakeLoopAudio()
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		if (ActiveShakeLoopAudioHandle == 0)
		{
			int num = AudioSystem.Instance.PostEvent("play_ui_dice_game_move_all_loop");
			if (num != 0)
			{
				ActiveShakeLoopAudioHandle = num;
				UniTaskExtensions.Forget(WatchShakeLoopAudioAsync(++ShakeLoopWatchVersion));
			}
		}
	}

	private void StopShakeLoopAudio()
	{
		ShakeLoopWatchVersion++;
		int activeShakeLoopAudioHandle = ActiveShakeLoopAudioHandle;
		ActiveShakeLoopAudioHandle = 0;
		if (activeShakeLoopAudioHandle != 0)
		{
			AudioSystem.Instance.ExecuteAction(activeShakeLoopAudioHandle, (EAudioActionType)0, (Nullable)null);
		}
	}

	[AsyncStateMachine(typeof(_003CWatchShakeLoopAudioAsync_003Ed__68))]
	private UniTask WatchShakeLoopAudioAsync(int watchVersion)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CWatchShakeLoopAudioAsync_003Ed__68 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.watchVersion = watchVersion;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CWatchShakeLoopAudioAsync_003Ed__68>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private bool IsMultiDiceReadyToShake(bool self)
	{
		int activeDiceCount = GetActiveDiceCount(self);
		if (activeDiceCount > 0)
		{
			return activeDiceCount >= 2;
		}
		DiceGameMatchModel instance = DiceGameMatchModel.Instance;
		DiceGamePlayerDataComponent diceGamePlayerDataComponent = (self ? instance.SelfPlayer : instance.NpcPlayer);
		if (diceGamePlayerDataComponent == null)
		{
			return false;
		}
		int num = 0;
		foreach (DiceGameDiceDataComponent die in diceGamePlayerDataComponent.Dice)
		{
			if (die.State != DiceGameDiceState.Grabbed)
			{
				num++;
				if (num >= 2)
				{
					return true;
				}
			}
		}
		return false;
	}

	internal bool SetShakeHeld(bool held)
	{
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		if (Native == null || !Enabled || (held && (IsCancelled() || PendingOperation != 0L)))
		{
			return false;
		}
		if (!Native.ClientDriven)
		{
			bool flag = Native.SetShakeHeld(Token, held);
			if (held & flag)
			{
				if (IsMultiDiceReadyToShake(self: true))
				{
					StartShakeLoopAudio();
				}
			}
			else if (!held && !DiceGameMatchController.Instance.RequestPending && DiceGameMatchModel.Instance.Fsm.DicePhase != DiceGameDicePhase.Rolling)
			{
				StopShakeLoopAudio();
			}
			return flag;
		}
		if (!held)
		{
			StopShakeHold();
			return true;
		}
		if (ShakeCancellation != null)
		{
			return true;
		}
		if (!Native.IsSessionValid(Token))
		{
			return false;
		}
		Native.SetPlaybackRate(Token, DiceGameMatchModel.Instance.PlaybackSpeed);
		if (!Native.StartShake(Token))
		{
			return false;
		}
		if (IsMultiDiceReadyToShake(self: true))
		{
			StartShakeLoopAudio();
		}
		ShakeCancellation = new CancellationTokenSource();
		UniTaskExtensions.Forget(HoldShakeAsync(ShakeCancellation.Token));
		return true;
	}

	private void StopShakeHold()
	{
		CancellationTokenSource? shakeCancellation = ShakeCancellation;
		ShakeCancellation = null;
		shakeCancellation?.Cancel();
		shakeCancellation?.Dispose();
	}

	[AsyncStateMachine(typeof(_003CHoldShakeAsync_003Ed__72))]
	private UniTask HoldShakeAsync(CancellationToken ct)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CHoldShakeAsync_003Ed__72 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.ct = ct;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CHoldShakeAsync_003Ed__72>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CWaitShakeRiseAsync_003Ed__73))]
	private UniTask WaitShakeRiseAsync(CancellationToken ct)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CWaitShakeRiseAsync_003Ed__73 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.ct = ct;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CWaitShakeRiseAsync_003Ed__73>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPlayFaceChangeAsync_003Ed__74))]
	internal UniTask PlayFaceChangeAsync(IReadOnlyList<DiceGameDiceFaceTarget> targets, CancellationToken ct, DiceGameDiceFx? effect = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayFaceChangeAsync_003Ed__74 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.targets = targets;
		obj.ct = ct;
		obj.effect = effect;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayFaceChangeAsync_003Ed__74>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CArrangeDiceAsync_003Ed__75))]
	internal UniTask ArrangeDiceAsync(CancellationToken ct = default(CancellationToken), float? playRate = null, bool expandScoreOnStart = false)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CArrangeDiceAsync_003Ed__75 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.ct = ct;
		obj.playRate = playRate;
		obj.expandScoreOnStart = expandScoreOnStart;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CArrangeDiceAsync_003Ed__75>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPlayRageAsync_003Ed__76))]
	internal UniTask PlayRageAsync(long id, CancellationToken ct)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayRageAsync_003Ed__76 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.id = id;
		obj.ct = ct;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayRageAsync_003Ed__76>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPlayRageAsync_003Ed__77))]
	internal UniTask PlayRageAsync(IReadOnlyList<long> ids, CancellationToken ct)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayRageAsync_003Ed__77 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.ids = ids;
		obj.ct = ct;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayRageAsync_003Ed__77>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCollectSelectedDiceAsync_003Ed__78))]
	internal UniTask CollectSelectedDiceAsync(IReadOnlyList<int> ids, CancellationToken ct)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CCollectSelectedDiceAsync_003Ed__78 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.ids = ids;
		obj.ct = ct;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCollectSelectedDiceAsync_003Ed__78>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCollectDiceAsync_003Ed__79))]
	internal UniTask CollectDiceAsync(IReadOnlyList<long> ids, CancellationToken ct = default(CancellationToken), float? playRate = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CCollectDiceAsync_003Ed__79 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.ids = ids;
		obj.ct = ct;
		obj.playRate = playRate;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCollectDiceAsync_003Ed__79>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	internal void ClearOnSideActionLoops(IReadOnlyList<int> ids)
	{
		foreach (int id in ids)
		{
			GetEffectComponent(id)?.ClearActionLoops((DiceGameDiceShowClearType)1);
		}
	}

	internal void ClearOnSideActionLoops(IReadOnlyList<long> ids)
	{
		foreach (long id in ids)
		{
			GetEffectComponent(id)?.ClearActionLoops((DiceGameDiceShowClearType)1);
		}
	}

	[AsyncStateMachine(typeof(_003CSetDiceDisplayModeAsync_003Ed__82))]
	internal UniTask SetDiceDisplayModeAsync(DiceGameDisplayMode mode, CancellationToken ct)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CSetDiceDisplayModeAsync_003Ed__82 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.mode = mode;
		obj.ct = ct;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CSetDiceDisplayModeAsync_003Ed__82>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void RefreshDiceLoopVisibility()
	{
		foreach (DiceGameDiceEffectComponent effectComponent in GetEffectComponents())
		{
			effectComponent.RefreshLoopVisibility();
		}
	}

	[AsyncStateMachine(typeof(_003CWaitVisibilityAsync_003Ed__84))]
	private UniTask WaitVisibilityAsync(bool self, CancellationToken ct)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CWaitVisibilityAsync_003Ed__84 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.self = self;
		obj.ct = ct;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CWaitVisibilityAsync_003Ed__84>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	internal void SyncSortPoints(DiceGameMatchModel model)
	{
		foreach (int diceThrowIncId in model.GetDiceThrowIncIds())
		{
			if (model.TryGetDicePoint(diceThrowIncId, out var point))
			{
				int sortPoint = (model.IsSelfTurn ? point : (-point));
				SetSortPoint(diceThrowIncId, sortPoint);
			}
		}
	}

	private void SetSortPoint(long id, int sortPoint)
	{
		if (Native == null || Native.SetSortPoint(Token, id, sortPoint))
		{
			return;
		}
		throw new InvalidOperationException("Native dice sort point rejected.");
	}

	[AsyncStateMachine(typeof(_003CAddDiceAsync_003Ed__87))]
	internal UniTask AddDiceAsync(bool self, long id, CancellationToken ct, float? playRate = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		_003CAddDiceAsync_003Ed__87 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.self = self;
		obj.id = id;
		obj.ct = ct;
		obj.playRate = playRate;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CAddDiceAsync_003Ed__87>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CAddDiceToPrepareAreaAsync_003Ed__88))]
	internal UniTask AddDiceToPrepareAreaAsync(IReadOnlyList<long> selfIds, IReadOnlyList<long> opponentIds, CancellationToken ct, float? playRate = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		_003CAddDiceToPrepareAreaAsync_003Ed__88 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.selfIds = selfIds;
		obj.opponentIds = opponentIds;
		obj.ct = ct;
		obj.playRate = playRate;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CAddDiceToPrepareAreaAsync_003Ed__88>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void ApplyVisualPath(long id)
	{
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		if (id < int.MinValue || id > int.MaxValue || !DiceGameMatchModel.Instance.EntitiesByIncId.TryGetValue((int)id, out DiceGameEntityDataComponent value))
		{
			throw new InvalidOperationException("Dice visual target does not exist.");
		}
		Nullable dice = DiceGameConfig.Instance.GetDice(value.ConfId);
		object obj;
		if (!dice.HasValue)
		{
			obj = null;
		}
		else
		{
			DiceGameDice valueOrDefault = dice.GetValueOrDefault();
			obj = valueOrDefault.DiceBP;
		}
		string text = (string)obj;
		if (string.IsNullOrWhiteSpace(text) || Native == null)
		{
			throw new InvalidOperationException($"Dice visual request is invalid: {id}.");
		}
		if (!Native.SetVisualPath(Token, id, text))
		{
			throw new InvalidOperationException($"Dice visual request rejected: {id}.");
		}
	}

	[AsyncStateMachine(typeof(_003CPlayAddedEffectsAsync_003Ed__90))]
	private UniTask PlayAddedEffectsAsync(IReadOnlyList<long> ids, CancellationToken ct, float? playRate = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayAddedEffectsAsync_003Ed__90 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.ids = ids;
		obj.ct = ct;
		obj.playRate = playRate;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayAddedEffectsAsync_003Ed__90>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CWaitAddedVisualsReadyAsync_003Ed__91))]
	private UniTask WaitAddedVisualsReadyAsync(IReadOnlyList<long> ids, CancellationToken ct)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CWaitAddedVisualsReadyAsync_003Ed__91 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.ids = ids;
		obj.ct = ct;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CWaitAddedVisualsReadyAsync_003Ed__91>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private bool AreAddedVisualsReady(IReadOnlyList<long> ids)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Invalid comparison between Unknown and I4
		if (Native == null || !Enabled || IsCancelled())
		{
			return false;
		}
		UniTaskCompletionSource? appearanceSource = AppearanceSource;
		if (appearanceSource != null)
		{
			UniTask task = appearanceSource.Task;
			if ((int)task.Status == 1)
			{
				goto IL_0082;
			}
		}
		if (PendingOperation == 0L)
		{
			return false;
		}
		if (Native.ClientDriven)
		{
			FDiceGameNativePlaybackState val = Native.CapturePlayback(Token);
			if (!val.bValid || val.Receipt != PendingOperation || !val.bVisualsReady)
			{
				return false;
			}
		}
		goto IL_0082;
		IL_0082:
		for (int i = 0; i < ids.Count; i++)
		{
			USkeletalMeshComponent diceMesh = GetDiceMesh(ids[i]);
			if (diceMesh == null || !((UnrealObject)diceMesh).IsValid())
			{
				return false;
			}
		}
		return true;
	}

	[AsyncStateMachine(typeof(_003CRemoveDiceAsync_003Ed__93))]
	internal UniTask RemoveDiceAsync(long id, CancellationToken ct, float? playRate = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CRemoveDiceAsync_003Ed__93 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.id = id;
		obj.ct = ct;
		obj.playRate = playRate;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRemoveDiceAsync_003Ed__93>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	internal IReadOnlyList<DiceGameDiceEntityRecord> GetPresentedDiceRecords()
	{
		return Native?.GetDiceInfos(Token) ?? Array.Empty<DiceGameDiceEntityRecord>();
	}

	internal bool IsSettled()
	{
		if (Native != null)
		{
			return Native.IsSettled(Token);
		}
		return true;
	}

	internal bool IsSelectionReady()
	{
		if (Native != null)
		{
			return Native.IsSelectionReady(Token);
		}
		return true;
	}

	private DiceGameDiceEffectComponent? GetEffectComponent(long id)
	{
		if (id < int.MinValue || id > int.MaxValue)
		{
			return null;
		}
		return DiceGameMatchModel.Instance.GetEntity((int)id)?.GetComponent<DiceGameDiceEffectComponent>();
	}

	private IEnumerable<DiceGameDiceEffectComponent> GetEffectComponents()
	{
		foreach (int key in DiceGameMatchModel.Instance.EntitiesByIncId.Keys)
		{
			DiceGameDiceEffectComponent effectComponent = GetEffectComponent(key);
			if (effectComponent != null)
			{
				yield return effectComponent;
			}
		}
	}

	[AsyncStateMachine(typeof(_003CPlayCopyAsync_003Ed__99))]
	internal UniTask PlayCopyAsync(long sourceIncId, long targetIncId, CancellationToken ct)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayCopyAsync_003Ed__99 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.sourceIncId = sourceIncId;
		obj.targetIncId = targetIncId;
		obj.ct = ct;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayCopyAsync_003Ed__99>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPlayUpGrowGoldAsync_003Ed__100))]
	internal UniTask PlayUpGrowGoldAsync(IReadOnlyList<long> ids, DiceGameDiceShowClearType clearType, CancellationToken ct)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayUpGrowGoldAsync_003Ed__100 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.ids = ids;
		obj.clearType = clearType;
		obj.ct = ct;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayUpGrowGoldAsync_003Ed__100>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPlayEffectBatchAsync_003Ed__101))]
	internal UniTask PlayEffectBatchAsync(DiceGameDiceFx fx, IReadOnlyList<long> ids, CancellationToken ct = default(CancellationToken), float? playRate = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayEffectBatchAsync_003Ed__101 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.fx = fx;
		obj.ids = ids;
		obj.ct = ct;
		obj.playRate = playRate;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayEffectBatchAsync_003Ed__101>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPlayOneShotAsync_003Ed__102))]
	internal UniTask PlayOneShotAsync(DiceGameDiceFx fx, long id, CancellationToken ct = default(CancellationToken))
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayOneShotAsync_003Ed__102 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.fx = fx;
		obj.id = id;
		obj.ct = ct;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayOneShotAsync_003Ed__102>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CSyncLessScoreAsync_003Ed__103))]
	internal UniTask SyncLessScoreAsync(IReadOnlyCollection<int> ids, CancellationToken ct = default(CancellationToken))
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CSyncLessScoreAsync_003Ed__103 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.ids = ids;
		obj.ct = ct;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CSyncLessScoreAsync_003Ed__103>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	internal void ClearSelectionScoreEffects()
	{
		foreach (DiceGameDiceEffectComponent effectComponent in GetEffectComponents())
		{
			effectComponent.ClearPreviewLoops();
		}
	}

	internal UniTask ClearSelectionAndSyncedEffectsAsync(CancellationToken ct)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		ct.ThrowIfCancellationRequested();
		ClearSelectionHalos();
		ClearSelectionScoreEffects();
		return SyncLessScoreAsync(Array.Empty<int>(), ct);
	}

	[AsyncStateMachine(typeof(_003CClearRoundDiceEffectsAsync_003Ed__106))]
	internal UniTask ClearRoundDiceEffectsAsync(CancellationToken ct)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CClearRoundDiceEffectsAsync_003Ed__106 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.ct = ct;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CClearRoundDiceEffectsAsync_003Ed__106>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	internal void ClearSelectionHalos()
	{
		foreach (int item in new List<int>(SelectionHaloByDice.Keys))
		{
			ReturnSelectionHalo(item);
		}
	}

	internal void ClearDiceEffects()
	{
		ClearSelectionHalos();
		foreach (DiceGameDiceEffectComponent effectComponent in GetEffectComponents())
		{
			effectComponent.Clear();
		}
	}

	[AsyncStateMachine(typeof(_003CWaitForLessScoreReadyAsync_003Ed__109))]
	internal UniTask WaitForLessScoreReadyAsync(CancellationToken ct = default(CancellationToken))
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CWaitForLessScoreReadyAsync_003Ed__109 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.ct = ct;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CWaitForLessScoreReadyAsync_003Ed__109>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	internal UniTask PlayDicePoseAsync(IReadOnlyList<long> ids, DiceGameDicePose pose, float height, float scale, float duration, bool hold, CancellationToken ct)
	{
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		if (Native == null)
		{
			throw new InvalidOperationException("Dice pose requires Native presentation.");
		}
		return RunAsync(NativeCompletion.Pose, () => Native.BeginPose(Token, ids, pose, height, scale, duration, hold), ct);
	}

	internal UniTask PrepareSelectionHaloPoolAsync(CancellationToken ct)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Expected Obj, but got Unknown
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		ct.ThrowIfCancellationRequested();
		if (SelectionHaloPreparation == null)
		{
			SelectionHaloPreparation = new UniTaskCompletionSource();
			UniTaskExtensions.Forget(PrepareSelectionHaloResourcesAsync(SelectionHaloPreparation));
		}
		return UniTaskExtensions.AttachExternalCancellation(SelectionHaloPreparation.Task, ct);
	}

	[AsyncStateMachine(typeof(_003CPrepareSelectionHaloResourcesAsync_003Ed__121))]
	private UniTask PrepareSelectionHaloResourcesAsync(UniTaskCompletionSource completion)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CPrepareSelectionHaloResourcesAsync_003Ed__121 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.completion = completion;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPrepareSelectionHaloResourcesAsync_003Ed__121>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private UniTask<UEffectModelNiagara> LoadSelectionHaloModelAsync(string key)
	{
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		UniTaskCompletionSource<UEffectModelNiagara> completion = new UniTaskCompletionSource<UEffectModelNiagara>();
		ResourceSystem.Instance.LoadAsync<UEffectModelNiagara>(UiResourceConfig.Instance.GetResourcePath(key), (Action<UEffectModelNiagara, string>)((UEffectModelNiagara? model, string _) =>
		{
			if (IsCancelled())
			{
				completion.TrySetCanceled(default(CancellationToken));
			}
			else if (model == null)
			{
				completion.TrySetException((Exception)new InvalidOperationException("Dice halo resource unavailable: " + key + "."));
			}
			else
			{
				completion.TrySetResult(model);
			}
		}), 100, "js_undefined");
		return completion.Task;
	}

	private static FLinearColor ReadSelectionHaloColor(UEffectModelNiagara model)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		FKuroCurveLinearColor val = default;
		if (!model.ColorParameters.TryGetValue(SelectionHaloColorParameter, ref val) || val.bUseCurve)
		{
			throw new InvalidOperationException("Dice halo Color must be a constant DA parameter.");
		}
		return val.Constant;
	}

	[AsyncStateMachine(typeof(_003CCreateSelectionHaloAsync_003Ed__126))]
	private UniTask<int> CreateSelectionHaloAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateSelectionHaloAsync_003Ed__126 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<int>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateSelectionHaloAsync_003Ed__126>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void DestroySelectionHaloPool()
	{
		GroundedHaloHeights.Clear();
		UniTaskCompletionSource? selectionHaloPreparation = SelectionHaloPreparation;
		if (selectionHaloPreparation != null)
		{
			selectionHaloPreparation.TrySetCanceled(default(CancellationToken));
		}
		Dictionary<int, UniTaskCompletionSource<int>> dictionary = new Dictionary<int, UniTaskCompletionSource<int>>(CreatingSelectionHalos);
		CreatingSelectionHalos.Clear();
		foreach (KeyValuePair<int, UniTaskCompletionSource<int>> item in dictionary)
		{
			item.Value.TrySetCanceled(default(CancellationToken));
			if (EffectSystem.Instance.IsValid(item.Key))
			{
				EffectSystem.Instance.StopEffectById(item.Key, "[DiceGame][SelectionHaloPool]", immediately: true);
			}
		}
		foreach (int availableSelectionHalo in AvailableSelectionHalos)
		{
			if (EffectSystem.Instance.IsValid(availableSelectionHalo))
			{
				EffectSystem.Instance.StopEffectById(availableSelectionHalo, "[DiceGame][SelectionHaloPool]", immediately: true);
			}
		}
		AvailableSelectionHalos.Clear();
	}

	internal void SetSelectionHalo(int incId, USkeletalMeshComponent mesh, DiceGameDiceSelectionStyle style)
	{
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		if (style == DiceGameDiceSelectionStyle.Normal)
		{
			ReturnSelectionHalo(incId);
		}
		else
		{
			if (!GroundedHaloHeights.TryGetValue(incId, out var value))
			{
				return;
			}
			if (SelectionHaloByDice.TryGetValue(incId, out SelectionHaloBinding value2))
			{
				bool flag = value2.Mesh != mesh;
				bool flag2 = value2.Style != style;
				value2.Mesh = mesh;
				value2.Style = style;
				if (value2.Handle != 0)
				{
					if (flag)
					{
						ApplySelectionHalo(value2, value);
					}
					else if (flag2)
					{
						SetSelectionHaloColor(value2);
					}
				}
				return;
			}
			value2 = new SelectionHaloBinding
			{
				Mesh = mesh,
				Style = style
			};
			SelectionHaloByDice.Add(incId, value2);
			if (AvailableSelectionHalos.Count > 0)
			{
				int num = NoLinq.FirstOrDefault<int>((IEnumerable<int>)AvailableSelectionHalos);
				AvailableSelectionHalos.Remove(num);
				value2.Handle = num;
				ApplySelectionHalo(value2, value);
				return;
			}
			int num2 = 0;
			foreach (SelectionHaloBinding value3 in SelectionHaloByDice.Values)
			{
				if (value3.Handle == 0)
				{
					num2++;
				}
			}
			if (num2 > CreatingSelectionHalos.Count)
			{
				UniTaskExtensions.Forget(CompleteSelectionHaloBindingAsync(incId, value2));
			}
		}
	}

	[AsyncStateMachine(typeof(_003CCompleteSelectionHaloBindingAsync_003Ed__132))]
	private UniTask CompleteSelectionHaloBindingAsync(int incId, SelectionHaloBinding binding)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CCompleteSelectionHaloBindingAsync_003Ed__132 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.incId = incId;
		obj.binding = binding;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCompleteSelectionHaloBindingAsync_003Ed__132>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void ApplySelectionHalo(SelectionHaloBinding binding, double groundedHeight)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		AActor? sureEffectActor = EffectSystem.Instance.GetSureEffectActor(binding.Handle);
		USceneComponent boardRoot = Native.GetBoardRoot(Token);
		sureEffectActor.K2_AttachToComponent(boardRoot, FName.NAME_None, (EAttachmentRule)1, (EAttachmentRule)2, (EAttachmentRule)1, false, true);
		sureEffectActor.D_SetActorScale3D(((USceneComponent)binding.Mesh).D_K2_GetComponentScale());
		PositionSelectionHalo(sureEffectActor, boardRoot, binding.Mesh, groundedHeight);
		EffectSystem.Instance.SetTimeScale(binding.Handle, DiceGameMatchModel.Instance.PlaybackSpeed);
		EffectSystem.Instance.FreezeHandle(binding.Handle, freeze: false);
		UNiagaraComponent sureNiagaraComponent = EffectSystem.Instance.GetSureNiagaraComponent(binding.Handle);
		if (!((UActorComponent)sureNiagaraComponent).IsActive() || sureNiagaraComponent.HasAnyEmittersComplete())
		{
			WarmupSelectionHaloNiagara(sureNiagaraComponent, pauseAfterWarmup: false);
		}
		else
		{
			sureNiagaraComponent.SetPaused(false, false);
		}
		SetSelectionHaloColor(binding);
		EffectSystem.Instance.SetEffectHidden(binding.Handle, bHidden: false, "[DiceGame][SelectionHaloPool]");
	}

	private void WarmupSelectionHaloNiagara(UNiagaraComponent niagara, bool pauseAfterWarmup)
	{
		niagara.SetPaused(false, false);
		if (!((UActorComponent)niagara).IsActive() || niagara.HasAnyEmittersComplete())
		{
			((UActorComponent)niagara).Activate(true);
		}
		int num = Math.Max(1, (int)Math.Ceiling(HaloWarmupSeconds / HaloWarmupTickSeconds));
		niagara.AdvanceSimulation(num, HaloWarmupTickSeconds);
		if (pauseAfterWarmup)
		{
			niagara.SetPaused(true, false);
		}
	}

	private void SetSelectionHaloColor(SelectionHaloBinding binding)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		EffectSystem instance = EffectSystem.Instance;
		int handle = binding.Handle;
		EffectParameterNiagara effectParameterNiagara = new EffectParameterNiagara();
		int num = 1;
		List<(FName, FLinearColor)> list = new List<(FName, FLinearColor)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(FName, FLinearColor)> span = CollectionsMarshal.AsSpan(list);
		int index = 0;
		span[index] = (SelectionHaloColorParameter, (binding.Style == DiceGameDiceSelectionStyle.Red) ? RedHaloColor : GreenHaloColor);
		effectParameterNiagara.UserParameterColor = list;
		instance.SetEffectParameterNiagara(handle, effectParameterNiagara);
	}

	private void CaptureGroundedHaloHeights(IReadOnlyList<long>? newDiceIds = null)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		IDiceGameNativeBoardApi native = Native;
		FTransformDouble val = native.GetBoardRoot(Token).D_K2_GetComponentToWorld();
		foreach (DiceGameDiceEntityRecord diceInfo in native.GetDiceInfos(Token))
		{
			long incId = diceInfo.IncId;
			if (!GroundedHaloHeights.ContainsKey(incId) && (newDiceIds == null || NoLinq.Contains<long>((IEnumerable<long>)newDiceIds, incId)))
			{
				USkeletalMeshComponent mesh = native.GetMesh(Token, incId);
				Dictionary<long, double> groundedHaloHeights = GroundedHaloHeights;
				FVectorDouble val2 = ((USceneComponent)mesh).D_K2_GetComponentLocation();
				groundedHaloHeights[incId] = val.InverseTransformPosition(ref val2).Z;
			}
		}
	}

	private static void PositionSelectionHalo(AActor actor, USceneComponent boardRoot, USkeletalMeshComponent mesh, double groundedHeight)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Expected Obj, but got Unknown
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		FTransformDouble val = boardRoot.D_K2_GetComponentToWorld();
		FVectorDouble val2 = ((USceneComponent)mesh).D_K2_GetComponentLocation();
		FVectorDouble val3 = val.InverseTransformPosition(ref val2);
		FVectorDouble val4 = new FVectorDouble(val3.X, val3.Y, groundedHeight + 0.25);
		FHitResult val5 = new FHitResult();
		actor.D_K2_SetActorRelativeLocation(val4, false, ref val5, true);
	}

	private void RefreshSelectionHaloPositions()
	{
		if (SelectionHaloByDice.Count == 0)
		{
			return;
		}
		USceneComponent boardRoot = Native.GetBoardRoot(Token);
		foreach (var (num2, selectionHaloBinding2) in SelectionHaloByDice)
		{
			if (selectionHaloBinding2.Handle != 0)
			{
				PositionSelectionHalo(EffectSystem.Instance.GetSureEffectActor(selectionHaloBinding2.Handle), boardRoot, selectionHaloBinding2.Mesh, GroundedHaloHeights[num2]);
			}
		}
	}

	internal void ReturnSelectionHalo(int incId)
	{
		if (!SelectionHaloByDice.Remove(incId, out SelectionHaloBinding value) || value.Handle == 0)
		{
			return;
		}
		int handle = value.Handle;
		if (EffectSystem.Instance.IsValid(handle))
		{
			AActor sureEffectActor = EffectSystem.Instance.GetSureEffectActor(handle);
			UNiagaraComponent sureNiagaraComponent = EffectSystem.Instance.GetSureNiagaraComponent(handle);
			if (sureEffectActor == null || sureNiagaraComponent == null)
			{
				EffectSystem.Instance.StopEffectById(handle, "[DiceGame][SelectionHaloPool]", immediately: true);
				return;
			}
			EffectSystem.Instance.SetEffectHidden(handle, bHidden: true, "[DiceGame][SelectionHaloPool]");
			EffectSystem.Instance.FreezeHandle(handle, freeze: true);
			sureNiagaraComponent.SetPaused(true, false);
			sureEffectActor.K2_DetachFromActor((EDetachmentRule)1, (EDetachmentRule)1, (EDetachmentRule)1);
			AvailableSelectionHalos.Add(handle);
		}
	}

	private void ResetSwipeHoverTracking()
	{
		SwipeHoveredDiceIds.Clear();
		CommittedSwipeHoverIds.Clear();
		AppliedPoseLiftIds.Clear();
		ScratchPoseTargetIds.Clear();
		ScratchStaleSwipeIds.Clear();
		CachedHoverOutlines.Clear();
		RequestedHoveredDiceId = -1L;
		LastEffectiveNativeHoveredId = -1L;
	}

	internal void SetInputEnabled(bool enabled)
	{
		InputEnabled = enabled && !IsCancelled();
		if (!InputEnabled)
		{
			ClearSwipeHoveredDice(clearCommitted: false);
		}
	}

	internal void SyncSelection(IReadOnlyList<int> ids)
	{
		SyncDiceInteraction(ids, legal: true);
	}

	internal static DiceGameDiceSelectionStyle GetSelectionStyle(DiceGameDiceDataComponent dice, IReadOnlyList<int> selected, bool legal)
	{
		if (!NoLinq.Contains<int>((IEnumerable<int>)selected, dice.IncId))
		{
			return DiceGameDiceSelectionStyle.Normal;
		}
		if (dice.SelectionStyle != DiceGameDiceSelectionStyle.Normal)
		{
			return dice.SelectionStyle;
		}
		if (!legal)
		{
			return DiceGameDiceSelectionStyle.Red;
		}
		return DiceGameDiceSelectionStyle.Green;
	}

	internal void SyncDiceInteraction(IReadOnlyList<int> selected, bool legal)
	{
		if (Native == null || !Enabled || IsCancelled())
		{
			return;
		}
		PruneCommittedSwipeHoverIds(selected);
		Native.ApplySelection(Token, selected, legal);
		foreach (DiceGameDiceEntityRecord diceInfo in Native.GetDiceInfos(Token))
		{
			if (diceInfo.IncId < int.MinValue || diceInfo.IncId > int.MaxValue)
			{
				continue;
			}
			DiceGameDiceDataComponent diceGameDiceDataComponent = DiceGameMatchModel.Instance.GetEntity((int)diceInfo.IncId)?.GetComponent<DiceGameDiceDataComponent>();
			if (diceGameDiceDataComponent == null)
			{
				continue;
			}
			DiceGameDiceSelectionStyle selectionStyle = GetSelectionStyle(diceGameDiceDataComponent, selected, legal);
			SetSelectionHalo((int)diceInfo.IncId, GetDiceMesh(diceInfo.IncId), selectionStyle);
			if (diceGameDiceDataComponent.Selectable.HasValue)
			{
				DiceGameDiceSelectionStyle style = ((diceGameDiceDataComponent.SelectionStyle == DiceGameDiceSelectionStyle.Normal) ? selectionStyle : diceGameDiceDataComponent.SelectionStyle);
				if (!Native.SetInteraction(Token, diceInfo.IncId, diceGameDiceDataComponent.Selectable.Value, style))
				{
					throw new InvalidOperationException("Explicit dice interaction was not applied.");
				}
			}
		}
		RefreshEffectiveNativeHoveredDie(selected);
		ApplyAllDesiredSwipeHoverOutlines(selected);
	}

	internal bool TryHitDice(out long id)
	{
		id = -1L;
		if (Native != null && IsInputEnabled())
		{
			return Native.TryHitDie(Token, out id);
		}
		return false;
	}

	internal bool TryHitDiceAtScreenPosition(FVector2D position, out long id)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		id = -1L;
		if (Native != null && IsInputEnabled())
		{
			return Native.TryHitDieAtScreenPosition(Token, position, out id);
		}
		return false;
	}

	internal void SetHoveredDice(long id)
	{
		RequestedHoveredDiceId = id;
		if (Native != null && Enabled && !IsCancelled())
		{
			RefreshEffectiveNativeHoveredDie();
		}
	}

	internal void AddSwipeHoveredDie(int incId)
	{
		if (Native != null && Enabled && !IsCancelled() && SwipeHoveredDiceIds.Add(incId))
		{
			RefreshEffectiveNativeHoveredDie();
			if (IsDieDesiredInSwipeHover(incId))
			{
				ApplySwipeHoverOutline(incId);
			}
		}
	}

	internal void BeginCommitSwipeHoveredDice()
	{
		if (SwipeHoveredDiceIds.Count == 0)
		{
			return;
		}
		foreach (int swipeHoveredDiceId in SwipeHoveredDiceIds)
		{
			CommittedSwipeHoverIds.Add(swipeHoveredDiceId);
		}
		SwipeHoveredDiceIds.Clear();
		RefreshEffectiveNativeHoveredDie();
		ApplyAllDesiredSwipeHoverOutlines();
	}

	internal void FinalizeCommitSwipeHoveredDice()
	{
		PruneCommittedSwipeHoverIds();
	}

	internal void ClearSwipeHoveredDice(bool clearCommitted)
	{
		ScratchStaleSwipeIds.Clear();
		foreach (int swipeHoveredDiceId in SwipeHoveredDiceIds)
		{
			ScratchStaleSwipeIds.Add(swipeHoveredDiceId);
		}
		SwipeHoveredDiceIds.Clear();
		if (clearCommitted)
		{
			foreach (int committedSwipeHoverId in CommittedSwipeHoverIds)
			{
				if (!NoLinq.Contains<int>((IEnumerable<int>)ScratchStaleSwipeIds, committedSwipeHoverId))
				{
					ScratchStaleSwipeIds.Add(committedSwipeHoverId);
				}
			}
			CommittedSwipeHoverIds.Clear();
		}
		if (ScratchStaleSwipeIds.Count == 0 || Native == null || !Enabled || IsCancelled())
		{
			return;
		}
		for (int i = 0; i < ScratchStaleSwipeIds.Count; i++)
		{
			int num = ScratchStaleSwipeIds[i];
			if (!CommittedSwipeHoverIds.Contains(num))
			{
				RestoreDieNativePresentation(num);
			}
		}
		RefreshEffectiveNativeHoveredDie();
		ApplyAllDesiredSwipeHoverOutlines();
	}

	internal void TickSwipeHoverPresentation()
	{
		PruneCommittedSwipeHoverIds();
		if (Native == null || !Enabled || IsCancelled() || OperationSource != null || !Native.ClientDriven || (AppliedPoseLiftIds.Count == 0 && SwipeHoveredDiceIds.Count == 0 && CommittedSwipeHoverIds.Count == 0))
		{
			return;
		}
		FDiceGameNativePlaybackState val = Native.CapturePlayback(Token);
		if (!val.bValid || !val.bPoseFinished || (!val.bSettled && !val.bArranged))
		{
			return;
		}
		ScratchPoseTargetIds.Clear();
		foreach (int appliedPoseLiftId in AppliedPoseLiftIds)
		{
			if (!IsDieDesiredInSwipeHover(appliedPoseLiftId))
			{
				ScratchPoseTargetIds.Add(appliedPoseLiftId);
			}
		}
		if (ScratchPoseTargetIds.Count > 0 && Native.BeginPose(Token, ScratchPoseTargetIds, DiceGameDicePose.Clear, 0f, 1f, 0.08f, hold: false) != 0L)
		{
			for (int i = 0; i < ScratchPoseTargetIds.Count; i++)
			{
				AppliedPoseLiftIds.Remove((int)ScratchPoseTargetIds[i]);
			}
			RefreshEffectiveNativeHoveredDie();
		}
		else
		{
			if (!val.bVisualsReady)
			{
				return;
			}
			ScratchPoseTargetIds.Clear();
			foreach (int swipeHoveredDiceId in SwipeHoveredDiceIds)
			{
				if (!AppliedPoseLiftIds.Contains(swipeHoveredDiceId) && IsDieDesiredInSwipeHover(swipeHoveredDiceId))
				{
					ScratchPoseTargetIds.Add(swipeHoveredDiceId);
				}
			}
			foreach (int committedSwipeHoverId in CommittedSwipeHoverIds)
			{
				long num = committedSwipeHoverId;
				if (!AppliedPoseLiftIds.Contains(committedSwipeHoverId) && !NoLinq.Contains<long>((IEnumerable<long>)ScratchPoseTargetIds, num) && IsDieDesiredInSwipeHover(committedSwipeHoverId))
				{
					ScratchPoseTargetIds.Add(num);
				}
			}
			if (ScratchPoseTargetIds.Count > 0 && Native.BeginPose(Token, ScratchPoseTargetIds, DiceGameDicePose.UpGrow, 1.7f, 1f, 0.08f, hold: true) != 0L)
			{
				for (int j = 0; j < ScratchPoseTargetIds.Count; j++)
				{
					AppliedPoseLiftIds.Add((int)ScratchPoseTargetIds[j]);
				}
				RefreshEffectiveNativeHoveredDie();
			}
		}
	}

	private bool PrepareSwipeHoverBeforeOperation()
	{
		ClearSwipeHoveredDice(clearCommitted: true);
		if (Native == null || !Native.ClientDriven)
		{
			AppliedPoseLiftIds.Clear();
			return false;
		}
		FDiceGameNativePlaybackState val = Native.CapturePlayback(Token);
		if (!val.bValid)
		{
			AppliedPoseLiftIds.Clear();
			return false;
		}
		if (AppliedPoseLiftIds.Count <= 0)
		{
			return !val.bPoseFinished;
		}
		return true;
	}

	[AsyncStateMachine(typeof(_003CFlushSwipeHoverPoseBeforeOperationAsync_003Ed__171))]
	private UniTask FlushSwipeHoverPoseBeforeOperationAsync(CancellationToken ct)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CFlushSwipeHoverPoseBeforeOperationAsync_003Ed__171 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.ct = ct;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CFlushSwipeHoverPoseBeforeOperationAsync_003Ed__171>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void PruneCommittedSwipeHoverIds(IReadOnlyList<int>? authoritativeSelected = null)
	{
		if (CommittedSwipeHoverIds.Count == 0)
		{
			return;
		}
		DiceGameMatchController instance = DiceGameMatchController.Instance;
		DiceGameMatchModel currentMatch = instance.GetCurrentMatch();
		IReadOnlyList<int> readOnlyList = authoritativeSelected ?? currentMatch?.SelectionState.Snapshot();
		ScratchStaleSwipeIds.Clear();
		foreach (int committedSwipeHoverId in CommittedSwipeHoverIds)
		{
			if (currentMatch == null || currentMatch.Fsm.DicePhase != DiceGameDicePhase.Selecting || !instance.IsDicePendingOrSelected(committedSwipeHoverId) || (readOnlyList != null && NoLinq.Contains<int>((IEnumerable<int>)readOnlyList, committedSwipeHoverId)))
			{
				ScratchStaleSwipeIds.Add(committedSwipeHoverId);
			}
		}
		if (ScratchStaleSwipeIds.Count == 0)
		{
			return;
		}
		for (int i = 0; i < ScratchStaleSwipeIds.Count; i++)
		{
			CommittedSwipeHoverIds.Remove(ScratchStaleSwipeIds[i]);
		}
		if (Native == null || !Enabled || IsCancelled() || authoritativeSelected != null)
		{
			return;
		}
		for (int j = 0; j < ScratchStaleSwipeIds.Count; j++)
		{
			int num = ScratchStaleSwipeIds[j];
			if (!SwipeHoveredDiceIds.Contains(num))
			{
				RestoreDieNativePresentation(num);
			}
		}
		RefreshEffectiveNativeHoveredDie();
		ApplyAllDesiredSwipeHoverOutlines();
	}

	private bool IsDieDesiredInSwipeHover(int incId, IReadOnlyList<int>? authoritativeSelected = null)
	{
		if (Native == null || !Enabled || IsCancelled())
		{
			return false;
		}
		if (!SwipeHoveredDiceIds.Contains(incId) && !CommittedSwipeHoverIds.Contains(incId))
		{
			return false;
		}
		DiceGameMatchModel currentMatch = DiceGameMatchController.Instance.GetCurrentMatch();
		if (currentMatch == null || currentMatch.Fsm.DicePhase != DiceGameDicePhase.Selecting)
		{
			return false;
		}
		DiceGameDiceDataComponent diceGameDiceDataComponent = currentMatch.GetEntity(incId)?.GetComponent<DiceGameDiceDataComponent>();
		if (diceGameDiceDataComponent == null || diceGameDiceDataComponent.State != DiceGameDiceState.OnTable || diceGameDiceDataComponent.SelectionStyle != DiceGameDiceSelectionStyle.Normal)
		{
			return false;
		}
		return !NoLinq.Contains<int>((IEnumerable<int>)(authoritativeSelected ?? currentMatch.SelectionState.Snapshot()), incId);
	}

	private long ComputeEffectiveNativeHoveredId()
	{
		long requestedHoveredDiceId = RequestedHoveredDiceId;
		if (requestedHoveredDiceId >= int.MinValue && requestedHoveredDiceId <= int.MaxValue)
		{
			int item = (int)requestedHoveredDiceId;
			if (SwipeHoveredDiceIds.Contains(item) || CommittedSwipeHoverIds.Contains(item) || AppliedPoseLiftIds.Contains(item))
			{
				return -1L;
			}
		}
		return requestedHoveredDiceId;
	}

	private void RefreshEffectiveNativeHoveredDie(IReadOnlyList<int>? authoritativeSelected = null)
	{
		if (Native == null || !Enabled || IsCancelled())
		{
			return;
		}
		long lastEffectiveNativeHoveredId = LastEffectiveNativeHoveredId;
		long num = ComputeEffectiveNativeHoveredId();
		if (lastEffectiveNativeHoveredId == num)
		{
			return;
		}
		LastEffectiveNativeHoveredId = num;
		Native.SetHoveredDie(Token, num);
		if (lastEffectiveNativeHoveredId >= int.MinValue && lastEffectiveNativeHoveredId <= int.MaxValue)
		{
			int incId = (int)lastEffectiveNativeHoveredId;
			if (IsDieDesiredInSwipeHover(incId, authoritativeSelected))
			{
				ApplySwipeHoverOutline(incId);
			}
		}
	}

	private void ApplyAllDesiredSwipeHoverOutlines(IReadOnlyList<int>? authoritativeSelected = null)
	{
		foreach (int swipeHoveredDiceId in SwipeHoveredDiceIds)
		{
			if (IsDieDesiredInSwipeHover(swipeHoveredDiceId, authoritativeSelected))
			{
				ApplySwipeHoverOutline(swipeHoveredDiceId);
			}
		}
		foreach (int committedSwipeHoverId in CommittedSwipeHoverIds)
		{
			if (!SwipeHoveredDiceIds.Contains(committedSwipeHoverId) && IsDieDesiredInSwipeHover(committedSwipeHoverId, authoritativeSelected))
			{
				ApplySwipeHoverOutline(committedSwipeHoverId);
			}
		}
	}

	private void ApplySwipeHoverOutline(int incId)
	{
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		USkeletalMeshComponent diceMesh = GetDiceMesh(incId);
		if (diceMesh == null || !((UnrealObject)diceMesh).IsValid())
		{
			return;
		}
		CachedDieHoverOutline orCreateHoverOutline = GetOrCreateHoverOutline(incId, diceMesh);
		if (orCreateHoverOutline == null || orCreateHoverOutline.Slots.Length == 0)
		{
			return;
		}
		int numMaterials = ((UPrimitiveComponent)diceMesh).GetNumMaterials();
		for (int i = 0; i < orCreateHoverOutline.Slots.Length; i++)
		{
			DieHoverOutlineSlot dieHoverOutlineSlot = orCreateHoverOutline.Slots[i];
			if (dieHoverOutlineSlot.SlotIndex < 0 || dieHoverOutlineSlot.SlotIndex >= numMaterials)
			{
				continue;
			}
			UMaterialInterface material = ((UPrimitiveComponent)diceMesh).GetMaterial(dieHoverOutlineSlot.SlotIndex);
			UMaterialInstanceDynamic val = (UMaterialInstanceDynamic)(object)((material is UMaterialInstanceDynamic) ? material : null);
			if (val != null && ((UnrealObject)val).IsValid())
			{
				val.SetScalarParameterValue(DiceBoardOutlineWidthName, dieHoverOutlineSlot.Width);
				val.SetVectorParameterValue(DiceBoardOutlineColorName, dieHoverOutlineSlot.Color);
				if (dieHoverOutlineSlot.HasColorTint)
				{
					val.SetVectorParameterValue(DiceBoardOutlineColorTintName, dieHoverOutlineSlot.ColorTint);
				}
			}
		}
	}

	private CachedDieHoverOutline? GetOrCreateHoverOutline(int incId, USkeletalMeshComponent mesh)
	{
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0160: Unknown result type (might be due to invalid IL or missing references)
		//IL_0178: Unknown result type (might be due to invalid IL or missing references)
		//IL_017d: Unknown result type (might be due to invalid IL or missing references)
		//IL_018a: Unknown result type (might be due to invalid IL or missing references)
		//IL_018f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
		if (CachedHoverOutlines.TryGetValue(incId, out CachedDieHoverOutline value) && value.Mesh == mesh)
		{
			return value;
		}
		if (Native == null || !Enabled || IsCancelled())
		{
			return null;
		}
		int numMaterials = ((UPrimitiveComponent)mesh).GetNumMaterials();
		if (numMaterials <= 0)
		{
			return null;
		}
		Native.SetHoveredDie(Token, incId);
		float[] array = new float[numMaterials];
		FLinearColor[] array2 = new FLinearColor[numMaterials];
		FLinearColor[] array3 = new FLinearColor[numMaterials];
		UMaterialInstanceDynamic[] array4 = new UMaterialInstanceDynamic[numMaterials];
		for (int i = 0; i < numMaterials; i++)
		{
			UMaterialInterface material = ((UPrimitiveComponent)mesh).GetMaterial(i);
			UMaterialInstanceDynamic val = (UMaterialInstanceDynamic)(object)((material is UMaterialInstanceDynamic) ? material : null);
			if (val != null && ((UnrealObject)val).IsValid())
			{
				array4[i] = val;
				array[i] = val.K2_GetScalarParameterValue(DiceBoardOutlineWidthName);
				array2[i] = val.K2_GetVectorParameterValue(DiceBoardOutlineColorName);
				array3[i] = val.K2_GetVectorParameterValue(DiceBoardOutlineColorTintName);
			}
		}
		long num = ComputeEffectiveNativeHoveredId();
		if (num == incId)
		{
			num = -1L;
		}
		Native.SetHoveredDie(Token, num);
		LastEffectiveNativeHoveredId = num;
		List<DieHoverOutlineSlot> list = new List<DieHoverOutlineSlot>(2);
		for (int j = 0; j < numMaterials; j++)
		{
			UMaterialInstanceDynamic val2 = array4[j];
			if (val2 != null && ((UnrealObject)val2).IsValid())
			{
				float num2 = val2.K2_GetScalarParameterValue(DiceBoardOutlineWidthName);
				FLinearColor val3 = val2.K2_GetVectorParameterValue(DiceBoardOutlineColorName);
				FLinearColor val4 = val2.K2_GetVectorParameterValue(DiceBoardOutlineColorTintName);
				bool flag = MathF.Abs(array[j] - num2) > 0.0001f;
				bool flag2 = array2[j] != val3;
				bool flag3 = array3[j] != val4;
				if (flag | flag2 | flag3)
				{
					list.Add(new DieHoverOutlineSlot(j, array[j], array2[j], flag3, array3[j]));
				}
			}
		}
		CachedDieHoverOutline cachedDieHoverOutline = new CachedDieHoverOutline(mesh, list.ToArray());
		CachedHoverOutlines[incId] = cachedDieHoverOutline;
		return cachedDieHoverOutline;
	}

	private void RestoreDieNativePresentation(int incId)
	{
		if (Native != null && Enabled && !IsCancelled())
		{
			DiceGameMatchModel instance = DiceGameMatchModel.Instance;
			DiceGameDiceDataComponent diceGameDiceDataComponent = instance.GetEntity(incId)?.GetComponent<DiceGameDiceDataComponent>();
			if (diceGameDiceDataComponent != null)
			{
				IReadOnlyList<int> selected = instance.SelectionState.Snapshot();
				DiceGameDiceSelectionStyle selectionStyle = GetSelectionStyle(diceGameDiceDataComponent, selected, instance.PreviewConfirmed);
				DiceGameDiceSelectionStyle style = ((diceGameDiceDataComponent.SelectionStyle == DiceGameDiceSelectionStyle.Normal) ? selectionStyle : diceGameDiceDataComponent.SelectionStyle);
				Native.SetInteraction(Token, incId, diceGameDiceDataComponent.Selectable == true, style);
			}
		}
	}

	internal bool GetDieScreenPosition(long id, out FVector2D position)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		position = default;
		if (Native != null && Enabled && !IsCancelled())
		{
			return Native.TryGetScreenPosition(Token, id, out position);
		}
		return false;
	}

	internal USkeletalMeshComponent? GetDiceMesh(long id)
	{
		if (Native == null || !Enabled || IsCancelled())
		{
			return null;
		}
		return Native.GetMesh(Token, id);
	}

	internal int GetActiveDiceCount(bool self)
	{
		if (Native == null || !Enabled || IsCancelled())
		{
			return 0;
		}
		return Native.GetActiveDiceCount(Token, self);
	}

	internal bool TryGetDieWorldLocation(long id, out FVectorDouble location)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		location = default;
		USkeletalMeshComponent diceMesh = GetDiceMesh(id);
		if (diceMesh == null || !((UnrealObject)diceMesh).IsValid())
		{
			return false;
		}
		location = ((USceneComponent)diceMesh).D_K2_GetComponentLocation();
		return true;
	}

	internal static bool ValidateRollDiceCount(IReadOnlyList<DiceGameDiceEntityRecord> records, bool player1)
	{
		return CountSide(records, player1) <= 8;
	}

	internal static int CountSide(IReadOnlyList<DiceGameDiceEntityRecord> records, bool player1)
	{
		int num = 0;
		for (int i = 0; i < records.Count; i++)
		{
			if (records[i].IsPlayer1 == player1)
			{
				num++;
			}
		}
		return num;
	}

	static DiceGameBoardPresentation()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
	}
}
