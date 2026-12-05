using System;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Plot.Flow;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Plot.PlotView;

public class PlotSkipComponent
{
	private bool IsActive;

	private UUIItem? SkipItem;

	private UUIButtonComponent? SkipButton;

	private Action? SkipCallback;

	private Action? ClickCallback;

	private Action? CancelCallback;

	private readonly string? ToggleText;

	private bool IsSkipConfirmBoxShowTmp = true;

	private UiViewBase? AttachParent;

	private string? SummaryText;

	private bool IsConfirmBoxShowing;

	private bool IsSummaryViewShowing;

	private bool ImmersiveInputWakeState = true;

	private readonly EUiBehaviourPopType? CustomConfirmBoxPopType;

	private readonly string? CustomConfirmBoxResourceId;

	public PlotSkipComponent(UUIButtonComponent skipButton, Action? skipCallback = null, Action? clickCallback = null, UiViewBase? attachParent = null, Action? cancelCallback = null, EUiBehaviourPopType? customConfirmBoxPopType = null, string? customConfirmBoxResourceId = null)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		SkipButton = skipButton;
		SkipItem = ((ULGUIBehaviour)skipButton).RootUIComp.Get();
		SkipCallback = skipCallback;
		ClickCallback = clickCallback;
		CancelCallback = cancelCallback;
		AttachParent = attachParent;
		CustomConfirmBoxPopType = customConfirmBoxPopType;
		CustomConfirmBoxResourceId = customConfirmBoxResourceId;
		IsActive = false;
		SummaryText = null;
		SkipButton.OnClickCallBack.Bind((Action)OnSkipButtonClick);
		ToggleText = TextConfig.Instance.GetTextById("PlotSkipConfirmToggle");
		if (string.IsNullOrEmpty(ToggleText))
		{
			FlowController.Instance.LogError("剧情跳过二次确认框读不到Toggle文本 \"PlotSkipConfirmToggle\"", default(ReadOnlySpan<(string, object)>));
			ToggleText = "";
		}
	}

	public void OnClear()
	{
		IsActive = false;
		UUIButtonComponent? skipButton = SkipButton;
		if (skipButton != null)
		{
			((FScriptDelegate)skipButton.OnClickCallBack).Unbind();
		}
		SkipButton = null;
		SkipItem = null;
		AttachParent = null;
		SummaryText = null;
		SkipCallback = null;
		ClickCallback = null;
		CancelCallback = null;
		if (IsConfirmBoxShowing)
		{
			IsConfirmBoxShowing = false;
			ConfirmBoxController.Instance.CloseConfirmBoxView();
		}
	}

	public void AddEventListener()
	{
		EventSystem.Instance.Add<bool>(EEventName.EnableSkipPlot, EnableSkipButton);
	}

	public void RemoveEventListener()
	{
		EventSystem.Instance.Remove<bool>(EEventName.EnableSkipPlot, EnableSkipButton);
	}

	public void AddSummary(IShowTalkOutline? config)
	{
		if (config != null && !StringUtils.IsEmpty(config.TidOutline))
		{
			string flowConfigLocalText = PublicUtil.Instance.GetFlowConfigLocalText(config.TidOutline);
			SummaryText = PlotModel.Instance.PlotTextReplacer.Replace(flowConfigLocalText);
		}
	}

	public bool IsSkipButtonEnabled()
	{
		return IsActive;
	}

	public void EnableSkipButton(bool enable)
	{
		if ((enable && !PlotModel.Instance.PlotConfig.CanSkip) || IsActive == enable)
		{
			return;
		}
		IsActive = enable;
		bool flag = IsActive;
		if (flag && InputManager.Instance.IsImmersiveMouseModeEnabled())
		{
			flag = ImmersiveInputWakeState;
		}
		UUIItem? skipItem = SkipItem;
		if (skipItem != null)
		{
			skipItem.SetUIActive(flag);
		}
		if (!IsActive)
		{
			if (IsConfirmBoxShowing)
			{
				IsConfirmBoxShowing = false;
				ConfirmBoxController.Instance.CloseConfirmBoxView();
				CancelCallback?.Invoke();
			}
			else if (IsSummaryViewShowing)
			{
				IsSummaryViewShowing = false;
				UiManager.Instance.CloseView(EUiViewName.SummaryPopView);
				CancelCallback?.Invoke();
			}
		}
	}

	private void HideSkipButtonAfterConfirm()
	{
		IsActive = false;
		UUIItem? skipItem = SkipItem;
		if (skipItem != null)
		{
			skipItem.SetUIActive(false);
		}
	}

	private void OnSkipButtonClick()
	{
		if (!IsActive)
		{
			return;
		}
		ClickCallback?.Invoke();
		if (!StringUtils.IsEmpty(SummaryText))
		{
			SummaryData param = new SummaryData
			{
				Text = SummaryText,
				ConfirmFunc = () =>
				{
					if (IsActive)
					{
						IsSummaryViewShowing = false;
						HideSkipButtonAfterConfirm();
						SkipCallback?.Invoke();
					}
				},
				CancelFunc = () =>
				{
					if (IsActive)
					{
						IsSummaryViewShowing = false;
						CancelCallback?.Invoke();
					}
				}
			};
			IsSummaryViewShowing = true;
			UiManager.Instance.OpenView(EUiViewName.SummaryPopView, param);
		}
		else if (PlotModel.Instance.PlotConfig.IsSkipConfirmBoxShow)
		{
			IsSkipConfirmBoxShowTmp = true;
			ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.SkipPlot);
			if (CustomConfirmBoxPopType.HasValue)
			{
				confirmBoxDataNew.CustomPopType = CustomConfirmBoxPopType;
			}
			if (!string.IsNullOrEmpty(CustomConfirmBoxResourceId))
			{
				confirmBoxDataNew.CustomResourceId = CustomConfirmBoxResourceId;
			}
			confirmBoxDataNew.HasToggle = true;
			confirmBoxDataNew.ToggleText = ToggleText;
			confirmBoxDataNew.SetToggleFunction(OnToggle);
			confirmBoxDataNew.AttachView = AttachParent;
			confirmBoxDataNew.FunctionMap.Add(1, () =>
			{
				if (IsActive)
				{
					IsConfirmBoxShowing = false;
					CancelCallback?.Invoke();
				}
			});
			confirmBoxDataNew.FunctionMap.Add(2, () =>
			{
				if (IsActive)
				{
					PlotModel.Instance.PlotConfig.IsSkipConfirmBoxShow = IsSkipConfirmBoxShowTmp;
					IsConfirmBoxShowing = false;
					HideSkipButtonAfterConfirm();
					SkipCallback?.Invoke();
				}
			});
			IsConfirmBoxShowing = ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
		}
		else
		{
			SkipCallback?.Invoke();
		}
	}

	private void OnToggle(bool isSelectOn)
	{
		if (IsActive)
		{
			IsSkipConfirmBoxShowTmp = !isSelectOn;
		}
	}

	public void UpdateImmersiveInputWakeState(bool isWake)
	{
		if (isWake && !ImmersiveInputWakeState && IsActive)
		{
			UUIItem? skipItem = SkipItem;
			if (skipItem != null)
			{
				skipItem.SetUIActive(true);
			}
		}
		ImmersiveInputWakeState = isWake;
	}
}
