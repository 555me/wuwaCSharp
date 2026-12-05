using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Aki.TDConfigMgr.Action;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace CSharpScript.Game.Module.VisualNovel.Action;

public sealed class VisualNovelTextAction : VisualNovelAction
{
	private enum EPhase
	{
		None,
		Delaying,
		Typing,
		WaitingForInput,
		PlayingEndPerformances,
		Choosing
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCompleteClickProtectionAsync_003Ed__24 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public VisualNovelDelayAction clickProtection;

		public VisualNovelTextAction _003C_003E4__this;

		public UniTaskCompletionSource completion;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			VisualNovelTextAction visualNovelTextAction = _003C_003E4__this;
			try
			{
				Awaiter<bool> val2;
				if (num != 0)
				{
					UniTask val = clickProtection.ExecuteAsync();
					val2 = val.SuppressCancellationThrow().GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CCompleteClickProtectionAsync_003Ed__24>(ref val2, ref this);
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
				if (visualNovelTextAction.ClickProtection == clickProtection)
				{
					clickProtection.Release();
					visualNovelTextAction.ClickProtection = null;
					visualNovelTextAction.ClickProtectionCompletion = null;
					completion.TrySetResult();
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
	private struct _003CExecuteCoreAsync_003Ed__17 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public VisualNovelTextAction _003C_003E4__this;

		private VisualNovelAction _003CstartPerformances_003E5__2;

		private UniTask _003CstartTask_003E5__3;

		private bool _003CplayedRecordedVoice_003E5__4;

		private Awaiter _003C_003Eu__1;

		private VisualNovelShowChoicesAction _003CshowChoices_003E5__5;

		private void MoveNext()
		{
			//IL_0611: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_02af: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_02bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0311: Unknown result type (might be due to invalid IL or missing references)
			//IL_0316: Unknown result type (might be due to invalid IL or missing references)
			//IL_031e: Unknown result type (might be due to invalid IL or missing references)
			//IL_03c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_03ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_03d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0433: Unknown result type (might be due to invalid IL or missing references)
			//IL_0438: Unknown result type (might be due to invalid IL or missing references)
			//IL_0440: Unknown result type (might be due to invalid IL or missing references)
			//IL_04da: Unknown result type (might be due to invalid IL or missing references)
			//IL_04df: Unknown result type (might be due to invalid IL or missing references)
			//IL_04e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_05a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_05a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_05b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_02d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_02d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_02dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_02e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_03fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_0403: Unknown result type (might be due to invalid IL or missing references)
			//IL_0486: Unknown result type (might be due to invalid IL or missing references)
			//IL_048b: Unknown result type (might be due to invalid IL or missing references)
			//IL_015e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0163: Unknown result type (might be due to invalid IL or missing references)
			//IL_0169: Unknown result type (might be due to invalid IL or missing references)
			//IL_016e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0253: Unknown result type (might be due to invalid IL or missing references)
			//IL_0258: Unknown result type (might be due to invalid IL or missing references)
			//IL_02f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_02f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0418: Unknown result type (might be due to invalid IL or missing references)
			//IL_041a: Unknown result type (might be due to invalid IL or missing references)
			//IL_04a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_04aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_0565: Unknown result type (might be due to invalid IL or missing references)
			//IL_056a: Unknown result type (might be due to invalid IL or missing references)
			//IL_056e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0573: Unknown result type (might be due to invalid IL or missing references)
			//IL_0187: Unknown result type (might be due to invalid IL or missing references)
			//IL_018c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_0376: Unknown result type (might be due to invalid IL or missing references)
			//IL_037b: Unknown result type (might be due to invalid IL or missing references)
			//IL_04bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_04c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0588: Unknown result type (might be due to invalid IL or missing references)
			//IL_058a: Unknown result type (might be due to invalid IL or missing references)
			//IL_063b: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_027a: Unknown result type (might be due to invalid IL or missing references)
			//IL_027f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0394: Unknown result type (might be due to invalid IL or missing references)
			//IL_0399: Unknown result type (might be due to invalid IL or missing references)
			//IL_0294: Unknown result type (might be due to invalid IL or missing references)
			//IL_0296: Unknown result type (might be due to invalid IL or missing references)
			//IL_03ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_03b0: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			VisualNovelTextAction visualNovelTextAction = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				VisualNovelDelayAction visualNovelDelayAction;
				UniTask val3;
				VisualNovelWaitInputAction visualNovelWaitInputAction;
				UniTask val4;
				VisualNovelShowTextAction visualNovelShowTextAction;
				VisualNovelAudioEvent visualNovelAudioEvent;
				UniTask val5;
				VisualNovelAction visualNovelAction;
				UniTask val6;
				switch (num)
				{
				default:
				{
					visualNovelTextAction.StartClickProtection();
					IVisualNovelCgBase cgConfig = visualNovelTextAction.Item.CgConfig;
					if (cgConfig != null)
					{
						visualNovelTextAction.CgAction = new VisualNovelCgAction(visualNovelTextAction.Context, cgConfig);
						val2 = visualNovelTextAction.CgAction.ExecuteAsync();
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CExecuteCoreAsync_003Ed__17>(ref val, ref this);
							return;
						}
						goto IL_00bb;
					}
					goto IL_00c2;
				}
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00bb;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01d8;
				case 2:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_02cb;
				case 3:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_032d;
				case 4:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_03e5;
				case 5:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_044f;
				case 6:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_04f6;
				case 7:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_05bf;
					}
					IL_02cb:
					val.GetResult();
					val2 = visualNovelTextAction.WaitForClickProtectionAsync();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 3);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CExecuteCoreAsync_003Ed__17>(ref val, ref this);
						return;
					}
					goto IL_032d;
					IL_03e5:
					val.GetResult();
					_003CstartPerformances_003E5__2.TryComplete();
					val = _003CstartTask_003E5__3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 5);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CExecuteCoreAsync_003Ed__17>(ref val, ref this);
						return;
					}
					goto IL_044f;
					IL_00bb:
					val.GetResult();
					goto IL_00c2;
					IL_00c2:
					visualNovelTextAction.Context.SetCurrentSpeaker(visualNovelTextAction.Item.SpeakerId);
					visualNovelTextAction.Context.Player.RefreshCharacterSpeakingState();
					visualNovelTextAction.Context.Player.SetDialogueVisible(visualNovelTextAction.DialogueDelay <= 0f);
					_003CstartPerformances_003E5__2 = visualNovelTextAction.Context.ActionCenter.Create(visualNovelTextAction.Context, visualNovelTextAction.Item, isStart: true);
					visualNovelDelayAction = new VisualNovelDelayAction(visualNovelTextAction.Context, visualNovelTextAction.DialogueDelay);
					visualNovelTextAction.StartPerformances = _003CstartPerformances_003E5__2;
					visualNovelTextAction.Delay = visualNovelDelayAction;
					visualNovelTextAction.Phase = EPhase.Delaying;
					_003CstartTask_003E5__3 = _003CstartPerformances_003E5__2.ExecuteAsync();
					val3 = visualNovelDelayAction.ExecuteAsync();
					if (visualNovelTextAction.Context.PlaybackMode == EVisualNovelPlaybackMode.Skip)
					{
						visualNovelDelayAction.TryComplete();
					}
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CExecuteCoreAsync_003Ed__17>(ref val, ref this);
						return;
					}
					goto IL_01d8;
					IL_032d:
					val.GetResult();
					visualNovelWaitInputAction = (visualNovelTextAction.WaitInput = new VisualNovelWaitInputAction(visualNovelTextAction.Context, _003CplayedRecordedVoice_003E5__4 ? ((float?)null) : new float?(visualNovelTextAction.Context.NoVoiceEndWaitTime)));
					visualNovelTextAction.Phase = EPhase.WaitingForInput;
					val4 = visualNovelWaitInputAction.ExecuteAsync();
					if (visualNovelTextAction.Context.PlaybackMode == EVisualNovelPlaybackMode.Skip)
					{
						visualNovelTextAction.TryCompleteWaitingPhase();
					}
					val = val4.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 4);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CExecuteCoreAsync_003Ed__17>(ref val, ref this);
						return;
					}
					goto IL_03e5;
					IL_04f6:
					val.GetResult();
					if (visualNovelTextAction.Item.Options.Count > 0)
					{
						visualNovelTextAction.Phase = EPhase.Choosing;
						_003CshowChoices_003E5__5 = new VisualNovelShowChoicesAction(visualNovelTextAction.Context, visualNovelTextAction.Item);
						visualNovelTextAction.ShowChoices = _003CshowChoices_003E5__5;
						_003CshowChoices_003E5__5.SetPlaybackRate(visualNovelTextAction.PlaybackRate);
						_003CshowChoices_003E5__5.SetPaused(visualNovelTextAction.IsPaused);
						val2 = _003CshowChoices_003E5__5.ExecuteAsync();
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 7);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CExecuteCoreAsync_003Ed__17>(ref val, ref this);
							return;
						}
						goto IL_05bf;
					}
					visualNovelTextAction.Context.Player.ContinueDialogue();
					break;
					IL_05bf:
					val.GetResult();
					_003CshowChoices_003E5__5.Release();
					visualNovelTextAction.ShowChoices = null;
					_003CshowChoices_003E5__5 = null;
					break;
					IL_01d8:
					val.GetResult();
					visualNovelTextAction.Context.Player.SetDialogueVisible(visible: true);
					visualNovelTextAction.Phase = EPhase.Typing;
					visualNovelShowTextAction = (visualNovelTextAction.ShowText = new VisualNovelShowTextAction(visualNovelTextAction.Context, visualNovelTextAction.Item));
					visualNovelAudioEvent = visualNovelTextAction.Context.Audio.PlayVoice(visualNovelTextAction.Item, out _003CplayedRecordedVoice_003E5__4);
					if (visualNovelAudioEvent != null)
					{
						visualNovelTextAction.Context.Player.SetCharacterVoice(visualNovelTextAction.Context.CurrentAvgTalkerId, visualNovelAudioEvent);
					}
					val5 = visualNovelShowTextAction.ExecuteAsync();
					if (visualNovelTextAction.Context.PlaybackMode == EVisualNovelPlaybackMode.Skip || visualNovelTextAction.CompleteTextImmediately)
					{
						visualNovelShowTextAction.TryComplete();
					}
					val = val5.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CExecuteCoreAsync_003Ed__17>(ref val, ref this);
						return;
					}
					goto IL_02cb;
					IL_044f:
					val.GetResult();
					visualNovelAction = (visualNovelTextAction.EndPerformances = visualNovelTextAction.Context.ActionCenter.Create(visualNovelTextAction.Context, visualNovelTextAction.Item, isStart: false));
					visualNovelTextAction.Phase = EPhase.PlayingEndPerformances;
					val6 = visualNovelAction.ExecuteAsync();
					if (visualNovelTextAction.Context.PlaybackMode == EVisualNovelPlaybackMode.Skip)
					{
						visualNovelAction.TryComplete();
					}
					val = val6.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 6);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CExecuteCoreAsync_003Ed__17>(ref val, ref this);
						return;
					}
					goto IL_04f6;
				}
				visualNovelTextAction.Phase = EPhase.None;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CstartPerformances_003E5__2 = null;
				_003CstartTask_003E5__3 = default;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CstartPerformances_003E5__2 = null;
			_003CstartTask_003E5__3 = default;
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
	private struct _003CWaitForClickProtectionAsync_003Ed__23 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public VisualNovelTextAction _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			VisualNovelTextAction visualNovelTextAction = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0070;
				}
				UniTaskCompletionSource clickProtectionCompletion = visualNovelTextAction.ClickProtectionCompletion;
				if (clickProtectionCompletion != null)
				{
					UniTask task = clickProtectionCompletion.Task;
					val = task.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CWaitForClickProtectionAsync_003Ed__23>(ref val, ref this);
						return;
					}
					goto IL_0070;
				}
				goto end_IL_000e;
				IL_0070:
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

	private readonly VisualNovelItem Item;

	private readonly float DialogueDelay;

	private readonly float ClickProtectionTime;

	private readonly bool ClickShowFull;

	private VisualNovelDelayAction? ClickProtection;

	private UniTaskCompletionSource? ClickProtectionCompletion;

	private VisualNovelAction? StartPerformances;

	private VisualNovelCgAction? CgAction;

	private VisualNovelDelayAction? Delay;

	private VisualNovelShowTextAction? ShowText;

	private VisualNovelWaitInputAction? WaitInput;

	private VisualNovelAction? EndPerformances;

	private VisualNovelShowChoicesAction? ShowChoices;

	private EPhase Phase;

	private bool CompleteTextImmediately;

	public VisualNovelTextAction(VisualNovelContext context, VisualNovelItem item)
		: base(context)
	{
		Item = item;
		DialogueDelay = item.DialogueDelay;
		ClickProtectionTime = item.ClickProtectionTime;
		ClickShowFull = item.ClickShowFull;
	}

	[AsyncStateMachine(typeof(_003CExecuteCoreAsync_003Ed__17))]
	protected override UniTask ExecuteCoreAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CExecuteCoreAsync_003Ed__17 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CExecuteCoreAsync_003Ed__17>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public override void SetPlaybackRate(float playbackRate)
	{
		base.SetPlaybackRate(playbackRate);
		ClickProtection?.SetPlaybackRate(PlaybackRate);
		StartPerformances?.SetPlaybackRate(PlaybackRate);
		Delay?.SetPlaybackRate(PlaybackRate);
		ShowText?.SetPlaybackRate(PlaybackRate);
		WaitInput?.SetPlaybackRate(PlaybackRate);
		EndPerformances?.SetPlaybackRate(PlaybackRate);
		ShowChoices?.SetPlaybackRate(PlaybackRate);
	}

	public override void SetPaused(bool paused)
	{
		base.SetPaused(paused);
		ClickProtection?.SetPaused(paused);
		StartPerformances?.SetPaused(paused);
		Delay?.SetPaused(paused);
		ShowText?.SetPaused(paused);
		WaitInput?.SetPaused(paused);
		EndPerformances?.SetPaused(paused);
		ShowChoices?.SetPaused(paused);
	}

	public override bool TryComplete()
	{
		if (ClickProtection != null && Context.PlaybackMode != EVisualNovelPlaybackMode.Skip)
		{
			return false;
		}
		ClickProtection?.TryComplete();
		return Phase switch
		{
			EPhase.Delaying => TryCompleteDelayPhase(), 
			EPhase.Typing => TryCompleteTypingPhase(), 
			EPhase.WaitingForInput => TryCompleteWaitingPhase(), 
			EPhase.PlayingEndPerformances => EndPerformances?.TryComplete() ?? false, 
			EPhase.Choosing => ShowChoices?.TryComplete() ?? false, 
			_ => false, 
		};
	}

	internal override void Release()
	{
		Release(ClickProtection);
		UniTaskCompletionSource? clickProtectionCompletion = ClickProtectionCompletion;
		if (clickProtectionCompletion != null)
		{
			clickProtectionCompletion.TrySetCanceled(default(CancellationToken));
		}
		Release(StartPerformances);
		Release(CgAction);
		CgAction = null;
		Release(Delay);
		Release(ShowText);
		Release(WaitInput);
		Release(EndPerformances);
		Release(ShowChoices);
		ClickProtection = null;
		ClickProtectionCompletion = null;
		StartPerformances = null;
		Delay = null;
		ShowText = null;
		WaitInput = null;
		EndPerformances = null;
		ShowChoices = null;
		Phase = EPhase.None;
		CompleteTextImmediately = false;
	}

	private void StartClickProtection()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Expected Obj, but got Unknown
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		if (!(ClickProtectionTime <= 0f))
		{
			VisualNovelDelayAction visualNovelDelayAction = new VisualNovelDelayAction(Context, ClickProtectionTime);
			UniTaskCompletionSource val = new UniTaskCompletionSource();
			ClickProtection = visualNovelDelayAction;
			ClickProtectionCompletion = val;
			visualNovelDelayAction.SetPlaybackRate(PlaybackRate);
			visualNovelDelayAction.SetPaused(IsPaused);
			UniTaskExtensions.Forget(CompleteClickProtectionAsync(visualNovelDelayAction, val));
		}
	}

	[AsyncStateMachine(typeof(_003CWaitForClickProtectionAsync_003Ed__23))]
	private UniTask WaitForClickProtectionAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CWaitForClickProtectionAsync_003Ed__23 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CWaitForClickProtectionAsync_003Ed__23>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCompleteClickProtectionAsync_003Ed__24))]
	private UniTask CompleteClickProtectionAsync(VisualNovelDelayAction clickProtection, UniTaskCompletionSource completion)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CCompleteClickProtectionAsync_003Ed__24 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.clickProtection = clickProtection;
		obj.completion = completion;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCompleteClickProtectionAsync_003Ed__24>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private bool TryCompleteWaitingPhase()
	{
		bool result = WaitInput?.TryComplete() ?? false;
		VisualNovelAction? startPerformances = StartPerformances;
		if (startPerformances != null && startPerformances.TryComplete())
		{
			result = true;
		}
		return result;
	}

	private bool TryCompleteTypingPhase()
	{
		if (ClickShowFull || Context.PlaybackMode == EVisualNovelPlaybackMode.Skip)
		{
			return ShowText?.TryComplete() ?? false;
		}
		return false;
	}

	private bool TryCompleteDelayPhase()
	{
		if (!ClickShowFull && Context.PlaybackMode != EVisualNovelPlaybackMode.Skip)
		{
			return false;
		}
		CompleteTextImmediately = true;
		return Delay?.TryComplete() ?? false;
	}

	private void Release(VisualNovelAction? action)
	{
		action?.Release();
	}
}
