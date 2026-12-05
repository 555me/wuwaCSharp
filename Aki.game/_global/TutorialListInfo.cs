using System;
using Aki.Config;
using CSharpScript.Game.Guide.StepInfo;

public class TutorialListInfo
{
	public GuideStepInfo? OwnerStep;

	public int GuideId;

	public ETutorialListType TipState;

	public float Duration;

	public bool TutorialTip;

	public readonly bool IsOverrideGuideTutorialView;

	public TutorialListInfo(GuideStepInfo stepInfo)
	{
		OwnerStep = stepInfo;
	}

	public void Init()
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		GuideId = OwnerStep.Id;
		Nullable guideTutorial = GuideConfig.Instance.GetGuideTutorial(OwnerStep.Id);
		if (guideTutorial.HasValue)
		{
			GuideTutorial valueOrDefault = guideTutorial.GetValueOrDefault();
			if (valueOrDefault.TutorialTip)
			{
				TipState = ETutorialListType.Tip;
				TutorialTip = true;
				GuideStep config = OwnerStep.Config;
				Duration = config.Duration;
				return;
			}
		}
		TipState = ETutorialListType.Pop;
		TutorialTip = false;
	}

	public void StopGuide()
	{
		if (OwnerStep != null)
		{
			OwnerStep.SwitchState(EGuideStepState.Finish);
			OwnerStep = null;
		}
	}

	public bool Tick(float delta)
	{
		if (TipState == ETutorialListType.Timing)
		{
			Duration -= delta;
			if (Duration <= 0f)
			{
				StopGuide();
				return true;
			}
		}
		return false;
	}

	public void ClickToPopState()
	{
		if (TipState != ETutorialListType.Pop && Duration > 0f)
		{
			TipState = ETutorialListType.Pop;
			StopGuide();
			GuideModel.Instance.TryPauseTimer();
		}
	}
}
