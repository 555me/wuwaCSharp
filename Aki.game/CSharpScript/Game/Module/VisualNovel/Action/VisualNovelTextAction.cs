using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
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

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			VisualNovelTextAction visualNovelTextAction = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = clickProtection.ExecuteAsync();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCompleteClickProtectionAsync_003Ed__24>(ref val2, ref this);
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
			//IL_0623: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01db: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_0323: Unknown result type (might be due to invalid IL or missing references)
			//IL_0328: Unknown result type (might be due to invalid IL or missing references)
			//IL_0330: Unknown result type (might be due to invalid IL or missing references)
			//IL_03db: Unknown result type (might be due to invalid IL or missing references)
			//IL_03e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_03e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0445: Unknown result type (might be due to invalid IL or missing references)
			//IL_044a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0452: Unknown result type (might be due to invalid IL or missing references)
			//IL_04ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_04f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_04f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_05b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_05ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_05c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_02e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_02f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_0410: Unknown result type (might be due to invalid IL or missing references)
			//IL_0415: Unknown result type (might be due to invalid IL or missing references)
			//IL_0498: Unknown result type (might be due to invalid IL or missing references)
			//IL_049d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0265: Unknown result type (might be due to invalid IL or missing references)
			//IL_026a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0308: Unknown result type (might be due to invalid IL or missing references)
			//IL_030a: Unknown result type (might be due to invalid IL or missing references)
			//IL_042a: Unknown result type (might be due to invalid IL or missing references)
			//IL_042c: Unknown result type (might be due to invalid IL or missing references)
			//IL_04b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_04bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0577: Unknown result type (might be due to invalid IL or missing references)
			//IL_057c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0580: Unknown result type (might be due to invalid IL or missing references)
			//IL_0585: Unknown result type (might be due to invalid IL or missing references)
			//IL_0170: Unknown result type (might be due to invalid IL or missing references)
			//IL_0175: Unknown result type (might be due to invalid IL or missing references)
			//IL_017b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0180: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_0388: Unknown result type (might be due to invalid IL or missing references)
			//IL_038d: Unknown result type (might be due to invalid IL or missing references)
			//IL_04d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_04d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_059a: Unknown result type (might be due to invalid IL or missing references)
			//IL_059c: Unknown result type (might be due to invalid IL or missing references)
			//IL_064d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0199: Unknown result type (might be due to invalid IL or missing references)
			//IL_019e: Unknown result type (might be due to invalid IL or missing references)
			//IL_028c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0291: Unknown result type (might be due to invalid IL or missing references)
			//IL_03a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_03ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_03c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_03c2: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			VisualNovelTextAction visualNovelTextAction = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				VisualNovelAction visualNovelAction;
				UniTask val3;
				VisualNovelWaitInputAction visualNovelWaitInputAction;
				UniTask val5;
				VisualNovelShowTextAction visualNovelShowTextAction;
				VisualNovelAudioEvent visualNovelAudioEvent;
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
					goto IL_01ea;
				case 2:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_02dd;
				case 3:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_033f;
				case 4:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_03f7;
				case 5:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0461;
				case 6:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0508;
				case 7:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_05d1;
					}
					IL_0461:
					val.GetResult();
					visualNovelAction = (visualNovelTextAction.EndPerformances = visualNovelTextAction.Context.ActionCenter.Create(visualNovelTextAction.Context, visualNovelTextAction.Item, isStart: false));
					visualNovelTextAction.Phase = EPhase.PlayingEndPerformances;
					val3 = visualNovelAction.ExecuteAsync();
					if (visualNovelTextAction.Context.PlaybackMode == EVisualNovelPlaybackMode.Skip)
					{
						visualNovelAction.TryComplete();
					}
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 6);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CExecuteCoreAsync_003Ed__17>(ref val, ref this);
						return;
					}
					goto IL_0508;
					IL_02dd:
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
					goto IL_033f;
					IL_00bb:
					val.GetResult();
					goto IL_00c2;
					IL_00c2:
					if (!visualNovelTextAction.Context.IsStopped)
					{
						visualNovelTextAction.Context.SetCurrentSpeaker(visualNovelTextAction.Item.SpeakerId);
						visualNovelTextAction.Context.Player.RefreshCharacterSpeakingState();
						visualNovelTextAction.Context.Player.SetDialogueVisible(visualNovelTextAction.DialogueDelay <= 0f);
						_003CstartPerformances_003E5__2 = visualNovelTextAction.Context.ActionCenter.Create(visualNovelTextAction.Context, visualNovelTextAction.Item, isStart: true);
						VisualNovelDelayAction visualNovelDelayAction = new VisualNovelDelayAction(visualNovelTextAction.Context, visualNovelTextAction.DialogueDelay);
						visualNovelTextAction.StartPerformances = _003CstartPerformances_003E5__2;
						visualNovelTextAction.Delay = visualNovelDelayAction;
						visualNovelTextAction.Phase = EPhase.Delaying;
						_003CstartTask_003E5__3 = _003CstartPerformances_003E5__2.ExecuteAsync();
						UniTask val4 = visualNovelDelayAction.ExecuteAsync();
						if (visualNovelTextAction.Context.PlaybackMode == EVisualNovelPlaybackMode.Skip)
						{
							visualNovelDelayAction.TryComplete();
						}
						val = val4.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CExecuteCoreAsync_003Ed__17>(ref val, ref this);
							return;
						}
						goto IL_01ea;
					}
					goto end_IL_000e;
					IL_03f7:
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
					goto IL_0461;
					IL_033f:
					val.GetResult();
					visualNovelWaitInputAction = (visualNovelTextAction.WaitInput = new VisualNovelWaitInputAction(visualNovelTextAction.Context, _003CplayedRecordedVoice_003E5__4 ? ((float?)null) : new float?(visualNovelTextAction.Context.NoVoiceEndWaitTime)));
					visualNovelTextAction.Phase = EPhase.WaitingForInput;
					val5 = visualNovelWaitInputAction.ExecuteAsync();
					if (visualNovelTextAction.Context.PlaybackMode == EVisualNovelPlaybackMode.Skip)
					{
						visualNovelTextAction.TryCompleteWaitingPhase();
					}
					val = val5.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 4);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CExecuteCoreAsync_003Ed__17>(ref val, ref this);
						return;
					}
					goto IL_03f7;
					IL_0508:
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
						goto IL_05d1;
					}
					visualNovelTextAction.Context.Player.ContinueDialogue();
					break;
					IL_05d1:
					val.GetResult();
					_003CshowChoices_003E5__5.Release();
					visualNovelTextAction.ShowChoices = null;
					_003CshowChoices_003E5__5 = null;
					break;
					IL_01ea:
					val.GetResult();
					visualNovelTextAction.Context.Player.SetDialogueVisible(visible: true);
					visualNovelTextAction.Phase = EPhase.Typing;
					visualNovelShowTextAction = (visualNovelTextAction.ShowText = new VisualNovelShowTextAction(visualNovelTextAction.Context, visualNovelTextAction.Item));
					visualNovelAudioEvent = visualNovelTextAction.Context.Audio.PlayVoice(visualNovelTextAction.Item, out _003CplayedRecordedVoice_003E5__4);
					if (visualNovelAudioEvent != null)
					{
						visualNovelTextAction.Context.Player.SetCharacterVoice(visualNovelTextAction.Context.CurrentAvgTalkerId, visualNovelAudioEvent);
					}
					val6 = visualNovelShowTextAction.ExecuteAsync();
					if (visualNovelTextAction.Context.PlaybackMode == EVisualNovelPlaybackMode.Skip || visualNovelTextAction.CompleteTextImmediately)
					{
						visualNovelShowTextAction.TryComplete();
					}
					val = val6.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CExecuteCoreAsync_003Ed__17>(ref val, ref this);
						return;
					}
					goto IL_02dd;
				}
				visualNovelTextAction.Phase = EPhase.None;
				end_IL_000e:;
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
			clickProtectionCompletion.TrySetResult();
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
