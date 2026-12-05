using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.SolarSchool;

public sealed class SolarSchoolVisualNovelHighCgItem : UiPanelBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnShowAsyncImplementImplement_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SolarSchoolVisualNovelHighCgItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SolarSchoolVisualNovelHighCgItem solarSchoolVisualNovelHighCgItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					string text = solarSchoolVisualNovelHighCgItem.OpenParam as string;
					if (string.IsNullOrEmpty(text))
					{
						text = "Start";
					}
					UniTask val = solarSchoolVisualNovelHighCgItem.PlaySequenceAsync(text);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnShowAsyncImplementImplement_003Ed__8>(ref val2, ref this);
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
	private struct _003CWaitPreparedAsync_003Ed__5 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public SolarSchoolVisualNovelHighCgItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SolarSchoolVisualNovelHighCgItem solarSchoolVisualNovelHighCgItem = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter val;
				if (num != 0)
				{
					val = solarSchoolVisualNovelHighCgItem.PrepareTask.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CWaitPreparedAsync_003Ed__5>(ref val, ref this);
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
				result = solarSchoolVisualNovelHighCgItem.RootItem != null;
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

	private UniTask PrepareTask = UniTask.CompletedTask;

	private LevelSequencePlayer? SequencePlayer;

	private float PlaybackRate = 1f;

	private bool IsPaused;

	public UniTask PrepareAsync(string path, UUIItem parentItem)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		UniTask val = CreateByPathAsync(path, parentItem);
		PrepareTask = val.Preserve();
		return PrepareTask;
	}

	[AsyncStateMachine(typeof(_003CWaitPreparedAsync_003Ed__5))]
	public UniTask<bool> WaitPreparedAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CWaitPreparedAsync_003Ed__5 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CWaitPreparedAsync_003Ed__5>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		if (RootItem != null)
		{
			SequencePlayer = new LevelSequencePlayer(RootItem);
			SequencePlayer.BindSequenceStartEvent(OnSequenceStarted);
		}
	}

	protected override void OnBeforeDestroy()
	{
		LevelSequencePlayer? sequencePlayer = SequencePlayer;
		SequencePlayer = null;
		sequencePlayer?.Clear();
	}

	[AsyncStateMachine(typeof(_003COnShowAsyncImplementImplement_003Ed__8))]
	protected override UniTask OnShowAsyncImplementImplement()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnShowAsyncImplementImplement_003Ed__8 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnShowAsyncImplementImplement_003Ed__8>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public UniTask PlayCloseAsync()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return PlaySequenceAsync("Close");
	}

	public UniTask PlayAnimationAsync(string animationName)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		if (string.IsNullOrEmpty(animationName))
		{
			return UniTask.CompletedTask;
		}
		return PlaySequenceAsync(animationName);
	}

	public void SetPlaybackRate(float playbackRate)
	{
		PlaybackRate = playbackRate;
		string text = SequencePlayer?.GetCurrentSequence();
		if (text != null)
		{
			ApplyPlaybackRate(text);
		}
	}

	public void SetPaused(bool paused)
	{
		if (IsPaused != paused)
		{
			IsPaused = paused;
			if (paused)
			{
				SequencePlayer?.PauseSequence();
			}
			else
			{
				SequencePlayer?.ResumeSequence();
			}
		}
	}

	private UniTask PlaySequenceAsync(string sequenceName)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		LevelSequencePlayer sequencePlayer = SequencePlayer;
		if (sequencePlayer == null)
		{
			return UniTask.CompletedTask;
		}
		sequencePlayer.StopCurrentSequence();
		CustomPromise<bool> stopPromise = new CustomPromise<bool>();
		return sequencePlayer.PlaySequenceAsync(sequenceName, stopPromise, blockClick: false, playReverse: false, PlaybackRate);
	}

	private void OnSequenceStarted(string sequenceName)
	{
		ApplyPlaybackRate(sequenceName);
		if (IsPaused)
		{
			SequencePlayer?.PauseSequence();
		}
	}

	private void ApplyPlaybackRate(string sequenceName)
	{
		ALevelSequenceActor sequencePlayerByKey = RootActor.GetSequencePlayerByKey(sequenceName);
		if (sequencePlayerByKey != null)
		{
			ULevelSequencePlayer sequencePlayer = sequencePlayerByKey.SequencePlayer;
			if (sequencePlayer != null)
			{
				((UMovieSceneSequencePlayer)sequencePlayer).SetPlayRate(PlaybackRate);
			}
		}
	}

	public SolarSchoolVisualNovelHighCgItem()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
	}
}
