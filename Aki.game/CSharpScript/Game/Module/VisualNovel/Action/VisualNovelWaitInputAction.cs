using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace CSharpScript.Game.Module.VisualNovel.Action;

public sealed class VisualNovelWaitInputAction : VisualNovelAction
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CExecuteCoreAsync_003Ed__5 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public VisualNovelWaitInputAction _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Expected Obj, but got Unknown
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			VisualNovelWaitInputAction visualNovelWaitInputAction = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTaskCompletionSource val = (visualNovelWaitInputAction.Completion = new UniTaskCompletionSource());
					visualNovelWaitInputAction.Context.PlaybackModeChanged += visualNovelWaitInputAction.OnPlaybackModeChanged;
					visualNovelWaitInputAction.Context.AutoAdvanceMutedChanged += visualNovelWaitInputAction.RefreshAutoTimerPause;
					visualNovelWaitInputAction.RefreshAutoTimer();
					if (visualNovelWaitInputAction.Context.PlaybackMode == EVisualNovelPlaybackMode.Skip)
					{
						visualNovelWaitInputAction.TryComplete();
					}
					UniTask task = val.Task;
					val2 = task.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CExecuteCoreAsync_003Ed__5>(ref val2, ref this);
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
				visualNovelWaitInputAction.Context.PlaybackModeChanged -= visualNovelWaitInputAction.OnPlaybackModeChanged;
				visualNovelWaitInputAction.Context.AutoAdvanceMutedChanged -= visualNovelWaitInputAction.RefreshAutoTimerPause;
				visualNovelWaitInputAction.RemoveAutoTimer();
				visualNovelWaitInputAction.Completion = null;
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
	private struct _003CWaitVoiceAndStartAutoTimerAsync_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public VisualNovelWaitInputAction _003C_003E4__this;

		public int version;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			VisualNovelWaitInputAction visualNovelWaitInputAction = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = visualNovelWaitInputAction.Context.Audio.WaitVoiceAsync();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CWaitVoiceAndStartAutoTimerAsync_003Ed__13>(ref val2, ref this);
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
				if (version == visualNovelWaitInputAction.AutoAdvanceVersion && visualNovelWaitInputAction.Completion != null && visualNovelWaitInputAction.Context.PlaybackMode == EVisualNovelPlaybackMode.Auto)
				{
					visualNovelWaitInputAction.StartAutoTimer();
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

	private UniTaskCompletionSource? Completion;

	private TimerHandle? AutoTimer;

	private int AutoAdvanceVersion;

	private readonly float? EndWaitTime;

	public VisualNovelWaitInputAction(VisualNovelContext context, float? endWaitTime = null)
		: base(context)
	{
		EndWaitTime = endWaitTime;
	}

	[AsyncStateMachine(typeof(_003CExecuteCoreAsync_003Ed__5))]
	protected override UniTask ExecuteCoreAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CExecuteCoreAsync_003Ed__5 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CExecuteCoreAsync_003Ed__5>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public override void SetPlaybackRate(float playbackRate)
	{
		base.SetPlaybackRate(playbackRate);
		TimerHandle? autoTimer = AutoTimer;
		if (autoTimer != null)
		{
			autoTimer.ChangeDilation(PlaybackRate);
		}
	}

	public override void SetPaused(bool paused)
	{
		base.SetPaused(paused);
		RefreshAutoTimerPause();
	}

	public override bool TryComplete()
	{
		UniTaskCompletionSource completion = Completion;
		if (completion == null)
		{
			return false;
		}
		AutoAdvanceVersion++;
		Completion = null;
		RemoveAutoTimer();
		completion.TrySetResult();
		return true;
	}

	internal override void Release()
	{
		AutoAdvanceVersion++;
		Context.PlaybackModeChanged -= OnPlaybackModeChanged;
		Context.AutoAdvanceMutedChanged -= RefreshAutoTimerPause;
		RemoveAutoTimer();
		UniTaskCompletionSource? completion = Completion;
		Completion = null;
		if (completion != null)
		{
			completion.TrySetResult();
		}
	}

	private void OnPlaybackModeChanged(EVisualNovelPlaybackMode playbackMode)
	{
		if (playbackMode == EVisualNovelPlaybackMode.Skip)
		{
			TryComplete();
		}
		else
		{
			RefreshAutoTimer();
		}
	}

	private void RefreshAutoTimer()
	{
		EVisualNovelPlaybackMode playbackMode = Context.PlaybackMode;
		bool flag = (uint)(playbackMode - 1) <= 2u;
		bool flag2 = flag;
		if (Completion == null || !flag2)
		{
			AutoAdvanceVersion++;
			RemoveAutoTimer();
		}
		else if (Context.PlaybackMode == EVisualNovelPlaybackMode.Auto)
		{
			RemoveAutoTimer();
			WaitVoiceBeforeAutoAdvance();
		}
		else
		{
			StartAutoTimer();
		}
	}

	private void WaitVoiceBeforeAutoAdvance()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (AutoTimer == null)
		{
			UniTaskExtensions.Forget(WaitVoiceAndStartAutoTimerAsync(++AutoAdvanceVersion));
		}
	}

	[AsyncStateMachine(typeof(_003CWaitVoiceAndStartAutoTimerAsync_003Ed__13))]
	private UniTask WaitVoiceAndStartAutoTimerAsync(int version)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CWaitVoiceAndStartAutoTimerAsync_003Ed__13 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.version = version;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CWaitVoiceAndStartAutoTimerAsync_003Ed__13>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void StartAutoTimer()
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Expected Obj, but got Unknown
		if (AutoTimer == null)
		{
			AutoTimer = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
			{
				AutoTimer = null;
				TryComplete();
			}), Math.Max((EndWaitTime ?? Context.AutoAdvanceDelay) * 1000f, 20f), (Stat)null, "VisualNovelAutoAdvance", true, PlaybackRate);
			RefreshAutoTimerPause();
		}
	}

	private void RefreshAutoTimerPause()
	{
		bool flag = IsPaused || Context.IsAutoAdvanceMuted;
		if (AutoTimer != null && AutoTimer.IsPause() != flag)
		{
			if (flag)
			{
				AutoTimer.Pause();
			}
			else
			{
				AutoTimer.Resume();
			}
		}
	}

	private void RemoveAutoTimer()
	{
		TimerHandle autoTimer = AutoTimer;
		AutoTimer = null;
		if (autoTimer != null && autoTimer.Valid())
		{
			autoTimer.Remove();
		}
	}
}
