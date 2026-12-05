using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.VisualNovel;

public sealed class VisualNovelScreenEffectItem : UiPanelBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitializeAsync_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public VisualNovelScreenEffectItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private Awaiter<bool> _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			VisualNovelScreenEffectItem visualNovelScreenEffectItem = _003C_003E4__this;
			try
			{
				_ = 1;
				try
				{
					Awaiter<bool> val;
					Awaiter val2;
					if (num != 0)
					{
						if (num == 1)
						{
							val = _003C_003Eu__2;
							_003C_003Eu__2 = default;
							num = (_003C_003E1__state = -1);
							goto IL_00dd;
						}
						val2 = visualNovelScreenEffectItem.PrepareTask.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitializeAsync_003Ed__14>(ref val2, ref this);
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
					if (!visualNovelScreenEffectItem.IsDisposed && visualNovelScreenEffectItem.RootItem != null)
					{
						val = visualNovelScreenEffectItem.ShowAsync().GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__2 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CInitializeAsync_003Ed__14>(ref val, ref this);
							return;
						}
						goto IL_00dd;
					}
					goto end_IL_0013;
					IL_00dd:
					val.GetResult();
					end_IL_0013:;
				}
				finally
				{
					if (num < 0)
					{
						visualNovelScreenEffectItem.Initialized.TrySetResult();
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
	private struct _003CPlayCloseAsync_003Ed__19 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public VisualNovelScreenEffectItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			VisualNovelScreenEffectItem visualNovelScreenEffectItem = _003C_003E4__this;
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
						goto IL_0101;
					}
					visualNovelScreenEffectItem.IsClosing = true;
					val2 = visualNovelScreenEffectItem.Initialized.Task;
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayCloseAsync_003Ed__19>(ref val, ref this);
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
				if (!visualNovelScreenEffectItem.IsDisposed)
				{
					visualNovelScreenEffectItem.SequencePlayer?.StopCurrentSequence();
					val2 = visualNovelScreenEffectItem.PlaySequenceAsync("Close", visualNovelScreenEffectItem.CompleteClose);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayCloseAsync_003Ed__19>(ref val, ref this);
						return;
					}
					goto IL_0101;
				}
				goto end_IL_000e;
				IL_0101:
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

	private readonly UniTaskCompletionSource Initialized = new UniTaskCompletionSource();

	private UniTask PrepareTask = UniTask.CompletedTask;

	private LevelSequencePlayer? SequencePlayer;

	private float PlaybackRate = 1f;

	private bool IsPaused;

	private bool IsClosing;

	private bool IsDisposed;

	private bool CompleteStart;

	private bool CompleteClose;

	public string Path { get; }

	public VisualNovelScreenEffectItem(string path)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected Obj, but got Unknown
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		Path = path;
	}

	public UniTask PrepareAsync(UUIItem parentItem)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		UniTask val = CreateByPathAsync(Path, parentItem);
		PrepareTask = val.Preserve();
		return PrepareTask;
	}

	[AsyncStateMachine(typeof(_003CInitializeAsync_003Ed__14))]
	public UniTask InitializeAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitializeAsync_003Ed__14 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitializeAsync_003Ed__14>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		if (!IsDisposed && RootItem != null)
		{
			SequencePlayer = new LevelSequencePlayer(RootItem);
			SequencePlayer.BindSequenceStartEvent(OnSequenceStarted);
		}
	}

	protected override void OnBeforeDestroy()
	{
		ClearPlayback();
	}

	private void ClearPlayback()
	{
		IsDisposed = true;
		Initialized.TrySetResult();
		LevelSequencePlayer? sequencePlayer = SequencePlayer;
		SequencePlayer = null;
		sequencePlayer?.Clear();
	}

	public UniTask PlayStartAsync()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		if (IsDisposed || IsClosing)
		{
			return UniTask.CompletedTask;
		}
		return PlaySequenceAsync("Start", CompleteStart);
	}

	[AsyncStateMachine(typeof(_003CPlayCloseAsync_003Ed__19))]
	public UniTask PlayCloseAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayCloseAsync_003Ed__19 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayCloseAsync_003Ed__19>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void Complete()
	{
		if (IsClosing)
		{
			CompleteClose = true;
		}
		else
		{
			CompleteStart = true;
		}
		SequencePlayer?.StopCurrentSequence(needEvent: true, toLastFrame: true);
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

	public void Dispose()
	{
		if (!IsDisposed)
		{
			ClearPlayback();
			SetUiActive(visibility: false);
			Destroy();
		}
	}

	private UniTask PlaySequenceAsync(string sequenceName, bool complete)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		if (SequencePlayer == null)
		{
			return UniTask.CompletedTask;
		}
		CustomPromise<bool> stopPromise = new CustomPromise<bool>();
		return SequencePlayer.PlaySequenceAsync(sequenceName, stopPromise, blockClick: false, playReverse: false, PlaybackRate, complete);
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
		AUIBaseActor? rootActor = RootActor;
		object obj;
		if (rootActor == null)
		{
			obj = null;
		}
		else
		{
			ALevelSequenceActor sequencePlayerByKey = rootActor.GetSequencePlayerByKey(sequenceName);
			obj = ((sequencePlayerByKey != null) ? sequencePlayerByKey.SequencePlayer : null);
		}
		if (obj != null)
		{
			((UMovieSceneSequencePlayer)obj).SetPlayRate(PlaybackRate);
		}
	}
}
