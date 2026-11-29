using System;
using Cysharp.Threading.Tasks;

namespace CSharpScript.Game.Module.VisualNovel.Action;

public sealed class VisualNovelDelayAction : VisualNovelAction
{
	private readonly float Duration;

	private TimerHandle? Timer;

	private UniTaskCompletionSource? Completion;

	public VisualNovelDelayAction(VisualNovelContext context, float duration)
		: base(context)
	{
		Duration = Math.Max(duration, 0f);
	}

	protected override UniTask ExecuteCoreAsync()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Expected Obj, but got Unknown
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Expected Obj, but got Unknown
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		if (Duration <= 0f)
		{
			return UniTask.CompletedTask;
		}
		Completion = new UniTaskCompletionSource();
		Timer = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
		{
			Complete(removeTimer: false);
		}), Math.Max(Duration * 1000f, 20f), (Stat)null, "VisualNovelDelayAction", true, PlaybackRate);
		if (IsPaused)
		{
			TimerHandle? timer = Timer;
			if (timer != null)
			{
				timer.Pause();
			}
		}
		if (Timer != null)
		{
			return Completion.Task;
		}
		UniTaskCompletionSource? completion = Completion;
		Completion = null;
		completion.TrySetResult();
		return UniTask.CompletedTask;
	}

	public override void SetPlaybackRate(float playbackRate)
	{
		base.SetPlaybackRate(playbackRate);
		TimerHandle? timer = Timer;
		if (timer != null)
		{
			timer.ChangeDilation(PlaybackRate);
		}
	}

	public override void SetPaused(bool paused)
	{
		base.SetPaused(paused);
		if (Timer != null && Timer.IsPause() != paused)
		{
			if (paused)
			{
				Timer.Pause();
			}
			else
			{
				Timer.Resume();
			}
		}
	}

	public override bool TryComplete()
	{
		if (Completion == null)
		{
			return false;
		}
		Complete(removeTimer: true);
		return true;
	}

	internal override void Release()
	{
		Complete(removeTimer: true);
	}

	private void Complete(bool removeTimer)
	{
		TimerHandle timer = Timer;
		UniTaskCompletionSource? completion = Completion;
		Timer = null;
		Completion = null;
		if (removeTimer && timer != null && timer.Valid())
		{
			timer.Remove();
		}
		if (completion != null)
		{
			completion.TrySetResult();
		}
	}
}
