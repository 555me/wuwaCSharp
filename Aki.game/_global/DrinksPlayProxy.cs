using System.Collections.Generic;
using UnrealEngine;

public class DrinksPlayProxy
{
	protected DrinksGamePlayMainView MainView;

	public void RegisterMainView(DrinksGamePlayMainView view)
	{
		MainView = view;
	}

	public void UpdateGameStep(bool start)
	{
		if (start)
		{
			MainView.OnGameCurrentStepStart();
		}
		else
		{
			MainView.OnGameCurrentStepEnd();
		}
	}

	public void OnDrinkBaseSelected(int drinkId, bool isEnd)
	{
		MainView.OnDrinkBaseSelected(drinkId, isEnd);
	}

	public void OnBatchingSelected(HashSet<int> batchingSet, bool isEnd)
	{
		MainView.OnBatchingSelected(batchingSet, isEnd);
	}

	public void OnNoBatchingConfirm()
	{
		MainView.OnNoBatchingConfirm();
	}

	public void OnOrnamentSelected(bool isEnd)
	{
		MainView.OnOrnamentSelected(isEnd);
	}

	public void OnEnterDrinkBaseQTE()
	{
		MainView.OnEnterDrinkBaseQTE();
	}

	public void OnLevelSequenceBegin()
	{
		DrinksModel.Instance.GetSceneController().OnStepSequenceStart();
		UpdateRoleRequire();
		MainView.UpdateFlavorBubble();
	}

	public void UpdateRoleRequire()
	{
		MainView.UpdateRoleRequire();
	}

	public void ActivateDialogBubble(string config, bool isLike)
	{
		MainView.ActivateDialogBubble(config, isLike);
	}

	public void DeactivateDialogBubble()
	{
		MainView.DeactivateDialogBubble();
	}

	public void SetNeedTick(bool value)
	{
		MainView.SetNeedTickQTE(value);
		MainView.NeedTickQTE = value;
	}

	public void OnFinishMixing()
	{
		MainView.OnFinishMixing();
	}

	public void OnFinishMixingEnd()
	{
		MainView.OnFinishMixingEnd();
	}

	public int BackToPrev(EDrinksPlayStep curStep)
	{
		return MainView.ShowBackMask(curStep);
	}

	public void SetShakeCamera(ACameraActor camera)
	{
		MainView.SetShakeCamera(camera);
	}

	public void HideClose()
	{
		MainView.HideCaptionClose();
	}
}
