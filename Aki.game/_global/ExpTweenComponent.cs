using System;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class ExpTweenComponent
{
	protected UUISprite? AddSprite;

	protected UUISprite? CurrentSprite;

	protected UUISprite? NextSprite;

	protected ULTweener? ExpTweener;

	protected float TweenTime = 1f;

	protected int StartCount = 1;

	protected float FinalFillAmount;

	protected FLTweenFloatSetterDynamic? Delegate;

	protected ULTweener? PreviewExpTweener;

	protected float PreviewTweenTime = 0.5f;

	protected float PreviewFinalFillAmount;

	protected FLTweenFloatSetterDynamic? PreviewDelegate;

	protected int CurrentLevel;

	protected int ArrivedLevel;

	protected int TargetLevel;

	protected bool InCurrent;

	private Action<float>? PlayCurrentFillAmountCallback;

	private Action<bool>? PlayCompleteCallBack;

	protected Action? TweenFinishFunction;

	public ExpTweenComponent(UUISprite currentSprite, UUISprite addSprite, UUISprite nextSprite, UUIItem? parent, Action? tweenFinishFunction = null)
	{
		AddSprite = addSprite;
		CurrentSprite = currentSprite;
		NextSprite = nextSprite;
		TweenFinishFunction = tweenFinishFunction;
		Delegate = DelegateUtils.ToManualReleaseDelegate<FLTweenFloatSetterDynamic>((Delegate)new Action<float>(PlayFillAmount));
		PreviewDelegate = DelegateUtils.ToManualReleaseDelegate<FLTweenFloatSetterDynamic>((Delegate)new Action<float>(PlayPreviewFillAmount));
	}

	protected void PlayTween(int currentCount, int targetCount, float time, float delay = 0f, LTweenEase ease = (LTweenEase)0)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		float num = ((currentCount == 1) ? CurrentSprite.GetFillAmount() : 0f);
		float num2 = ((currentCount == targetCount) ? FinalFillAmount : 1f);
		if (currentCount == targetCount)
		{
			AddSprite.SetFillAmount(num2);
		}
		UiLayer.Instance.SetShowMaskLayer("ExpTweenComponent", show: true);
		ExpTweener = ULTweenBPLibrary.FloatTo((UObject)(object)GlobalData.World, Delegate, num, num2, time, delay, ease);
		ExpTweener.OnCompleteCallBack.Bind((Action)(() =>
		{
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			TweenCompleteCallBack(currentCount, targetCount, time, delay, ease);
		}));
	}

	protected void TweenCompleteCallBack(int currentCount, int targetCount, float time, float delay = 0f, LTweenEase ease = (LTweenEase)0)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		KillExpTweener();
		if (PlayCompleteCallBack != null)
		{
			PlayCompleteCallBack(currentCount == targetCount);
		}
		if (currentCount < targetCount)
		{
			PlayTween(currentCount + 1, targetCount, time, delay, ease);
			return;
		}
		UiLayer.Instance.SetShowMaskLayer("ExpTweenComponent", show: false);
		if (TweenFinishFunction != null)
		{
			TweenFinishFunction();
		}
	}

	protected void PlayFillAmount(float value)
	{
		SetCurrentFillAmount(value);
	}

	protected void KillExpTweener()
	{
		if (ExpTweener != null)
		{
			ExpTweener.Kill(false);
			ExpTweener = null;
		}
	}

	protected void PlayPreviewTween(float start, float end, float time, bool needAgain)
	{
		PreviewExpTweener = ULTweenBPLibrary.FloatTo((UObject)(object)GlobalData.World, PreviewDelegate, start, end, time, 0f, (LTweenEase)5);
		PreviewExpTweener.OnCompleteCallBack.Bind((Action)(() =>
		{
			PreviewTweenCompleteCallBack(time, needAgain);
		}));
	}

	protected void PreviewTweenCompleteCallBack(float playTime, bool needAgain)
	{
		KillPreviewExpTweener();
		if (needAgain)
		{
			PreviewTweenPlayAgainState(playTime);
		}
		else
		{
			PreviewTweenStopState();
		}
	}

	protected void PreviewTweenStopState()
	{
		if (PreviewFinalFillAmount == 1f)
		{
			SetCurrentSpriteActive(bActive: false);
			SetNextSpriteActive(bActive: true);
			SetNextFillAmount(PreviewFinalFillAmount);
		}
		else if (TargetLevel == CurrentLevel)
		{
			SetCurrentSpriteActive(bActive: true);
			SetAddFillAmount(PreviewFinalFillAmount);
			SetNextSpriteActive(bActive: false);
		}
	}

	protected void PreviewTweenPlayAgainState(float playTime)
	{
		if (ArrivedLevel > TargetLevel)
		{
			InCurrent = TargetLevel == CurrentLevel;
			if (InCurrent)
			{
				SetCurrentSpriteActive(bActive: true);
				SetNextSpriteActive(bActive: false);
			}
			PlayPreviewTween(1f, PreviewFinalFillAmount, playTime, needAgain: false);
		}
		else if (ArrivedLevel < TargetLevel)
		{
			InCurrent = false;
			SetCurrentSpriteActive(bActive: false);
			SetNextSpriteActive(bActive: true);
			PlayPreviewTween(0f, PreviewFinalFillAmount, playTime, needAgain: false);
		}
	}

	protected void PlayPreviewFillAmount(float value)
	{
		if (InCurrent)
		{
			SetAddFillAmount(value);
			return;
		}
		SetNextFillAmount(value);
		if (AddSprite.GetFillAmount() != 1f)
		{
			SetAddFillAmount(1f);
		}
	}

	protected void KillPreviewExpTweener(bool callComplete = false)
	{
		ULTweener? previewExpTweener = PreviewExpTweener;
		if (previewExpTweener != null)
		{
			previewExpTweener.Kill(false);
		}
		PreviewExpTweener = null;
		if (callComplete)
		{
			PreviewTweenStopState();
		}
	}

	public void BindPlayCompleteCallBack(Action<bool> callback)
	{
		PlayCompleteCallBack = callback;
	}

	public void BindPlayCurrentFillAmountCallback(Action<float> callback)
	{
		PlayCurrentFillAmountCallback = callback;
	}

	public void SetCurrentFillAmount(float fillAmount)
	{
		CurrentSprite.SetFillAmount(fillAmount);
		if (PlayCurrentFillAmountCallback != null)
		{
			PlayCurrentFillAmountCallback(fillAmount);
		}
	}

	public void SetNextFillAmount(float fillAmount)
	{
		NextSprite.SetFillAmount(fillAmount);
	}

	public void SetAddFillAmount(float fillAmount)
	{
		AddSprite.SetFillAmount(fillAmount);
	}

	public void SetCurrentSpriteActive(bool bActive)
	{
		((UUIItem)CurrentSprite).SetUIActive(bActive);
	}

	public void SetNextSpriteActive(bool bActive)
	{
		((UUIItem)NextSprite).SetUIActive(bActive);
	}

	public void PlayExpTween(int targetCount, float finalFillAmount, float delay = 0f, LTweenEase ease = (LTweenEase)0)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		SetCurrentSpriteActive(bActive: true);
		SetNextSpriteActive(bActive: false);
		AddSprite.SetFillAmount(0f);
		FinalFillAmount = finalFillAmount;
		float time = TweenTime / (float)targetCount;
		PlayTween(StartCount, targetCount, time, delay, ease);
	}

	public void PlayPreviewExpTween(int currentLevel, int lastTimeArrivedLevel, int targetLevel, int currentMaxLevel, float targetFillAmount)
	{
		KillPreviewExpTweener(callComplete: true);
		PreviewFinalFillAmount = targetFillAmount;
		float start = ((lastTimeArrivedLevel != currentLevel) ? NextSprite.GetFillAmount() : AddSprite.GetFillAmount());
		float? num = null;
		if (lastTimeArrivedLevel > targetLevel && lastTimeArrivedLevel != currentMaxLevel)
		{
			num = 0f;
		}
		else
		{
			num = ((lastTimeArrivedLevel >= targetLevel && targetLevel != currentMaxLevel) ? new float?(targetFillAmount) : new float?(1f));
		}
		InCurrent = lastTimeArrivedLevel == currentLevel;
		CurrentLevel = currentLevel;
		ArrivedLevel = lastTimeArrivedLevel;
		TargetLevel = targetLevel;
		bool flag = ArrivedLevel != TargetLevel && ArrivedLevel != currentMaxLevel && TargetLevel != currentMaxLevel;
		float time = (flag ? (PreviewTweenTime / 2f) : PreviewTweenTime);
		PlayPreviewTween(start, num.Value, time, flag);
	}

	public void Destroy()
	{
		UiLayer.Instance.SetShowMaskLayer("ExpTweenComponent", show: false);
		DelegateUtils.ReleaseManualReleaseDelegate((Delegate)new Action<float>(PlayFillAmount));
		DelegateUtils.ReleaseManualReleaseDelegate((Delegate)new Action<float>(PlayPreviewFillAmount));
		Delegate = null;
		PreviewDelegate = null;
		KillExpTweener();
		KillPreviewExpTweener();
		CurrentSprite = null;
		AddSprite = null;
		NextSprite = null;
	}
}
