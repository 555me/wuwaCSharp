using System;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Plot.PlotView;

public class PlotReviewComponent
{
	private bool IsActive;

	private readonly UUIItem? PlotReviewItem;

	private readonly UUIButtonComponent? PlotReviewButton;

	private Action? ClickCallback;

	private bool ImmersiveInputWakeState = true;

	public PlotReviewComponent(UUIButtonComponent reviewButton, Action clickCallback)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		PlotReviewButton = reviewButton;
		PlotReviewItem = TWeakObjectPtr<UUIItem>.op_Implicit(((ULGUIBehaviour)reviewButton).RootUIComp);
		ClickCallback = clickCallback;
		PlotReviewButton.OnClickCallBack.Bind((Action)OnReviewButtonClick);
		IsActive = false;
	}

	public void OnClear()
	{
		IsActive = false;
		ClickCallback = null;
		UUIButtonComponent? plotReviewButton = PlotReviewButton;
		if (plotReviewButton != null)
		{
			((FScriptDelegate)plotReviewButton.OnClickCallBack).Unbind();
		}
	}

	public bool IsReviewButtonEnabled()
	{
		return IsActive;
	}

	public void EnableReviewButton(bool enable)
	{
		if (IsActive != enable)
		{
			IsActive = enable;
			bool flag = IsActive;
			if (flag && InputManager.Instance.IsImmersiveMouseModeEnabled())
			{
				flag = ImmersiveInputWakeState;
			}
			UUIItem? plotReviewItem = PlotReviewItem;
			if (plotReviewItem != null)
			{
				plotReviewItem.SetUIActive(flag);
			}
		}
	}

	private void OnReviewButtonClick()
	{
		if (IsActive)
		{
			ClickCallback?.Invoke();
		}
	}

	public void UpdateImmersiveInputWakeState(bool isWake)
	{
		if (isWake && !ImmersiveInputWakeState && IsActive)
		{
			PlotReviewItem.SetUIActive(true);
		}
		ImmersiveInputWakeState = isWake;
	}
}
