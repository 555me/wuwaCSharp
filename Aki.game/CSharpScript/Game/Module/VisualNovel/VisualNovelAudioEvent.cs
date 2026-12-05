using System;
using Cysharp.Threading.Tasks;
using UnrealEngine;

namespace CSharpScript.Game.Module.VisualNovel;

public sealed class VisualNovelAudioEvent
{
	private readonly string EventName;

	private readonly float FadeOutTime;

	private readonly string ExternalSourceName;

	private readonly string ExternalSourceMediaName;

	private readonly bool CompleteByDuration;

	private SpineMouthAnimation? MouthAnimation;

	private readonly Action<VisualNovelAudioEvent> OnCompleted;

	private readonly UniTaskCompletionSource CompletionSource = new UniTaskCompletionSource();

	private readonly UniTaskCompletionSource StartedSource = new UniTaskCompletionSource();

	private TimerHandle? DurationTimer;

	private int Handle;

	private float PlaybackRate = 1f;

	private bool IsPaused;

	public UniTask Completion
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			return CompletionSource.Task;
		}
	}

	public UniTask Started
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			return StartedSource.Task;
		}
	}

	public bool IsCompleted { get; private set; }

	public VisualNovelAudioEvent(string eventName, float fadeOutTime, Action<VisualNovelAudioEvent> onCompleted, string externalSourceName = "", string externalSourceMediaName = "", bool completeByDuration = true, SpineMouthAnimation? mouthAnimation = null)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected Obj, but got Unknown
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Expected Obj, but got Unknown
		EventName = eventName;
		FadeOutTime = fadeOutTime;
		OnCompleted = onCompleted;
		ExternalSourceName = externalSourceName;
		ExternalSourceMediaName = externalSourceMediaName;
		CompleteByDuration = completeByDuration;
		MouthAnimation = mouthAnimation;
	}

	public bool HasMouthAnimation()
	{
		return MouthAnimation != null;
	}

	public EVisualNovelMouthShape GetMouthShape()
	{
		if (IsCompleted || MouthAnimation == null)
		{
			return EVisualNovelMouthShape.Closed;
		}
		int? sourcePlayPosition = AudioSystem.Instance.GetSourcePlayPosition(Handle, false);
		if (!sourcePlayPosition.HasValue)
		{
			return EVisualNovelMouthShape.Closed;
		}
		return MouthAnimation.GetShape(sourcePlayPosition.Value);
	}

	public bool Play()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		PostEventArgs value = new PostEventArgs
		{
			CallbackMask = (ECallbackMask)9,
			CallbackHandler = OnAudioCallback,
			ExternalSourceName = ExternalSourceName,
			ExternalSourceMediaName = ExternalSourceMediaName
		};
		Handle = AudioSystem.Instance.PostEvent(EventName, (AActor)null, (Nullable)value);
		if (Handle > 0)
		{
			return true;
		}
		Complete();
		return false;
	}

	public void SetPlaybackRate(float playbackRate)
	{
		PlaybackRate = playbackRate;
		TimerHandle? durationTimer = DurationTimer;
		if (durationTimer != null)
		{
			durationTimer.ChangeDilation(PlaybackRate);
		}
	}

	public void SetPaused(bool paused)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		if (IsPaused == paused)
		{
			return;
		}
		IsPaused = paused;
		if (Handle > 0)
		{
			ExecuteActionArgs value = new ExecuteActionArgs
			{
				TransitionDuration = 0
			};
			AudioSystem.Instance.ExecuteAction(Handle, (EAudioActionType)(paused ? 1 : 2), (Nullable)value);
		}
		if (DurationTimer != null && DurationTimer.IsPause() != paused)
		{
			if (paused)
			{
				DurationTimer.Pause();
			}
			else
			{
				DurationTimer.Resume();
			}
		}
	}

	public void Stop()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		if (!IsCompleted)
		{
			if (Handle > 0)
			{
				ExecuteActionArgs value = new ExecuteActionArgs
				{
					TransitionDuration = (int)(FadeOutTime * 1000f)
				};
				AudioSystem.Instance.ExecuteAction(Handle, (EAudioActionType)0, (Nullable)value);
			}
			Complete();
		}
	}

	private void OnAudioCallback(EAkCallbackType callbackType, UAkCallbackInfo? callbackInfo)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Invalid comparison between Unknown and I4
		if (IsCompleted)
		{
			return;
		}
		if ((int)callbackType == 0)
		{
			Complete();
		}
		else
		{
			if ((int)callbackType != 3)
			{
				return;
			}
			StartedSource.TrySetResult();
			if (CompleteByDuration)
			{
				UAkDurationCallbackInfo val = (UAkDurationCallbackInfo)(object)((callbackInfo is UAkDurationCallbackInfo) ? callbackInfo : null);
				if (val != null)
				{
					StartDurationTimer(val.Duration);
				}
			}
		}
	}

	private void StartDurationTimer(float duration)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Expected Obj, but got Unknown
		if (duration <= 0f || DurationTimer != null)
		{
			return;
		}
		DurationTimer = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
		{
			Stop();
		}), Math.Max(duration, 20f), (Stat)null, "VisualNovelAudioEvent", true, PlaybackRate);
		if (IsPaused)
		{
			TimerHandle? durationTimer = DurationTimer;
			if (durationTimer != null)
			{
				durationTimer.Pause();
			}
		}
	}

	private void Complete()
	{
		if (!IsCompleted)
		{
			IsCompleted = true;
			MouthAnimation = null;
			StartedSource.TrySetResult();
			TimerHandle? durationTimer = DurationTimer;
			if (durationTimer != null && durationTimer.Valid())
			{
				DurationTimer.Remove();
			}
			DurationTimer = null;
			CompletionSource.TrySetResult();
			OnCompleted(this);
		}
	}
}
