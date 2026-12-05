using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.TDConfigMgr.Action;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace CSharpScript.Game.Module.VisualNovel.Action;

public sealed class VisualNovelSendAudioEventAction : VisualNovelAction
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CExecuteCoreAsync_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public VisualNovelSendAudioEventAction _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			VisualNovelSendAudioEventAction visualNovelSendAudioEventAction = _003C_003E4__this;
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
				if (!visualNovelSendAudioEventAction.ShouldSkip())
				{
					visualNovelSendAudioEventAction.AudioEventInstance = visualNovelSendAudioEventAction.Context.Audio.PlayEvent(visualNovelSendAudioEventAction.AudioEvent, visualNovelSendAudioEventAction.FadeOutTime, !visualNovelSendAudioEventAction.IsNotCountTimeAndNotInterrupted);
					if (visualNovelSendAudioEventAction.AudioEventInstance != null)
					{
						visualNovelSendAudioEventAction.AudioEventInstance.SetPlaybackRate(1f);
						visualNovelSendAudioEventAction.AudioEventInstance.SetPaused(visualNovelSendAudioEventAction.IsPaused);
						if (!visualNovelSendAudioEventAction.IsNotCountTimeAndNotInterrupted)
						{
							UniTask completion = visualNovelSendAudioEventAction.AudioEventInstance.Completion;
							val = completion.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CExecuteCoreAsync_003Ed__6>(ref val, ref this);
								return;
							}
							goto IL_00dd;
						}
					}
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

	private readonly string AudioEvent;

	private readonly float FadeOutTime;

	private readonly bool IsNotCountTimeAndNotInterrupted;

	private readonly bool SkipOnUltraFastForward;

	private VisualNovelAudioEvent? AudioEventInstance;

	public VisualNovelSendAudioEventAction(VisualNovelContext context, IVisualNovelPerformanceBase performance)
		: base(context)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Expected Obj, but got Unknown
		IVisualNovelPerformanceSendAudioEvent val = (IVisualNovelPerformanceSendAudioEvent)performance;
		AudioEvent = val.AudioEvent ?? string.Empty;
		FadeOutTime = val.EndFadeOutTime.GetValueOrDefault();
		IsNotCountTimeAndNotInterrupted = val.IsNotCountTimeAndNotInterrupted == true;
		SkipOnUltraFastForward = val.SkipOnUltraFastForward ?? true;
	}

	[AsyncStateMachine(typeof(_003CExecuteCoreAsync_003Ed__6))]
	protected override UniTask ExecuteCoreAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CExecuteCoreAsync_003Ed__6 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CExecuteCoreAsync_003Ed__6>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public override void SetPlaybackRate(float playbackRate)
	{
		base.SetPlaybackRate(playbackRate);
		if (ShouldSkip())
		{
			AudioEventInstance?.Stop();
		}
		else
		{
			AudioEventInstance?.SetPlaybackRate(1f);
		}
	}

	public override void SetPaused(bool paused)
	{
		base.SetPaused(paused);
		AudioEventInstance?.SetPaused(paused);
	}

	public override bool TryComplete()
	{
		if (!IsExecuting || IsNotCountTimeAndNotInterrupted || AudioEventInstance == null)
		{
			return false;
		}
		AudioEventInstance.Stop();
		return true;
	}

	internal override void Release()
	{
		if (IsExecuting && !IsNotCountTimeAndNotInterrupted)
		{
			AudioEventInstance?.Stop();
		}
	}

	private bool ShouldSkip()
	{
		if (SkipOnUltraFastForward)
		{
			return Context.PlaybackMode == EVisualNovelPlaybackMode.UltraFastForward;
		}
		return false;
	}
}
