using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.LevelGamePlay.DartsGamePlay.Config;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.DartsGamePlay.Presentation;

public sealed class DartsSequenceResourceRepository
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass8_0
	{
		public bool callbackCalled;

		public DartsPresentationTask<ULevelSequence> task;

		public DartsSequenceResourceRepository _003C_003E4__this;

		public DartsCancellationToken token;

		internal void _003CLoad_003Eb__0(ULevelSequence? sequence, string _)
		{
			callbackCalled = true;
			task.TryComplete((sequence == null || !((UnrealObject)sequence).IsValid() || _003C_003E4__this.Disposed || token.IsCancelled) ? EDartsPresentationCompletionReason.ResourceMissing : EDartsPresentationCompletionReason.Completed, sequence);
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CLoad_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DartsSequenceResourceRepository _003C_003E4__this;

		public DartsCancellationToken token;

		public string path;

		public EDartsSequenceAsset type;

		private _003C_003Ec__DisplayClass8_0 _003C_003E8__1;

		private int _003CloadHandle_003E5__2;

		private Awaiter<DartsPresentationTaskResult<ULevelSequence>> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0163: Unknown result type (might be due to invalid IL or missing references)
			//IL_0168: Unknown result type (might be due to invalid IL or missing references)
			//IL_0170: Unknown result type (might be due to invalid IL or missing references)
			//IL_0125: Unknown result type (might be due to invalid IL or missing references)
			//IL_012a: Unknown result type (might be due to invalid IL or missing references)
			//IL_012e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0133: Unknown result type (might be due to invalid IL or missing references)
			//IL_0148: Unknown result type (might be due to invalid IL or missing references)
			//IL_014a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DartsSequenceResourceRepository dartsSequenceResourceRepository = _003C_003E4__this;
			try
			{
				Awaiter<DartsPresentationTaskResult<ULevelSequence>> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_017f;
				}
				_003C_003E8__1 = new _003C_003Ec__DisplayClass8_0();
				_003C_003E8__1._003C_003E4__this = _003C_003E4__this;
				_003C_003E8__1.token = token;
				if (!string.IsNullOrWhiteSpace(path) && !(path == "None") && !_003C_003E8__1.token.IsCancelled)
				{
					_003C_003E8__1.task = new DartsPresentationTask<ULevelSequence>(5f, _003C_003E8__1.token);
					_003C_003E8__1.callbackCalled = false;
					_003CloadHandle_003E5__2 = ResourceSystem.Instance.LoadAsync<ULevelSequence>(path, (Action<ULevelSequence, string>)((ULevelSequence? sequence, string _) =>
					{
						_003C_003E8__1.callbackCalled = true;
						_003C_003E8__1.task.TryComplete((sequence == null || !((UnrealObject)sequence).IsValid() || _003C_003E8__1._003C_003E4__this.Disposed || _003C_003E8__1.token.IsCancelled) ? EDartsPresentationCompletionReason.ResourceMissing : EDartsPresentationCompletionReason.Completed, sequence);
					}), 100, "js_undefined");
					if (!_003C_003E8__1.callbackCalled && _003CloadHandle_003E5__2 != -1)
					{
						dartsSequenceResourceRepository.PendingLoadHandles.Add(_003CloadHandle_003E5__2);
					}
					else if (!_003C_003E8__1.callbackCalled)
					{
						_003C_003E8__1.task.TryComplete(EDartsPresentationCompletionReason.ResourceMissing);
					}
					val = _003C_003E8__1.task.Wait().GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<DartsPresentationTaskResult<ULevelSequence>>, _003CLoad_003Ed__8>(ref val, ref this);
						return;
					}
					goto IL_017f;
				}
				goto end_IL_000e;
				IL_01f6:
				DartsPresentationTaskResult<ULevelSequence> result;
				if (!_003C_003E8__1.token.IsCancelled)
				{
					Log instance = Log.Instance;
					_003C_003Ey__InlineArray3<(string, object)> buffer = default;
					buffer[0] = ("type", type);
					buffer[1] = ("path", path);
					buffer[2] = ("reason", result.Reason);
					instance.Warn((ELogModule)47, (ELogAuthor)105, "[DartsSequenceResourceRepository] Optional sequence is unavailable", (ReadOnlySpan<(string, object)>)buffer);
				}
				goto end_IL_000e;
				IL_017f:
				result = val.GetResult();
				if (_003CloadHandle_003E5__2 != -1)
				{
					dartsSequenceResourceRepository.PendingLoadHandles.Remove(_003CloadHandle_003E5__2);
					if (result.Reason != EDartsPresentationCompletionReason.Completed)
					{
						ResourceSystem.Instance.CancelAsyncLoad(_003CloadHandle_003E5__2);
					}
				}
				if (result.Reason != EDartsPresentationCompletionReason.Completed)
				{
					goto IL_01f6;
				}
				ULevelSequence? value = result.Value;
				if (value == null || !((UnrealObject)value).IsValid())
				{
					goto IL_01f6;
				}
				dartsSequenceResourceRepository.Sequences[type] = result.Value;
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
	private struct _003CPrepareAsync_003Ed__5 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<DartsResult> _003C_003Et__builder;

		public DartsSequenceResourceRepository _003C_003E4__this;

		public DartsRuntimeConfig config;

		public int competitorId;

		public DartsCancellationToken token;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0165: Unknown result type (might be due to invalid IL or missing references)
			//IL_016a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0172: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0101: Unknown result type (might be due to invalid IL or missing references)
			//IL_0106: Unknown result type (might be due to invalid IL or missing references)
			//IL_0120: Unknown result type (might be due to invalid IL or missing references)
			//IL_0125: Unknown result type (might be due to invalid IL or missing references)
			//IL_012a: Unknown result type (might be due to invalid IL or missing references)
			//IL_012f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0133: Unknown result type (might be due to invalid IL or missing references)
			//IL_0138: Unknown result type (might be due to invalid IL or missing references)
			//IL_014d: Unknown result type (might be due to invalid IL or missing references)
			//IL_014f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DartsSequenceResourceRepository dartsSequenceResourceRepository = _003C_003E4__this;
			DartsResult result;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					dartsSequenceResourceRepository.Dispose();
					dartsSequenceResourceRepository.Disposed = false;
					string path = (config.CompetitorsById.TryGetValue(competitorId, out DartsOpponentRuntimeConfig value) ? value.FormalConfig.TurnSwapSequence : "");
					string path2 = DartsSequencePolicy.ResolveCheckoutSequencePath(PlayerInfoModel.Instance?.GetPlayerGender() ?? EPlayerGender.None, config.FemaleCheckoutSequencePath, config.MaleCheckoutSequencePath);
					UniTask val = UniTask.WhenAll(new UniTask[6]
					{
						dartsSequenceResourceRepository.Load(EDartsSequenceAsset.PlayerGreeting, config.GreetingSequencePath, token),
						dartsSequenceResourceRepository.Load(EDartsSequenceAsset.PlayerExchangeTurn, config.ExchangeTurnSequencePath, token),
						dartsSequenceResourceRepository.Load(EDartsSequenceAsset.OpponentEntrance, path, token),
						dartsSequenceResourceRepository.Load(EDartsSequenceAsset.PlayerCheckout, path2, token),
						dartsSequenceResourceRepository.Load(EDartsSequenceAsset.PlayerVictory, config.VictorySequencePath, token),
						dartsSequenceResourceRepository.Load(EDartsSequenceAsset.PlayerDefeat, config.DefeatSequencePath, token)
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPrepareAsync_003Ed__5>(ref val2, ref this);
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
				result = (token.IsCancelled ? DartsResult.Fail(EDartsResultCode.Cancelled, "Darts sequence preparation was cancelled") : DartsResult.Ok());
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

	private const float RESOURCE_LOAD_TIMEOUT_SECONDS = 5f;

	private const string NONE_ASSET_PATH = "None";

	private readonly Dictionary<EDartsSequenceAsset, ULevelSequence> Sequences = new Dictionary<EDartsSequenceAsset, ULevelSequence>();

	private readonly List<int> PendingLoadHandles = new List<int>();

	private bool Disposed;

	[AsyncStateMachine(typeof(_003CPrepareAsync_003Ed__5))]
	public UniTask<DartsResult> PrepareAsync(DartsRuntimeConfig config, int competitorId, DartsCancellationToken token)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CPrepareAsync_003Ed__5 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<DartsResult>.Create();
		obj._003C_003E4__this = this;
		obj.config = config;
		obj.competitorId = competitorId;
		obj.token = token;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPrepareAsync_003Ed__5>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public bool TryGet(EDartsSequenceAsset type, out ULevelSequence sequence)
	{
		if (!Disposed && Sequences.TryGetValue(type, out ULevelSequence value) && ((UnrealObject)value).IsValid())
		{
			sequence = value;
			return true;
		}
		sequence = null;
		return false;
	}

	public void Dispose()
	{
		for (int i = 0; i < PendingLoadHandles.Count; i++)
		{
			int num = PendingLoadHandles[i];
			if (num != -1)
			{
				ResourceSystem.Instance.CancelAsyncLoad(num);
			}
		}
		PendingLoadHandles.Clear();
		Sequences.Clear();
		Disposed = true;
	}

	[AsyncStateMachine(typeof(_003CLoad_003Ed__8))]
	private UniTask Load(EDartsSequenceAsset type, string path, DartsCancellationToken token)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CLoad_003Ed__8 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.type = type;
		obj.path = path;
		obj.token = token;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoad_003Ed__8>(ref obj);
		return obj._003C_003Et__builder.Task;
	}
}
