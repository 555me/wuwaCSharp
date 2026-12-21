using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Aki.Protocol;
using CSharpScript.Game.Effect;
using CSharpScript.Game.Module.ActivityGamePlay.ActivityGameplayEntity.Component;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Sharphereal.UniTaskExtensions.Threading.Tasks;
using UnrealEngine;

public sealed class DiceGameDiceEffectComponent : ActivityGameplayComponentBase<DiceGameEntityCreateData>
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass17_0
	{
		public DiceGameDiceEffectComponent _003C_003E4__this;

		public int lifetime;

		internal void _003CPrepareAsync_003Eb__0(int ready)
		{
			_003C_003E4__this.ReadyHandles.Add(ready);
		}

		internal void _003CPrepareAsync_003Eb__1(int finished)
		{
			if (lifetime == _003C_003E4__this.Lifetime)
			{
				_003C_003E4__this.OneShotHandles.Remove(finished);
			}
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CAddActionLoopAsync_003Ed__24 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<(int PreparedHandle, bool AddedOwner, bool SpawnedVisibleNew)> _003C_003Et__builder;

		public CancellationToken ct;

		public DiceGameDiceEffectComponent _003C_003E4__this;

		public DiceGameDiceFx fx;

		public DiceGameDiceShowClearType clearType;

		public float playRate;

		public bool prepareBatch;

		private int _003Clifetime_003E5__2;

		private bool _003CaddedOwner_003E5__3;

		private Awaiter<(int PreparedHandle, bool SpawnedVisibleNew)> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_0106: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameDiceEffectComponent diceGameDiceEffectComponent = _003C_003E4__this;
			(int, bool, bool) result2;
			try
			{
				if (num != 0)
				{
					ct.ThrowIfCancellationRequested();
					_003Clifetime_003E5__2 = diceGameDiceEffectComponent.Lifetime;
					_003CaddedOwner_003E5__3 = diceGameDiceEffectComponent.ActionLoops.Add((fx, clearType));
				}
				try
				{
					Awaiter<(int, bool)> val;
					if (num != 0)
					{
						val = diceGameDiceEffectComponent.EnsureLoopReadyAsync(fx, ct, playRate, prepareBatch).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<(int, bool)>, _003CAddActionLoopAsync_003Ed__24>(ref val, ref this);
							return;
						}
					}
					else
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
					}
					(int, bool) result = val.GetResult();
					int item = result.Item1;
					bool item2 = result.Item2;
					result2 = (item, _003CaddedOwner_003E5__3, item2);
				}
				catch
				{
					if (_003CaddedOwner_003E5__3 && _003Clifetime_003E5__2 == diceGameDiceEffectComponent.Lifetime)
					{
						diceGameDiceEffectComponent.RemoveActionLoop(fx, clearType);
					}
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
			_003C_003Et__builder.SetResult(result2);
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
	private struct _003CEnsureLoopReadyAsync_003Ed__33 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<(int PreparedHandle, bool SpawnedVisibleNew)> _003C_003Et__builder;

		public CancellationToken ct;

		public DiceGameDiceEffectComponent _003C_003E4__this;

		public DiceGameDiceFx fx;

		public float playRate;

		public bool prepareBatch;

		private int _003Clifetime_003E5__2;

		private int _003Chandle_003E5__3;

		private bool _003CdiceHidden_003E5__4;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0267: Unknown result type (might be due to invalid IL or missing references)
			//IL_026c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0274: Unknown result type (might be due to invalid IL or missing references)
			//IL_0229: Unknown result type (might be due to invalid IL or missing references)
			//IL_022e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0232: Unknown result type (might be due to invalid IL or missing references)
			//IL_0237: Unknown result type (might be due to invalid IL or missing references)
			//IL_024c: Unknown result type (might be due to invalid IL or missing references)
			//IL_024e: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameDiceEffectComponent CS_0024_003C_003E8__locals16 = _003C_003E4__this;
			(int, bool) result;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00e5;
				}
				UniTask val2;
				if (num != 1)
				{
					ct.ThrowIfCancellationRequested();
					if (CS_0024_003C_003E8__locals16.Ended)
					{
						throw new OperationCanceledException();
					}
					_003Clifetime_003E5__2 = CS_0024_003C_003E8__locals16.Lifetime;
					CS_0024_003C_003E8__locals16.BoundMesh = CS_0024_003C_003E8__locals16.View?.GetMesh();
					if (CS_0024_003C_003E8__locals16.LoopHandles.TryGetValue(fx, out var value) && EffectSystem.Instance.IsValid(value))
					{
						val2 = CS_0024_003C_003E8__locals16.WaitReadyAsync(value, _003Clifetime_003E5__2, ct);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CEnsureLoopReadyAsync_003Ed__33>(ref val, ref this);
							return;
						}
						goto IL_00e5;
					}
					CS_0024_003C_003E8__locals16.StopLoopHandle(fx);
					DiceGameDiceFx diceGameDiceFx = fx;
					Action<int> preparedReady = (int ready) =>
					{
						CS_0024_003C_003E8__locals16.ReadyHandles.Add(ready);
					};
					float? num2 = playRate;
					bool prepareLoop = prepareBatch;
					_003Chandle_003E5__3 = CS_0024_003C_003E8__locals16.Spawn(diceGameDiceFx, preparedReady, num2, null, prepareLoop);
					if (_003Chandle_003E5__3 == 0)
					{
						throw new InvalidOperationException($"Dice loop failed: {fx}.");
					}
					_003CdiceHidden_003E5__4 = CS_0024_003C_003E8__locals16.IsDiceHidden();
					EffectSystem.Instance.SetTimeScale(_003Chandle_003E5__3, prepareBatch ? 0f : playRate);
					EffectSystem.Instance.SetEffectHidden(_003Chandle_003E5__3, prepareBatch | _003CdiceHidden_003E5__4, "[DiceGameDiceEffectComponent]");
					CS_0024_003C_003E8__locals16.LoopHandles[fx] = _003Chandle_003E5__3;
					if (prepareBatch)
					{
						CS_0024_003C_003E8__locals16.PreparedPlaybackRates[_003Chandle_003E5__3] = playRate;
					}
				}
				try
				{
					if (num != 1)
					{
						val2 = CS_0024_003C_003E8__locals16.WaitReadyAsync(_003Chandle_003E5__3, _003Clifetime_003E5__2, ct);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CEnsureLoopReadyAsync_003Ed__33>(ref val, ref this);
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
					bool item = !prepareBatch && !_003CdiceHidden_003E5__4;
					result = (prepareBatch ? _003Chandle_003E5__3 : 0, item);
				}
				catch
				{
					if (_003Clifetime_003E5__2 == CS_0024_003C_003E8__locals16.Lifetime && CS_0024_003C_003E8__locals16.LoopHandles.TryGetValue(fx, out var value2) && value2 == _003Chandle_003E5__3)
					{
						CS_0024_003C_003E8__locals16.StopLoopHandle(fx);
					}
					throw;
				}
				goto end_IL_000e;
				IL_00e5:
				val.GetResult();
				result = (0, false);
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
	private struct _003CPlayActionLoopAsync_003Ed__22 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public DiceGameDiceEffectComponent _003C_003E4__this;

		public DiceGameDiceFx fx;

		public DiceGameDiceShowClearType clearType;

		public CancellationToken ct;

		private Awaiter<(int PreparedHandle, bool AddedOwner, bool SpawnedVisibleNew)> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameDiceEffectComponent diceGameDiceEffectComponent = _003C_003E4__this;
			bool item;
			try
			{
				Awaiter<(int, bool, bool)> val;
				if (num != 0)
				{
					val = diceGameDiceEffectComponent.AddActionLoopAsync(fx, clearType, ct, DiceGameMatchModel.Instance.PlaybackSpeed, prepareBatch: false).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<(int, bool, bool)>, _003CPlayActionLoopAsync_003Ed__22>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				item = val.GetResult().Item3;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(item);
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
	private struct _003CPlayOneShotAsync_003Ed__20 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DiceGameDiceEffectComponent _003C_003E4__this;

		public DiceGameDiceFx fx;

		public CancellationToken cancellationToken;

		public float? playRate;

		private Awaiter<int> _003C_003Eu__1;

		private Awaiter _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00de: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameDiceEffectComponent diceGameDiceEffectComponent = _003C_003E4__this;
			try
			{
				Awaiter val;
				Awaiter<int> val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_00fa;
					}
					val2 = diceGameDiceEffectComponent.PrepareAsync(fx, cancellationToken, playRate).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<int>, _003CPlayOneShotAsync_003Ed__20>(ref val2, ref this);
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
				diceGameDiceEffectComponent.StartPrepared(result);
				UniTask val3 = diceGameDiceEffectComponent.WaitFinishedAsync(result, cancellationToken);
				val = val3.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__2 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayOneShotAsync_003Ed__20>(ref val, ref this);
					return;
				}
				goto IL_00fa;
				IL_00fa:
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
	private struct _003CPrepareActionLoopAsync_003Ed__23 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<(int PreparedHandle, bool AddedOwner)> _003C_003Et__builder;

		public DiceGameDiceEffectComponent _003C_003E4__this;

		public DiceGameDiceFx fx;

		public DiceGameDiceShowClearType clearType;

		public CancellationToken ct;

		public float playRate;

		private Awaiter<(int PreparedHandle, bool AddedOwner, bool SpawnedVisibleNew)> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameDiceEffectComponent diceGameDiceEffectComponent = _003C_003E4__this;
			(int, bool) result2;
			try
			{
				Awaiter<(int, bool, bool)> val;
				if (num != 0)
				{
					val = diceGameDiceEffectComponent.AddActionLoopAsync(fx, clearType, ct, playRate, prepareBatch: true).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<(int, bool, bool)>, _003CPrepareActionLoopAsync_003Ed__23>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				(int, bool, bool) result = val.GetResult();
				int item = result.Item1;
				bool item2 = result.Item2;
				result2 = (item, item2);
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result2);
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
	private struct _003CPrepareAsync_003Ed__17 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<int> _003C_003Et__builder;

		public DiceGameDiceEffectComponent _003C_003E4__this;

		public CancellationToken cancellationToken;

		public float? playRate;

		public DiceGameDiceFx fx;

		public Nullable copyStartPosition;

		private int _003Chandle_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0174: Unknown result type (might be due to invalid IL or missing references)
			//IL_0179: Unknown result type (might be due to invalid IL or missing references)
			//IL_0181: Unknown result type (might be due to invalid IL or missing references)
			//IL_0139: Unknown result type (might be due to invalid IL or missing references)
			//IL_013e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0142: Unknown result type (might be due to invalid IL or missing references)
			//IL_0147: Unknown result type (might be due to invalid IL or missing references)
			//IL_015c: Unknown result type (might be due to invalid IL or missing references)
			//IL_015e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameDiceEffectComponent diceGameDiceEffectComponent = _003C_003E4__this;
			int result;
			try
			{
				_003C_003Ec__DisplayClass17_0 obj = default;
				if (num != 0)
				{
					obj = new _003C_003Ec__DisplayClass17_0();
					obj._003C_003E4__this = _003C_003E4__this;
					cancellationToken.ThrowIfCancellationRequested();
					if (diceGameDiceEffectComponent.Ended)
					{
						throw new OperationCanceledException();
					}
					obj.lifetime = diceGameDiceEffectComponent.Lifetime;
					float value = playRate ?? DiceGameMatchModel.Instance.PlaybackSpeed;
					_003Chandle_003E5__2 = diceGameDiceEffectComponent.Spawn(fx, obj._003CPrepareAsync_003Eb__0, value, copyStartPosition);
					if (_003Chandle_003E5__2 == 0)
					{
						throw new InvalidOperationException($"Dice effect failed to spawn: {fx}.");
					}
					diceGameDiceEffectComponent.PreparedPlaybackRates[_003Chandle_003E5__2] = value;
					diceGameDiceEffectComponent.OneShotHandles.Add(_003Chandle_003E5__2);
					EffectSystem.Instance.AddFinishCallback(_003Chandle_003E5__2, obj._003CPrepareAsync_003Eb__1);
				}
				try
				{
					Awaiter val2;
					if (num != 0)
					{
						UniTask val = diceGameDiceEffectComponent.WaitReadyAsync(_003Chandle_003E5__2, obj.lifetime, cancellationToken);
						val2 = val.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPrepareAsync_003Ed__17>(ref val2, ref this);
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
					result = _003Chandle_003E5__2;
				}
				catch
				{
					diceGameDiceEffectComponent.Release(_003Chandle_003E5__2);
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
	private struct _003CRebindLoopsAsync_003Ed__32 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DiceGameDiceEffectComponent _003C_003E4__this;

		public CancellationToken ct;

		private float _003Crate_003E5__2;

		private List<DiceGameDiceFx>.Enumerator _003C_003E7__wrap2;

		private Awaiter<(int PreparedHandle, bool SpawnedVisibleNew)> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_011d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0122: Unknown result type (might be due to invalid IL or missing references)
			//IL_012a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00df: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_0102: Unknown result type (might be due to invalid IL or missing references)
			//IL_0104: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameDiceEffectComponent diceGameDiceEffectComponent = _003C_003E4__this;
			try
			{
				if (num == 0)
				{
					goto IL_00bd;
				}
				if (diceGameDiceEffectComponent.LoopHandles.Count != 0 && diceGameDiceEffectComponent.BoundMesh != diceGameDiceEffectComponent.View?.GetMesh())
				{
					List<DiceGameDiceFx> list = new List<DiceGameDiceFx>(diceGameDiceEffectComponent.LoopHandles.Keys);
					List<DiceGameDiceFx>.Enumerator enumerator = list.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							DiceGameDiceFx current = enumerator.Current;
							diceGameDiceEffectComponent.StopLoopHandle(current);
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						}
					}
					diceGameDiceEffectComponent.BoundMesh = diceGameDiceEffectComponent.View?.GetMesh();
					_003Crate_003E5__2 = DiceGameMatchModel.Instance.PlaybackSpeed;
					_003C_003E7__wrap2 = list.GetEnumerator();
					goto IL_00bd;
				}
				goto end_IL_000e;
				IL_00bd:
				try
				{
					if (num != 0)
					{
						goto IL_0141;
					}
					Awaiter<(int, bool)> val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0139;
					IL_0139:
					val.GetResult();
					goto IL_0141;
					IL_0141:
					if (_003C_003E7__wrap2.MoveNext())
					{
						DiceGameDiceFx current2 = _003C_003E7__wrap2.Current;
						val = diceGameDiceEffectComponent.EnsureLoopReadyAsync(current2, ct, _003Crate_003E5__2).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<(int, bool)>, _003CRebindLoopsAsync_003Ed__32>(ref val, ref this);
							return;
						}
						goto IL_0139;
					}
				}
				finally
				{
					if (num < 0)
					{
						((IDisposable)_003C_003E7__wrap2/*cast due to constrained. prefix*/).Dispose();
					}
				}
				_003C_003E7__wrap2 = default;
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
	private struct _003CSetLoopOwnerAsync_003Ed__29 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public CancellationToken ct;

		public bool enabled;

		public HashSet<DiceGameDiceFx> owners;

		public DiceGameDiceFx fx;

		public DiceGameDiceEffectComponent _003C_003E4__this;

		private int _003Clifetime_003E5__2;

		private bool _003CaddedOwner_003E5__3;

		private Awaiter<(int PreparedHandle, bool SpawnedVisibleNew)> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameDiceEffectComponent diceGameDiceEffectComponent = _003C_003E4__this;
			bool result;
			try
			{
				if (num == 0)
				{
					goto IL_006d;
				}
				ct.ThrowIfCancellationRequested();
				if (enabled)
				{
					_003Clifetime_003E5__2 = diceGameDiceEffectComponent.Lifetime;
					_003CaddedOwner_003E5__3 = owners.Add(fx);
					goto IL_006d;
				}
				owners.Remove(fx);
				diceGameDiceEffectComponent.StopUnownedLoop(fx);
				result = false;
				goto end_IL_000e;
				IL_006d:
				try
				{
					Awaiter<(int, bool)> val;
					if (num != 0)
					{
						val = diceGameDiceEffectComponent.EnsureLoopReadyAsync(fx, ct, DiceGameMatchModel.Instance.PlaybackSpeed).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<(int, bool)>, _003CSetLoopOwnerAsync_003Ed__29>(ref val, ref this);
							return;
						}
					}
					else
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
					}
					result = val.GetResult().Item2;
				}
				catch
				{
					if (_003CaddedOwner_003E5__3 && _003Clifetime_003E5__2 == diceGameDiceEffectComponent.Lifetime)
					{
						owners.Remove(fx);
						diceGameDiceEffectComponent.StopUnownedLoop(fx);
					}
					throw;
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
	private struct _003CWaitFinishedAsync_003Ed__19 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DiceGameDiceEffectComponent _003C_003E4__this;

		public CancellationToken cancellationToken;

		public int handle;

		private int _003Clifetime_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00be: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameDiceEffectComponent diceGameDiceEffectComponent = _003C_003E4__this;
			try
			{
				if (num != 0)
				{
					_003Clifetime_003E5__2 = diceGameDiceEffectComponent.Lifetime;
				}
				try
				{
					if (num != 0)
					{
						goto IL_00fa;
					}
					Awaiter val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00f3;
					IL_00f3:
					val.GetResult();
					goto IL_00fa;
					IL_00fa:
					if (diceGameDiceEffectComponent.OneShotHandles.Contains(handle))
					{
						cancellationToken.ThrowIfCancellationRequested();
						if (_003Clifetime_003E5__2 != diceGameDiceEffectComponent.Lifetime)
						{
							throw new OperationCanceledException();
						}
						if (diceGameDiceEffectComponent.FailedHandles.Contains(handle))
						{
							throw new InvalidOperationException("Dice effect resource failed.");
						}
						if (!EffectSystem.Instance.IsValid(handle))
						{
							throw new InvalidOperationException("Dice effect disappeared without a completion event.");
						}
						UniTask val2 = UniTaskExtensions.AttachExternalCancellation(UniTaskEx.Delay(16, true, (PlayerLoopTiming)0, default(CancellationToken), false), cancellationToken);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CWaitFinishedAsync_003Ed__19>(ref val, ref this);
							return;
						}
						goto IL_00f3;
					}
					cancellationToken.ThrowIfCancellationRequested();
					if (_003Clifetime_003E5__2 != diceGameDiceEffectComponent.Lifetime)
					{
						throw new OperationCanceledException();
					}
					if (diceGameDiceEffectComponent.FailedHandles.Contains(handle))
					{
						throw new InvalidOperationException("Dice effect failed during playback.");
					}
				}
				finally
				{
					if (num < 0)
					{
						diceGameDiceEffectComponent.Release(handle);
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
	private struct _003CWaitLoopsReadyAsync_003Ed__36 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DiceGameDiceEffectComponent _003C_003E4__this;

		public CancellationToken cancellationToken;

		private int _003Clifetime_003E5__2;

		private List<int>.Enumerator _003C_003E7__wrap2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameDiceEffectComponent diceGameDiceEffectComponent = _003C_003E4__this;
			try
			{
				if (num != 0)
				{
					_003Clifetime_003E5__2 = diceGameDiceEffectComponent.Lifetime;
					List<int> list = new List<int>(diceGameDiceEffectComponent.LoopHandles.Values);
					_003C_003E7__wrap2 = list.GetEnumerator();
				}
				try
				{
					if (num != 0)
					{
						goto IL_00bb;
					}
					Awaiter val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00b4;
					IL_00b4:
					val.GetResult();
					goto IL_00bb;
					IL_00bb:
					if (_003C_003E7__wrap2.MoveNext())
					{
						int current = _003C_003E7__wrap2.Current;
						UniTask val2 = diceGameDiceEffectComponent.WaitReadyAsync(current, _003Clifetime_003E5__2, cancellationToken);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CWaitLoopsReadyAsync_003Ed__36>(ref val, ref this);
							return;
						}
						goto IL_00b4;
					}
				}
				finally
				{
					if (num < 0)
					{
						((IDisposable)_003C_003E7__wrap2/*cast due to constrained. prefix*/).Dispose();
					}
				}
				_003C_003E7__wrap2 = default;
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
	private struct _003CWaitReadyAsync_003Ed__37 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CancellationToken cancellationToken;

		public int lifetime;

		public DiceGameDiceEffectComponent _003C_003E4__this;

		public int handle;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameDiceEffectComponent diceGameDiceEffectComponent = _003C_003E4__this;
			try
			{
				if (num != 0)
				{
					goto IL_0014;
				}
				Awaiter val = _003C_003Eu__1;
				_003C_003Eu__1 = default;
				num = (_003C_003E1__state = -1);
				goto IL_00e8;
				IL_00e8:
				val.GetResult();
				goto IL_0014;
				IL_0014:
				cancellationToken.ThrowIfCancellationRequested();
				if (lifetime != diceGameDiceEffectComponent.Lifetime)
				{
					throw new OperationCanceledException();
				}
				if (diceGameDiceEffectComponent.FailedHandles.Contains(handle) || !EffectSystem.Instance.IsValid(handle))
				{
					throw new InvalidOperationException("Dice effect resource is unavailable.");
				}
				if (!diceGameDiceEffectComponent.ReadyHandles.Contains(handle))
				{
					UniTask val2 = UniTaskExtensions.AttachExternalCancellation(UniTaskEx.Delay(16, true, (PlayerLoopTiming)0, default(CancellationToken), false), cancellationToken);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CWaitReadyAsync_003Ed__37>(ref val, ref this);
						return;
					}
					goto IL_00e8;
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

	private const string Reason = "[DiceGameDiceEffectComponent]";

	private readonly Dictionary<DiceGameDiceFx, int> LoopHandles = new Dictionary<DiceGameDiceFx, int>();

	private readonly HashSet<(DiceGameDiceFx Fx, DiceGameDiceShowClearType ClearType)> ActionLoops = new HashSet<(DiceGameDiceFx, DiceGameDiceShowClearType)>();

	private readonly HashSet<DiceGameDiceFx> SyncedLoops = new HashSet<DiceGameDiceFx>();

	private readonly HashSet<DiceGameDiceFx> PreviewLoops = new HashSet<DiceGameDiceFx>();

	private readonly HashSet<int> OneShotHandles = new HashSet<int>();

	private readonly HashSet<int> ReadyHandles = new HashSet<int>();

	private readonly Dictionary<int, float> PreparedPlaybackRates = new Dictionary<int, float>();

	private readonly HashSet<int> FailedHandles = new HashSet<int>();

	private DiceGameDiceViewComponent? View;

	private int Lifetime;

	private bool Ended = true;

	private USkeletalMeshComponent? BoundMesh;

	public override Type[] Dependencies => new Type[1] { typeof(DiceGameDiceViewComponent) };

	protected override void OnInit()
	{
		View = OwnerEntity.CheckGetComponent<DiceGameDiceViewComponent>();
		Ended = false;
	}

	private long GetIncId()
	{
		return OwnerEntity.CheckGetComponent<DiceGameDiceDataComponent>().IncId;
	}

	[AsyncStateMachine(typeof(_003CPrepareAsync_003Ed__17))]
	internal UniTask<int> PrepareAsync(DiceGameDiceFx fx, CancellationToken cancellationToken, float? playRate = null, Nullable copyStartPosition = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		_003CPrepareAsync_003Ed__17 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<int>.Create();
		obj._003C_003E4__this = this;
		obj.fx = fx;
		obj.cancellationToken = cancellationToken;
		obj.playRate = playRate;
		obj.copyStartPosition = copyStartPosition;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPrepareAsync_003Ed__17>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	internal void StartPrepared(int handle)
	{
		if (!ReadyHandles.Contains(handle) || !EffectSystem.Instance.IsValid(handle))
		{
			throw new InvalidOperationException("Prepared dice effect is no longer available.");
		}
		EffectSystem.Instance.SetTimeScale(handle, PreparedPlaybackRates[handle]);
		bool bHidden = LoopHandles.ContainsValue(handle) && IsDiceHidden();
		EffectSystem.Instance.SetEffectHidden(handle, bHidden, "[DiceGameDiceEffectComponent]");
	}

	[AsyncStateMachine(typeof(_003CWaitFinishedAsync_003Ed__19))]
	internal UniTask WaitFinishedAsync(int handle, CancellationToken cancellationToken)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CWaitFinishedAsync_003Ed__19 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.handle = handle;
		obj.cancellationToken = cancellationToken;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CWaitFinishedAsync_003Ed__19>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPlayOneShotAsync_003Ed__20))]
	internal UniTask PlayOneShotAsync(DiceGameDiceFx fx, CancellationToken cancellationToken, float? playRate = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayOneShotAsync_003Ed__20 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.fx = fx;
		obj.cancellationToken = cancellationToken;
		obj.playRate = playRate;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayOneShotAsync_003Ed__20>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	internal bool PlayOneShot(DiceGameDiceFx fx)
	{
		int lifetime = Lifetime;
		int num = Spawn(fx);
		if (num == 0)
		{
			return false;
		}
		OneShotHandles.Add(num);
		EffectSystem.Instance.AddFinishCallback(num, (int finished) =>
		{
			if (lifetime == Lifetime)
			{
				OneShotHandles.Remove(finished);
			}
		});
		return true;
	}

	[AsyncStateMachine(typeof(_003CPlayActionLoopAsync_003Ed__22))]
	internal UniTask<bool> PlayActionLoopAsync(DiceGameDiceFx fx, DiceGameDiceShowClearType clearType, CancellationToken ct)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayActionLoopAsync_003Ed__22 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.fx = fx;
		obj.clearType = clearType;
		obj.ct = ct;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayActionLoopAsync_003Ed__22>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPrepareActionLoopAsync_003Ed__23))]
	internal UniTask<(int PreparedHandle, bool AddedOwner)> PrepareActionLoopAsync(DiceGameDiceFx fx, DiceGameDiceShowClearType clearType, CancellationToken ct, float playRate)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		_003CPrepareActionLoopAsync_003Ed__23 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<(int, bool)>.Create();
		obj._003C_003E4__this = this;
		obj.fx = fx;
		obj.clearType = clearType;
		obj.ct = ct;
		obj.playRate = playRate;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPrepareActionLoopAsync_003Ed__23>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CAddActionLoopAsync_003Ed__24))]
	private UniTask<(int PreparedHandle, bool AddedOwner, bool SpawnedVisibleNew)> AddActionLoopAsync(DiceGameDiceFx fx, DiceGameDiceShowClearType clearType, CancellationToken ct, float playRate, bool prepareBatch)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		_003CAddActionLoopAsync_003Ed__24 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<(int, bool, bool)>.Create();
		obj._003C_003E4__this = this;
		obj.fx = fx;
		obj.clearType = clearType;
		obj.ct = ct;
		obj.playRate = playRate;
		obj.prepareBatch = prepareBatch;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CAddActionLoopAsync_003Ed__24>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	internal void RemoveActionLoop(DiceGameDiceFx fx, DiceGameDiceShowClearType clearType)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		ActionLoops.Remove((fx, clearType));
		StopUnownedLoop(fx);
	}

	internal void ClearActionLoops(DiceGameDiceShowClearType clearType)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		if (ActionLoops.RemoveWhere(((DiceGameDiceFx Fx, DiceGameDiceShowClearType ClearType) loop) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			return loop.ClearType == clearType;
		}) <= 0)
		{
			return;
		}
		foreach (DiceGameDiceFx item in new List<DiceGameDiceFx>(LoopHandles.Keys))
		{
			StopUnownedLoop(item);
		}
	}

	internal UniTask<bool> SetSyncedLoopAsync(DiceGameDiceFx fx, bool enabled, CancellationToken ct)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		return SetLoopOwnerAsync(SyncedLoops, fx, enabled, ct);
	}

	internal UniTask<bool> SetPreviewLoopAsync(DiceGameDiceFx fx, CancellationToken ct)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		return SetLoopOwnerAsync(PreviewLoops, fx, enabled: true, ct);
	}

	[AsyncStateMachine(typeof(_003CSetLoopOwnerAsync_003Ed__29))]
	private UniTask<bool> SetLoopOwnerAsync(HashSet<DiceGameDiceFx> owners, DiceGameDiceFx fx, bool enabled, CancellationToken ct)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		_003CSetLoopOwnerAsync_003Ed__29 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.owners = owners;
		obj.fx = fx;
		obj.enabled = enabled;
		obj.ct = ct;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CSetLoopOwnerAsync_003Ed__29>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	internal void ClearPreviewLoops()
	{
		List<DiceGameDiceFx> list = new List<DiceGameDiceFx>(PreviewLoops);
		PreviewLoops.Clear();
		foreach (DiceGameDiceFx item in list)
		{
			StopUnownedLoop(item);
		}
	}

	private void StopUnownedLoop(DiceGameDiceFx fx)
	{
		if (SyncedLoops.Contains(fx) || PreviewLoops.Contains(fx))
		{
			return;
		}
		foreach (var actionLoop in ActionLoops)
		{
			if (actionLoop.Fx == fx)
			{
				return;
			}
		}
		StopLoopHandle(fx);
	}

	[AsyncStateMachine(typeof(_003CRebindLoopsAsync_003Ed__32))]
	internal UniTask RebindLoopsAsync(CancellationToken ct)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRebindLoopsAsync_003Ed__32 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.ct = ct;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRebindLoopsAsync_003Ed__32>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CEnsureLoopReadyAsync_003Ed__33))]
	private UniTask<(int PreparedHandle, bool SpawnedVisibleNew)> EnsureLoopReadyAsync(DiceGameDiceFx fx, CancellationToken ct, float playRate, bool prepareBatch = false)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		_003CEnsureLoopReadyAsync_003Ed__33 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<(int, bool)>.Create();
		obj._003C_003E4__this = this;
		obj.fx = fx;
		obj.ct = ct;
		obj.playRate = playRate;
		obj.prepareBatch = prepareBatch;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CEnsureLoopReadyAsync_003Ed__33>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	internal void RefreshLoopVisibility()
	{
		if (LoopHandles.Count == 0)
		{
			return;
		}
		bool bHidden = IsDiceHidden();
		foreach (int value in LoopHandles.Values)
		{
			if (EffectSystem.Instance.IsValid(value))
			{
				EffectSystem.Instance.SetEffectHidden(value, bHidden, "[DiceGameDiceEffectComponent]");
			}
		}
	}

	private bool IsDiceHidden()
	{
		USkeletalMeshComponent val = View?.GetMesh();
		if (val != null && ((USceneComponent)val).IsVisible())
		{
			AActor owner = ((UActorComponent)val).GetOwner();
			if (owner == null)
			{
				return false;
			}
			return owner.bHidden;
		}
		return true;
	}

	[AsyncStateMachine(typeof(_003CWaitLoopsReadyAsync_003Ed__36))]
	internal UniTask WaitLoopsReadyAsync(CancellationToken cancellationToken)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CWaitLoopsReadyAsync_003Ed__36 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.cancellationToken = cancellationToken;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CWaitLoopsReadyAsync_003Ed__36>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CWaitReadyAsync_003Ed__37))]
	private UniTask WaitReadyAsync(int handle, int lifetime, CancellationToken cancellationToken)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CWaitReadyAsync_003Ed__37 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.handle = handle;
		obj.lifetime = lifetime;
		obj.cancellationToken = cancellationToken;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CWaitReadyAsync_003Ed__37>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void StopLoopHandle(DiceGameDiceFx fx)
	{
		if (LoopHandles.Remove(fx, out var value))
		{
			Release(value);
		}
	}

	internal void Clear()
	{
		Lifetime++;
		List<int> list = new List<int>(LoopHandles.Values);
		list.AddRange(OneShotHandles);
		LoopHandles.Clear();
		ActionLoops.Clear();
		SyncedLoops.Clear();
		PreviewLoops.Clear();
		OneShotHandles.Clear();
		ReadyHandles.Clear();
		FailedHandles.Clear();
		PreparedPlaybackRates.Clear();
		foreach (int item in list)
		{
			Stop(item);
		}
	}

	internal void Release(int handle)
	{
		OneShotHandles.Remove(handle);
		ReadyHandles.Remove(handle);
		FailedHandles.Remove(handle);
		PreparedPlaybackRates.Remove(handle);
		Stop(handle);
	}

	protected override void OnEnd()
	{
		Ended = true;
		Clear();
		View = null;
		BoundMesh = null;
	}

	private int Spawn(DiceGameDiceFx fx, Action<int>? preparedReady = null, float? playRate = null, Nullable copyStartPosition = null, bool prepareLoop = false)
	{
		//IL_0276: Unknown result type (might be due to invalid IL or missing references)
		//IL_027b: Unknown result type (might be due to invalid IL or missing references)
		//IL_029a: Unknown result type (might be due to invalid IL or missing references)
		//IL_029f: Unknown result type (might be due to invalid IL or missing references)
		//IL_02be: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_023b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0240: Unknown result type (might be due to invalid IL or missing references)
		//IL_0244: Unknown result type (might be due to invalid IL or missing references)
		//IL_0249: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0300: Unknown result type (might be due to invalid IL or missing references)
		//IL_0370: Unknown result type (might be due to invalid IL or missing references)
		if (Ended)
		{
			return 0;
		}
		float playRate2 = playRate ?? DiceGameMatchModel.Instance.PlaybackSpeed;
		long incId = GetIncId();
		if (GlobalData.World == null)
		{
			Log.Instance.Warn((ELogModule)202, (ELogAuthor)59, $"[DiceGame][EffectGM] world unavailable Fx={fx} IncId={incId}", default(ReadOnlySpan<(string, object)>));
			return 0;
		}
		USkeletalMeshComponent val = View?.GetMesh();
		if (val == null || !((UnrealObject)val).IsValid())
		{
			Log.Instance.Warn((ELogModule)202, (ELogAuthor)59, $"[DiceGame][EffectGM] native dice entity unavailable Fx={fx} IncId={incId}", default(ReadOnlySpan<(string, object)>));
			return 0;
		}
		string text = fx switch
		{
			DiceGameDiceFx.DeBuffLoop => "DA_Fx_Dice_DeBuffLoop", 
			DiceGameDiceFx.BuffLoop => "DA_Fx_Dice_BuffLoop", 
			DiceGameDiceFx.Spawn => "DA_Fx_Dice_Spawn", 
			DiceGameDiceFx.Xiaosan => "DA_Fx_Dice_Xiaosan", 
			DiceGameDiceFx.SphereBurstBlue => "DA_Fx_Dice_SphereBurstBlue", 
			DiceGameDiceFx.SphereBurstPurple => "DA_Fx_Dice_SphereBurstPurple", 
			DiceGameDiceFx.SphereBurstRed => "DA_Fx_Dice_SphereBurstRed", 
			DiceGameDiceFx.Gold => "DA_Fx_DiceUpGrow_Gold", 
			DiceGameDiceFx.GuangZhu => "DA_Fx_Dice_GuangZhu", 
			DiceGameDiceFx.Copy => "DA_Fx_Dice_Copy", 
			_ => string.Empty, 
		};
		string path = ((text.Length == 0) ? string.Empty : UiResourceConfig.Instance.GetResourcePath(text));
		if (path.Length == 0)
		{
			return 0;
		}
		int lifetime = Lifetime;
		bool loadFailed = false;
		bool detached = fx == DiceGameDiceFx.Xiaosan;
		FTransformDouble val3;
		EffectContext effectContext;
		if (detached)
		{
			FVectorDouble val2 = ((USceneComponent)val).D_K2_GetComponentLocation();
			val3 = new FTransformDouble(ref val2);
			effectContext = new EffectContext(null, (UObject?)(object)GlobalData.World);
		}
		else
		{
			FRotator val4 = new FRotator(0f, 0f, 0f);
			FVectorDouble val2 = new FVectorDouble(0.0, 0.0, 0.0);
			FVectorDouble val5 = new FVectorDouble(1.0, 1.0, 1.0);
			FVector val6 = FVectorDouble.op_Implicit(ref val5);
			val3 = new FTransformDouble(ref val4, ref val2, ref val6);
			effectContext = new SkeletalMeshEffectContext(null, (UObject?)(object)((UActorComponent)val).GetOwner())
			{
				SkeletalMeshComp = val
			};
		}
		DiceGameDiceFx fx2 = fx;
		FTransformDouble transform = val3;
		string path2 = path;
		EffectContext context = effectContext;
		Action<ELoadEffectResult, int> callback = (ELoadEffectResult result, int spawnedHandle) =>
		{
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			if (lifetime == Lifetime)
			{
				bool flag4;
				switch (result)
				{
				case ELoadEffectResult.Success:
				{
					preparedReady?.Invoke(spawnedHandle);
					DiceGameDiceFx diceGameDiceFx2 = fx;
					if ((diceGameDiceFx2 == DiceGameDiceFx.DeBuffLoop || diceGameDiceFx2 == DiceGameDiceFx.GuangZhu || diceGameDiceFx2 == DiceGameDiceFx.BuffLoop) ? true : false)
					{
						AActor? sureEffectActor = EffectSystem.Instance.GetSureEffectActor(spawnedHandle);
						if (sureEffectActor != null)
						{
							USceneComponent val7 = sureEffectActor.K2_GetRootComponent();
							if (val7 != null)
							{
								val7.SetAbsolute(false, true, false);
							}
						}
						if (sureEffectActor != null)
						{
							sureEffectActor.K2_SetActorRotation(new FRotator(0f, 0f, 0f), false);
						}
					}
					return;
				}
				case ELoadEffectResult.Cancel:
				case ELoadEffectResult.Stop:
					flag4 = true;
					break;
				default:
					flag4 = false;
					break;
				}
				if (!flag4)
				{
					Log.Instance.Error((ELogModule)202, (ELogAuthor)59, $"[DiceGame] effect unavailable Result={result} Fx={fx} IncId={incId} Path={path}", default(ReadOnlySpan<(string, object)>));
				}
				flag4 = (uint)(result - 2) <= 1u;
				if (!flag4 || OneShotHandles.Contains(spawnedHandle) || NoLinq.Contains<int>((IEnumerable<int>)LoopHandles.Values, spawnedHandle))
				{
					loadFailed = true;
					FailedHandles.Add(spawnedHandle);
					OneShotHandles.Remove(spawnedHandle);
					DiceGameDiceFx key = fx;
					if (LoopHandles.TryGetValue(key, out var value) && value == spawnedHandle)
					{
						LoopHandles.Remove(key);
					}
					if ((uint)(result - 2) > 1u)
					{
						Stop(spawnedHandle);
					}
				}
			}
		};
		Action<int> beforePlayCallback = (int spawnedHandle) =>
		{
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			//IL_0117: Unknown result type (might be due to invalid IL or missing references)
			//IL_011c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_013d: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
			if (!detached)
			{
				if (lifetime == Lifetime)
				{
					USkeletalMeshComponent val7 = View?.GetMesh();
					if (val7 != null && ((UnrealObject)val7).IsValid())
					{
						if (EffectSystem.Instance.IsValid(spawnedHandle))
						{
							EffectSystem.Instance.GetEffectActor(spawnedHandle).K2_AttachToComponent(scaleRule: (EAttachmentRule)((fx == DiceGameDiceFx.Gold) ? 1 : 2), parent: (USceneComponent?)(object)val7, socketName: FName.NAME_None, locationRule: (EAttachmentRule)2, rotationRule: (EAttachmentRule)2, bWeldSimulatedBodies: false);
							if (fx == DiceGameDiceFx.Copy && copyStartPosition.HasValue)
							{
								EffectSystem instance = EffectSystem.Instance;
								EffectParameterNiagara effectParameterNiagara = new EffectParameterNiagara();
								int num2 = 1;
								List<(FName, FVector)> list = new List<(FName, FVector)>(num2);
								CollectionsMarshal.SetCount(list, num2);
								Span<(FName, FVector)> span = CollectionsMarshal.AsSpan(list);
								int index = 0;
								span[index] = (new FName("StartPositionWP"), copyStartPosition.Value);
								effectParameterNiagara.UserParameterVector = list;
								instance.SetEffectParameterNiagara(spawnedHandle, effectParameterNiagara);
							}
							if (fx == DiceGameDiceFx.Gold)
							{
								FRotator val8 = BuildUpFaceRelativeRotation(val7);
								FHitResult val9 = null;
								AActor? sureEffectActor = EffectSystem.Instance.GetSureEffectActor(spawnedHandle);
								if (sureEffectActor != null)
								{
									USceneComponent val10 = sureEffectActor.K2_GetRootComponent();
									if (val10 != null)
									{
										val10.K2_SetRelativeRotation(val8, false, ref val9, true);
									}
								}
							}
							DiceGameDiceFx diceGameDiceFx2 = fx;
							if ((diceGameDiceFx2 == DiceGameDiceFx.DeBuffLoop || diceGameDiceFx2 == DiceGameDiceFx.GuangZhu || diceGameDiceFx2 == DiceGameDiceFx.BuffLoop) ? true : false)
							{
								AActor? sureEffectActor2 = EffectSystem.Instance.GetSureEffectActor(spawnedHandle);
								if (sureEffectActor2 != null)
								{
									USceneComponent val11 = sureEffectActor2.K2_GetRootComponent();
									if (val11 != null)
									{
										val11.SetAbsolute(false, true, false);
									}
								}
								if (sureEffectActor2 != null)
								{
									sureEffectActor2.K2_SetActorRotation(new FRotator(0f, 0f, 0f), false);
								}
							}
						}
						return;
					}
				}
				if (lifetime == Lifetime)
				{
					Stop(spawnedHandle);
				}
			}
		};
		bool flag = prepareLoop;
		if (!flag)
		{
			bool flag2 = preparedReady != null;
			if (flag2)
			{
				DiceGameDiceFx diceGameDiceFx = fx;
				bool flag3 = ((diceGameDiceFx == DiceGameDiceFx.DeBuffLoop || (uint)(diceGameDiceFx - 6) <= 1u || diceGameDiceFx == DiceGameDiceFx.BuffLoop) ? true : false);
				flag2 = !flag3;
			}
			flag = flag2;
		}
		int num = SpawnBoundEffect(fx2, transform, path2, context, callback, beforePlayCallback, flag, playRate2);
		if (loadFailed || !EffectSystem.Instance.IsValid(num))
		{
			if (!loadFailed)
			{
				Log.Instance.Error((ELogModule)202, (ELogAuthor)59, $"[DiceGame] effect spawn failed Fx={fx} IncId={incId} Path={path}", default(ReadOnlySpan<(string, object)>));
			}
			return 0;
		}
		return num;
	}

	private int SpawnBoundEffect(DiceGameDiceFx fx, FTransformDouble transform, string path, EffectContext context, Action<ELoadEffectResult, int> callback, Action<int> beforePlayCallback, bool prepareBatch, float playRate)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		EffectSystem instance = EffectSystem.Instance;
		UObject world = (UObject)(object)GlobalData.World;
		Nullable transform2 = transform;
		Action<int> beforeInitCallback = (int handle) =>
		{
			if (prepareBatch)
			{
				EffectSystem.Instance.SetEffectHidden(handle, bHidden: true, "[DiceGameDiceEffectComponent]");
			}
			EffectSystem.Instance.SetTimeScale(handle, prepareBatch ? 0f : playRate);
		};
		bool forceCreateActor = ((fx == DiceGameDiceFx.DeBuffLoop || (uint)(fx - 6) <= 1u || fx == DiceGameDiceFx.BuffLoop) ? true : false);
		return instance.SpawnEffect(world, in transform2, path, "[DiceGameDiceEffectComponent]", context, EEffectType.UiScene3D, beforeInitCallback, callback, beforePlayCallback, prepare: false, forceCreateActor);
	}

	private FRotator BuildUpFaceRelativeRotation(USkeletalMeshComponent mesh)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		FVector forwardVector = ((USceneComponent)mesh).GetForwardVector();
		FVector rightVector = ((USceneComponent)mesh).GetRightVector();
		FVector upVector = ((USceneComponent)mesh).GetUpVector();
		FVector[] array = new FVector[6]
		{
			new FVector(1f, 0f, 0f),
			new FVector(-1f, 0f, 0f),
			new FVector(0f, 1f, 0f),
			new FVector(0f, -1f, 0f),
			new FVector(0f, 0f, 1f),
			new FVector(0f, 0f, -1f)
		};
		float[] array2 = new float[6]
		{
			forwardVector.Z,
			0f - forwardVector.Z,
			rightVector.Z,
			0f - rightVector.Z,
			upVector.Z,
			0f - upVector.Z
		};
		int num = 0;
		for (int i = 1; i < array2.Length; i++)
		{
			if (array2[i] > array2[num])
			{
				num = i;
			}
		}
		return UKismetMathLibrary.MakeRotFromZ(ref array[num]);
	}

	private void Stop(int handle)
	{
		if (EffectSystem.Instance.IsValid(handle))
		{
			EffectSystem.Instance.StopEffectById(handle, "[DiceGameDiceEffectComponent]", immediately: true);
		}
	}
}
