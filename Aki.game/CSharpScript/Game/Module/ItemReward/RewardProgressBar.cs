using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.ItemReward;

public class RewardProgressBar : UiPanelBase
{
	private class EChildType
	{
		public const int TitleText = 0;

		public const int ProgressText = 1;

		public const int ProgressBarSprite = 2;
	}

	private const int ANIMATION_LENGTH = 500;

	private float AnimationFromProgress;

	private float AnimationToProgress;

	private float AnimationMaxProgress;

	private float AnimationLength;

	private float? AnimationRemainingTime;

	private List<IRewardProgress> ProgressBarAnimationQueue = new List<IRewardProgress>();

	public RewardProgressBar(AActor rootActor)
	{
		CreateThenShowByActor(rootActor);
	}

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUISprite));
		ComponentRegisterInfos = list;
		BtnBindInfo = new List<(int, Delegate)>();
	}

	public void Clear()
	{
		AnimationRemainingTime = 0f;
		ProgressBarAnimationQueue.Clear();
	}

	public void Refresh(string titleTextId, List<IRewardProgress> progressQueue, float progressAnimationLength = 500f)
	{
		SetTitleText(titleTextId);
		if (progressQueue == null || progressQueue.Count == 0)
		{
			return;
		}
		if (progressAnimationLength <= 0f)
		{
			IRewardProgress rewardProgress = progressQueue[progressQueue.Count - 1];
			if (rewardProgress != null)
			{
				int toProgress = rewardProgress.ToProgress;
				int maxProgress = rewardProgress.MaxProgress;
				SetProgressText(toProgress, maxProgress);
				SetProgressBarPercent(toProgress, maxProgress);
			}
		}
		else
		{
			PlayProgressAnimation(progressQueue, progressAnimationLength);
		}
	}

	public void PlayProgressAnimation(List<IRewardProgress> progressBarAnimationQueue, float progressAnimationLength = 500f)
	{
		ProgressBarAnimationQueue = progressBarAnimationQueue;
		IRewardProgress rewardProgress = ((ProgressBarAnimationQueue.Count > 0) ? ProgressBarAnimationQueue[0] : null);
		if (rewardProgress != null)
		{
			ProgressBarAnimationQueue.RemoveAt(0);
		}
		if (rewardProgress != null)
		{
			int fromProgress = rewardProgress.FromProgress;
			int toProgress = rewardProgress.ToProgress;
			int maxProgress = rewardProgress.MaxProgress;
			SetProgressText(fromProgress, maxProgress);
			SetProgressBarPercent(fromProgress, maxProgress);
			PlayProgressTo(fromProgress, toProgress, maxProgress, progressAnimationLength);
		}
	}

	private void PlayProgressTo(float fromProgress, float toProgress, float maxProgress, float animationLength)
	{
		if (maxProgress < toProgress)
		{
			SetProgressText(toProgress, maxProgress);
			OnProgressBarFinished();
			SetProgressBarPercent(toProgress, maxProgress);
		}
		else
		{
			AnimationLength = animationLength;
			AnimationRemainingTime = animationLength;
			AnimationFromProgress = fromProgress;
			AnimationToProgress = toProgress;
			AnimationMaxProgress = maxProgress;
		}
	}

	public void Tick(float delta)
	{
		if (AnimationRemainingTime.HasValue)
		{
			float num = 1f - AnimationRemainingTime.Value / AnimationLength;
			float val = MathUtils.Instance.Lerp(AnimationFromProgress, AnimationToProgress, num);
			SetProgressText((int)Math.Ceiling(Math.Min(val, AnimationToProgress)), AnimationMaxProgress);
			SetProgressBarPercent(Math.Min(val, AnimationToProgress), AnimationMaxProgress);
			if (AnimationRemainingTime.Value < 0f)
			{
				OnProgressBarFinished();
			}
			else
			{
				AnimationRemainingTime -= delta;
			}
		}
	}

	private void OnProgressBarFinished()
	{
		AnimationRemainingTime = null;
		if (ProgressBarAnimationQueue.Count > 0)
		{
			PlayProgressAnimation(ProgressBarAnimationQueue, AnimationLength);
		}
	}

	private void SetTitleText(string titleTextId)
	{
		UUIText text = GetText(0);
		if (StringUtils.IsEmpty(titleTextId))
		{
			((UUIItem)text).SetUIActive(false);
			return;
		}
		LguiUtil.Instance.SetLocalTextNew(text, titleTextId);
		((UUIItem)text).SetUIActive(true);
	}

	private void SetProgressText(float currentProgress, float maxProgress)
	{
		GetText(1).SetText($"{Math.Min(maxProgress, currentProgress)}/{maxProgress}", true);
	}

	private void SetProgressBarPercent(float currentProgress, float maxProgress)
	{
		GetSprite(2).SetFillAmount(currentProgress / maxProgress);
	}
}
