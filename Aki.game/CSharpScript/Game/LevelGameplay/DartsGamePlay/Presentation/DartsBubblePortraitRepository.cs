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

public sealed class DartsBubblePortraitRepository
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CLoadPortrait_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DartsBubblePortraitRepository _003C_003E4__this;

		public DartsCancellationToken token;

		public string path;

		public EDartsSide side;

		private int _003CloadHandle_003E5__2;

		private Awaiter<DartsPresentationTaskResult<UTexture>> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0139: Unknown result type (might be due to invalid IL or missing references)
			//IL_013e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0146: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0100: Unknown result type (might be due to invalid IL or missing references)
			//IL_0104: Unknown result type (might be due to invalid IL or missing references)
			//IL_0109: Unknown result type (might be due to invalid IL or missing references)
			//IL_011e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0120: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DartsBubblePortraitRepository dartsBubblePortraitRepository = _003C_003E4__this;
			try
			{
				Awaiter<DartsPresentationTaskResult<UTexture>> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0155;
				}
				DartsBubblePortraitRepository dartsBubblePortraitRepository2 = _003C_003E4__this;
				DartsCancellationToken token = this.token;
				if (!string.IsNullOrEmpty(path))
				{
					DartsPresentationTask<UTexture> task = new DartsPresentationTask<UTexture>(5f, token);
					bool callbackCalled = false;
					_003CloadHandle_003E5__2 = ResourceSystem.Instance.LoadAsync<UTexture>(path, (Action<UTexture, string>)((UTexture? texture, string _) =>
					{
						callbackCalled = true;
						if (texture != null && ((UnrealObject)texture).IsValid() && !dartsBubblePortraitRepository2.Disposed && !token.IsCancelled)
						{
							task.TryComplete(EDartsPresentationCompletionReason.Completed, texture);
						}
						else
						{
							task.TryComplete(token.IsCancelled ? EDartsPresentationCompletionReason.Cancelled : EDartsPresentationCompletionReason.ResourceMissing);
						}
					}), 100, "js_undefined");
					if (!callbackCalled && _003CloadHandle_003E5__2 != -1)
					{
						dartsBubblePortraitRepository.PendingLoadHandles.Add(_003CloadHandle_003E5__2);
					}
					else if (!callbackCalled)
					{
						task.TryComplete(EDartsPresentationCompletionReason.ResourceMissing);
					}
					val = task.Wait().GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<DartsPresentationTaskResult<UTexture>>, _003CLoadPortrait_003Ed__6>(ref val, ref this);
						return;
					}
					goto IL_0155;
				}
				Log.Instance.Warn((ELogModule)47, (ELogAuthor)105, "[DartsBubblePortraitRepository] Optional portrait path is missing", new ReadOnlySpan<(string, object)>(("side", (object)side)));
				goto end_IL_000e;
				IL_0155:
				DartsPresentationTaskResult<UTexture> result = val.GetResult();
				if (_003CloadHandle_003E5__2 != -1)
				{
					dartsBubblePortraitRepository.PendingLoadHandles.Remove(_003CloadHandle_003E5__2);
					if (result.Reason != EDartsPresentationCompletionReason.Completed)
					{
						ResourceSystem.Instance.CancelAsyncLoad(_003CloadHandle_003E5__2);
					}
				}
				if (result.Reason != EDartsPresentationCompletionReason.Completed)
				{
					goto IL_01b5;
				}
				UTexture? value = result.Value;
				if (value == null || !((UnrealObject)value).IsValid())
				{
					goto IL_01b5;
				}
				dartsBubblePortraitRepository.Portraits[side] = result.Value;
				goto end_IL_000e;
				IL_01b5:
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray3<(string, object)> buffer = default;
				buffer[0] = ("side", side);
				buffer[1] = ("path", path);
				buffer[2] = ("reason", result.Reason);
				instance.Error((ELogModule)47, (ELogAuthor)105, "[DartsBubblePortraitRepository] Failed to prepare portrait", (ReadOnlySpan<(string, object)>)buffer);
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
	private struct _003CPrepareAsync_003Ed__3 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<DartsResult> _003C_003Et__builder;

		public DartsBubblePortraitRepository _003C_003E4__this;

		public DartsRuntimeConfig config;

		public int competitorId;

		public DartsCancellationToken token;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0117: Unknown result type (might be due to invalid IL or missing references)
			//IL_011c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0124: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_0101: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DartsBubblePortraitRepository dartsBubblePortraitRepository = _003C_003E4__this;
			DartsResult result;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0133;
				}
				dartsBubblePortraitRepository.Dispose();
				dartsBubblePortraitRepository.Disposed = false;
				if (config.CompetitorsById.TryGetValue(competitorId, out DartsOpponentRuntimeConfig value))
				{
					PlayerInfoModel instance = PlayerInfoModel.Instance;
					string path = ((instance != null && instance.GetPlayerGender() == EPlayerGender.Female) ? config.FemalePlayerIconPath : config.MalePlayerIconPath);
					UniTask val2 = UniTask.WhenAll(new UniTask[2]
					{
						dartsBubblePortraitRepository.LoadPortrait(path, EDartsSide.Player, token),
						dartsBubblePortraitRepository.LoadPortrait(value.FormalConfig.HeadIconAsset, EDartsSide.Opponent, token)
					});
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPrepareAsync_003Ed__3>(ref val, ref this);
						return;
					}
					goto IL_0133;
				}
				result = DartsResult.Fail(EDartsResultCode.MissingData, $"Darts competitor is missing while preparing bubble portraits: {competitorId}");
				goto end_IL_000e;
				IL_0133:
				val.GetResult();
				result = (token.IsCancelled ? DartsResult.Fail(EDartsResultCode.Cancelled, "Darts bubble portrait preparation was cancelled") : DartsResult.Ok());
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

	private readonly Dictionary<EDartsSide, UTexture> Portraits = new Dictionary<EDartsSide, UTexture>();

	private readonly List<int> PendingLoadHandles = new List<int>();

	private bool Disposed;

	[AsyncStateMachine(typeof(_003CPrepareAsync_003Ed__3))]
	public UniTask<DartsResult> PrepareAsync(DartsRuntimeConfig config, int competitorId, DartsCancellationToken token)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CPrepareAsync_003Ed__3 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<DartsResult>.Create();
		obj._003C_003E4__this = this;
		obj.config = config;
		obj.competitorId = competitorId;
		obj.token = token;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPrepareAsync_003Ed__3>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public UTexture? Get(EDartsSide side)
	{
		if (Disposed || !Portraits.TryGetValue(side, out UTexture value) || !((UnrealObject)value).IsValid())
		{
			return null;
		}
		return value;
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
		Portraits.Clear();
		Disposed = true;
	}

	[AsyncStateMachine(typeof(_003CLoadPortrait_003Ed__6))]
	private UniTask LoadPortrait(string path, EDartsSide side, DartsCancellationToken token)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadPortrait_003Ed__6 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.path = path;
		obj.side = side;
		obj.token = token;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadPortrait_003Ed__6>(ref obj);
		return obj._003C_003Et__builder.Task;
	}
}
