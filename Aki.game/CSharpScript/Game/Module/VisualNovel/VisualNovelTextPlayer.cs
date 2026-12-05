using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Plot;
using CSharpScript.Game.Module.Plot.PlotView.PlotComponent;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.VisualNovel;

public sealed class VisualNovelTextPlayer
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CPlayAsync_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public VisualNovelTextPlayer _003C_003E4__this;

		public string content;

		public EVisualNovelPlaybackMode playbackMode;

		private UniTaskCompletionSource _003Cpromise_003E5__2;

		private ULTweener _003Ctweener_003E5__3;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00db: Expected Obj, but got Unknown
			//IL_0168: Unknown result type (might be due to invalid IL or missing references)
			//IL_016d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0171: Unknown result type (might be due to invalid IL or missing references)
			//IL_0176: Unknown result type (might be due to invalid IL or missing references)
			//IL_018b: Unknown result type (might be due to invalid IL or missing references)
			//IL_018d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			VisualNovelTextPlayer visualNovelTextPlayer = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01c2;
				}
				visualNovelTextPlayer.CompleteTyping();
				visualNovelTextPlayer.TextComponent.SetGameRichText(true);
				visualNovelTextPlayer.TextComponent.SetText(content, true);
				float num2 = Math.Max(PlotModel.Instance.PlotGlobalConfig.TextAnimSpeedLevelC, 1f);
				if (visualNovelTextPlayer.TextScroll != null)
				{
					visualNovelTextPlayer.TextScroll.Stop();
					visualNovelTextPlayer.TextScroll.SetCharReadSpeed(num2);
					visualNovelTextPlayer.TextScroll.PlayNextFrame();
				}
				if (!CanPlay(content, playbackMode))
				{
					visualNovelTextPlayer.JumpToEnd();
				}
				else
				{
					int displayCharLength = visualNovelTextPlayer.TextComponent.GetDisplayCharLength();
					float num3 = ((playbackMode == EVisualNovelPlaybackMode.Skip) ? 0f : ((float)displayCharLength / num2));
					if (!(num3 <= 0f))
					{
						_003Cpromise_003E5__2 = new UniTaskCompletionSource();
						visualNovelTextPlayer.TypingPromise = _003Cpromise_003E5__2;
						visualNovelTextPlayer.TextWriter.SetPlayDuration(num3);
						visualNovelTextPlayer.TextWriter.Play();
						ULGUIPlayTween playTween = visualNovelTextPlayer.TextWriter.GetTweenComponent().GetPlayTween();
						_003Ctweener_003E5__3 = ((playTween != null) ? playTween.GetTweener() : null);
						if (_003Ctweener_003E5__3 == null)
						{
							visualNovelTextPlayer.JumpToEnd();
						}
						else
						{
							visualNovelTextPlayer.CurrentTweener = _003Ctweener_003E5__3;
							_003Ctweener_003E5__3.SetSpeed(visualNovelTextPlayer.PlaybackRate);
							if (visualNovelTextPlayer.IsPaused)
							{
								_003Ctweener_003E5__3.Pause();
							}
						}
						UniTask task = _003Cpromise_003E5__2.Task;
						val = task.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayAsync_003Ed__10>(ref val, ref this);
							return;
						}
						goto IL_01c2;
					}
					visualNovelTextPlayer.JumpToEnd();
				}
				goto end_IL_000e;
				IL_01c2:
				val.GetResult();
				if (visualNovelTextPlayer.CurrentTweener == _003Ctweener_003E5__3)
				{
					visualNovelTextPlayer.CurrentTweener = null;
				}
				if (visualNovelTextPlayer.TypingPromise == _003Cpromise_003E5__2)
				{
					visualNovelTextPlayer.TypingPromise = null;
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cpromise_003E5__2 = null;
				_003Ctweener_003E5__3 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cpromise_003E5__2 = null;
			_003Ctweener_003E5__3 = null;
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

	private readonly UUIText TextComponent;

	private readonly PlotTextWriterComponent TextWriter;

	private readonly PlotTextScrollComponent? TextScroll;

	private ULTweener? CurrentTweener;

	private UniTaskCompletionSource? TypingPromise;

	private float PlaybackRate = 1f;

	private bool IsPaused;

	public bool IsTyping => TypingPromise != null;

	public VisualNovelTextPlayer(UUIText textComponent, PlotTextScrollComponent? textScroll = null)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		TextComponent = textComponent;
		TextScroll = textScroll;
		AActor owner = ((UActorComponent)textComponent).GetOwner();
		UActorComponent componentByClass = owner.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIEffectTextAnimation.StaticClass()));
		UUIEffectTextAnimation textAnimComp = (UUIEffectTextAnimation)(object)((componentByClass is UUIEffectTextAnimation) ? componentByClass : null);
		UActorComponent componentByClass2 = owner.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(ULGUIPlayTweenComponent.StaticClass()));
		ULGUIPlayTweenComponent tweenComp = (ULGUIPlayTweenComponent)(object)((componentByClass2 is ULGUIPlayTweenComponent) ? componentByClass2 : null);
		TextWriter = new PlotTextWriterComponent();
		TextWriter.Init(new PlotTextWriterComponentContext
		{
			TextComponent = textComponent,
			TextAnimComp = textAnimComp,
			TweenComp = tweenComp,
			OnAnimCompleteDelegate = OnTypingFinished,
			OnStopDelegate = OnTypingFinished
		});
		TextScroll?.SetDelayCharNum(PlotComponentUtils.GetTextScrollDelayCharNum());
	}

	[AsyncStateMachine(typeof(_003CPlayAsync_003Ed__10))]
	public UniTask PlayAsync(string content, EVisualNovelPlaybackMode playbackMode)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayAsync_003Ed__10 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.content = content;
		obj.playbackMode = playbackMode;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayAsync_003Ed__10>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void CompleteTyping()
	{
		_ = TypingPromise;
		JumpToEnd();
		OnTypingFinished();
	}

	public void SetPlaybackRate(float playbackRate)
	{
		PlaybackRate = playbackRate;
		ULTweener? currentTweener = CurrentTweener;
		if (currentTweener != null)
		{
			currentTweener.SetSpeed(PlaybackRate);
		}
		TextScroll?.SetPlayRate(PlaybackRate);
	}

	public void SetPaused(bool paused)
	{
		if (IsPaused == paused)
		{
			return;
		}
		IsPaused = paused;
		if (paused)
		{
			TextScroll?.Pause();
		}
		else
		{
			TextScroll?.Resume();
		}
		if (CurrentTweener != null)
		{
			if (paused)
			{
				CurrentTweener.Pause();
			}
			else
			{
				CurrentTweener.Resume();
			}
		}
	}

	public void Destroy()
	{
		CompleteTyping();
		TextWriter.Clear();
	}

	[Conditional("UE_BUILD_DEBUG")]
	[Conditional("UE_BUILD_DEVELOPMENT")]
	private void TraceState(string eventName, string details = "")
	{
		bool flag = ((UnrealObject)TextComponent).IsValid();
		if (flag)
		{
			_ = $"{((UnrealUObject)TextComponent).ObjectIndex}:{((UnrealUObject)TextComponent).ObjectSerialNumber}";
		}
		int num;
		if (flag)
		{
			ULTweener? currentTweener = CurrentTweener;
			if (currentTweener != null && ((UnrealObject)currentTweener).IsValid())
			{
				num = (ULTweenBPLibrary.IsTweening((UObject)(object)TextComponent, CurrentTweener) ? 1 : 0);
				return;
			}
		}
		num = 0;
	}

	private static bool CanPlay(string content, EVisualNovelPlaybackMode playbackMode)
	{
		if (!string.IsNullOrEmpty(content))
		{
			return playbackMode != EVisualNovelPlaybackMode.Skip;
		}
		return false;
	}

	private void JumpToEnd()
	{
		TextWriter.JumpToEnd();
		TextScroll?.JumpToEnd();
	}

	private void OnTypingFinished()
	{
		UniTaskCompletionSource? typingPromise = TypingPromise;
		TypingPromise = null;
		if (typingPromise != null)
		{
			typingPromise.TrySetResult();
		}
	}
}
