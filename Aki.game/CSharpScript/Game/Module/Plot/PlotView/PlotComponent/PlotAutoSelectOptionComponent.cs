using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Module.Plot.Flow;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Plot.PlotView.PlotComponent;

public class PlotAutoSelectOptionComponent
{
	private enum EPlotOptionCountdownMode
	{
		None,
		TimeLimit,
		AutoSelect
	}

	private const int INVALID_OPTION_INDEX = -1;

	private const float MIN_AUTO_SELECT_WAIT_TIME = 3000f;

	private const string DEFAULT_IMPORTANT_TEXT_KEY = "ImportantSelectionDefault";

	private const string DEFAULT_IMPORTANT_ICON_PATH = "/Game/Aki/UI/UIResources/Common/Image/InteractionIcon/T_InteractionExclamation.T_InteractionExclamation";

	private const string LOCKED_OPTION_TIPS_TEXT_ID = "LockedOptionPauseAutoSelection";

	private UUISliderComponent? OptionLimitBar;

	private UUISliderComponent? AutoSelectTimeBar;

	private UUIItem? ImportantList;

	private UUITexture? ImportantOptionTipsIcon;

	private UUIText? ImportantOptionTipsText;

	private Func<ITalkItem?>? GetCurrentContentDelegate;

	private Func<PlotOptionItem?>? GetSelectedOptionDelegate;

	private Func<PlotOptionItem[]?>? GetOptionItemsDelegate;

	private Func<float>? GetAudioRemainingTimeDelegate;

	private Func<float>? GetAutoSelectExtraWaitTimeDelegate;

	private Action<int>? SelectOptionByIndexDelegate;

	private Action<string, UUITexture>? SetTextureByPathDelegate;

	private Action? RefreshAutoPlayButtonDelegate;

	private EPlotOptionCountdownMode CountdownMode;

	private float OptionLimitTime;

	private float OptionLimitTimeDuration;

	private int CountdownOptionIndex = -1;

	private bool IsOptionShowing;

	private bool IsImmersiveMousePaused;

	public void Init(IPlotAutoSelectOptionComponentContext context)
	{
		OptionLimitBar = context.OptionLimitBar;
		AutoSelectTimeBar = context.AutoSelectTimeBar;
		ImportantList = context.ImportantList;
		ImportantOptionTipsIcon = context.ImportantOptionTipsIcon;
		ImportantOptionTipsText = context.ImportantOptionTipsText;
		GetCurrentContentDelegate = context.GetCurrentContentDelegate;
		GetSelectedOptionDelegate = context.GetSelectedOptionDelegate;
		GetOptionItemsDelegate = context.GetOptionItemsDelegate;
		GetAudioRemainingTimeDelegate = context.GetAudioRemainingTimeDelegate;
		GetAutoSelectExtraWaitTimeDelegate = context.GetAutoSelectExtraWaitTimeDelegate;
		SelectOptionByIndexDelegate = context.SelectOptionByIndexDelegate;
		SetTextureByPathDelegate = context.SetTextureByPathDelegate;
		RefreshAutoPlayButtonDelegate = context.RefreshAutoPlayButtonDelegate;
		Clear();
	}

	public static PlotOptionItem? GetDefaultSelectedOptionItem(PlotOptionItem[]? optionItems, ITalkItem? content)
	{
		if (optionItems == null || optionItems.Length == 0)
		{
			return null;
		}
		List<PlotOptionItem> list = new List<PlotOptionItem>();
		foreach (PlotOptionItem plotOptionItem in optionItems)
		{
			if (plotOptionItem.GetActive())
			{
				list.Add(plotOptionItem);
			}
		}
		if (list.Count == 0)
		{
			return null;
		}
		foreach (PlotOptionItem item in list)
		{
			if (!item.CheckToggleGray())
			{
				return item;
			}
		}
		list.Sort((PlotOptionItem a, PlotOptionItem b) => a.OptionIndex - b.OptionIndex);
		int num = ((content != null) ? Math.Max(0, FlowController.Instance.GetRecommendedOption(content)) : list[0].OptionIndex);
		foreach (PlotOptionItem item2 in list)
		{
			if (item2.OptionIndex >= num)
			{
				return item2;
			}
		}
		return list[0];
	}

	public void Clear()
	{
		IsOptionShowing = false;
		ResetCountdown(hideBar: true);
		HideImportantTips();
	}

	public void OnOptionsShow()
	{
		IsOptionShowing = true;
		ResetCountdown(hideBar: true);
		HideImportantTips();
		ITalkItem val = GetCurrentContentDelegate?.Invoke();
		if (((val != null) ? val.Options : null) != null && val.Options.Count != 0 && !TryStartTimeLimitCountdown(val) && !TryShowDisableAutoSelectTips(val))
		{
			TryStartAutoSelectCountdown(val);
		}
	}

	public void OnOptionSelected()
	{
		IsOptionShowing = false;
		FinishCountdown(needSelect: false);
		RefreshImmersiveMousePause();
	}

	public void OnAutoPlayStateChanged()
	{
		if (!IsOptionShowing)
		{
			return;
		}
		RefreshImmersiveMousePause();
		if (CountdownMode != EPlotOptionCountdownMode.TimeLimit)
		{
			ResetCountdown(hideBar: true);
			HideImportantTips();
			ITalkItem val = GetCurrentContentDelegate?.Invoke();
			if (val != null && val.TimeLimitOptionGroup == null && !TryShowDisableAutoSelectTips(val))
			{
				TryStartAutoSelectCountdown(val);
			}
		}
	}

	public void OnImmersiveInputStateChange()
	{
		RefreshImmersiveMousePause();
	}

	public void OnSelectedOptionChanged()
	{
		if (CountdownMode == EPlotOptionCountdownMode.AutoSelect)
		{
			ITalkItem val = GetCurrentContentDelegate?.Invoke();
			if (val != null)
			{
				TryRefreshAutoSelectCountdownOption(val);
			}
		}
	}

	public void OnTick(float delta, bool isMute)
	{
		if (!((CountdownMode == EPlotOptionCountdownMode.None) | isMute))
		{
			OptionLimitTimeDuration += delta;
			RefreshAutoSelectCountdownByAudioRemaining();
			UUISliderComponent? currentCountdownBar = GetCurrentCountdownBar();
			if (currentCountdownBar != null)
			{
				currentCountdownBar.SetValue(Math.Max(0f, 1f - OptionLimitTimeDuration / OptionLimitTime), true);
			}
			if (OptionLimitTimeDuration >= OptionLimitTime)
			{
				FinishCountdown(needSelect: true);
			}
		}
	}

	private bool TryStartTimeLimitCountdown(ITalkItem content)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		if (content.TimeLimitOptionGroup == null)
		{
			return false;
		}
		if ((int)((ITimeLimitOptionGroupBaseStyle)content.TimeLimitOptionGroup.Style).Type != 0)
		{
			return false;
		}
		ITimeLimitOptionGroupDefault style = content.TimeLimitOptionGroup.Style;
		if (style.TimeLimit <= 0f || style.TimeoutOptionIndex >= content.Options.Count || style.TimeoutOptionIndex < 0)
		{
			FlowController.Instance.LogError("限时选项配置错误", default(ReadOnlySpan<(string, object)>));
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("id", content.Id);
			buffer[1] = ("timeoutOptionIndex", style.TimeoutOptionIndex);
			buffer[2] = ("timeLimit", style.TimeLimit);
			instance.Error((ELogModule)115, (ELogAuthor)27, "[PlotAutoSelectOption] 限时选项配置错误", (ReadOnlySpan<(string, object)>)buffer);
			return false;
		}
		StartCountdown(EPlotOptionCountdownMode.TimeLimit, style.TimeoutOptionIndex, style.TimeLimit * 1000f);
		return true;
	}

	private bool TryShowDisableAutoSelectTips(ITalkItem content)
	{
		ITalkItemDisableAutoSelectOptionGroup disableAutoSelectConfig = GetDisableAutoSelectConfig(content);
		if (disableAutoSelectConfig == null)
		{
			return false;
		}
		ShowImportantTips(disableAutoSelectConfig);
		return true;
	}

	private bool TryStartAutoSelectCountdown(ITalkItem content)
	{
		if (!IsAutoSelectEnabled(content))
		{
			return false;
		}
		PlotOptionItem autoSelectOptionItem = GetAutoSelectOptionItem(content);
		if (autoSelectOptionItem == null)
		{
			Log.Instance.Warn((ELogModule)115, (ELogAuthor)27, "[PlotAutoSelectOption] 找不到可自动选择的选项", new ReadOnlySpan<(string, object)>(("id", (object)content.Id)));
			return false;
		}
		float autoSelectOptionCharPerSec = PlotModel.Instance.PlotGlobalConfig.AutoSelectOptionCharPerSec;
		if (autoSelectOptionCharPerSec <= 0f)
		{
			Log.Instance.Error((ELogModule)115, (ELogAuthor)27, "[PlotAutoSelectOption] 自动选择选项速度配置错误", new ReadOnlySpan<(string, object)>(("AutoSelectOptionCharPerSec", (object)autoSelectOptionCharPerSec)));
			return false;
		}
		float val = Math.Max((float)GetTotalDisplayCharLengthOfVisibleOptions() / autoSelectOptionCharPerSec * 1000f, 3000f);
		float audioRemainingTime = GetAudioRemainingTime();
		float autoSelectExtraWaitTime = GetAutoSelectExtraWaitTime();
		float limitTime = Math.Max(val, audioRemainingTime) + autoSelectExtraWaitTime;
		StartCountdown(EPlotOptionCountdownMode.AutoSelect, autoSelectOptionItem.OptionIndex, limitTime);
		return true;
	}

	private bool TryRefreshAutoSelectCountdownOption(ITalkItem content)
	{
		if (!IsAutoSelectEnabled(content))
		{
			return false;
		}
		PlotOptionItem autoSelectOptionItem = GetAutoSelectOptionItem(content);
		if (autoSelectOptionItem == null)
		{
			Log.Instance.Warn((ELogModule)115, (ELogAuthor)27, "[PlotAutoSelectOption] 找不到可自动选择的选项", new ReadOnlySpan<(string, object)>(("id", (object)content.Id)));
			return false;
		}
		CountdownOptionIndex = autoSelectOptionItem.OptionIndex;
		return true;
	}

	private void StartCountdown(EPlotOptionCountdownMode mode, int optionIndex, float limitTime)
	{
		HideImportantTips();
		HideCountdownBars();
		CountdownMode = mode;
		CountdownOptionIndex = optionIndex;
		OptionLimitTime = limitTime;
		OptionLimitTimeDuration = 0f;
		UUISliderComponent? countdownBar = GetCountdownBar(mode);
		if (countdownBar != null)
		{
			((ULGUIBehaviour)countdownBar).GetRootComponent().SetUIActive(true);
		}
		if (countdownBar != null)
		{
			countdownBar.SetValue(1f, true);
		}
		RefreshImmersiveMousePause();
	}

	private void FinishCountdown(bool needSelect)
	{
		if (CountdownMode == EPlotOptionCountdownMode.None)
		{
			return;
		}
		EPlotOptionCountdownMode countdownMode = CountdownMode;
		int countdownOptionIndex = CountdownOptionIndex;
		ITalkItem content = GetCurrentContentDelegate?.Invoke();
		ResetCountdown(hideBar: true);
		bool flag = false;
		if (!needSelect)
		{
			return;
		}
		if (countdownMode == EPlotOptionCountdownMode.AutoSelect)
		{
			PlotOptionItem plotOptionItem = null;
			PlotOptionItem[] array = GetOptionItemsDelegate?.Invoke();
			if (array != null)
			{
				PlotOptionItem[] array2 = array;
				foreach (PlotOptionItem plotOptionItem2 in array2)
				{
					if (plotOptionItem2.OptionIndex == countdownOptionIndex)
					{
						plotOptionItem = plotOptionItem2;
						break;
					}
				}
			}
			if (plotOptionItem != null)
			{
				if (!plotOptionItem.IsOptionConditionSatisfied())
				{
					PauseAutoSelectByLockedOption(content, countdownOptionIndex);
				}
				else
				{
					plotOptionItem.OptionClick(true);
					flag = true;
				}
			}
			else if (IsConfiguredOptionLocked(content, countdownOptionIndex))
			{
				PauseAutoSelectByLockedOption(content, countdownOptionIndex);
			}
			else
			{
				SelectOptionByIndexDelegate?.Invoke(countdownOptionIndex);
				flag = true;
			}
		}
		else
		{
			SelectTimeLimitOption(countdownOptionIndex);
			flag = true;
		}
		if (flag)
		{
			IsOptionShowing = false;
			RefreshImmersiveMousePause();
		}
	}

	private void SelectTimeLimitOption(int optionIndex)
	{
		PlotOptionItem plotOptionItem = null;
		PlotOptionItem[] array = GetOptionItemsDelegate?.Invoke();
		if (array != null)
		{
			PlotOptionItem[] array2 = array;
			foreach (PlotOptionItem plotOptionItem2 in array2)
			{
				if (plotOptionItem2.OptionIndex == optionIndex)
				{
					plotOptionItem = plotOptionItem2;
					break;
				}
			}
		}
		if (plotOptionItem != null)
		{
			plotOptionItem.OptionClick(true);
			return;
		}
		ITalkItem val = GetCurrentContentDelegate?.Invoke();
		if (val != null)
		{
			PlotModel.Instance.MarkGrayOption(val.Id, optionIndex);
			SelectOptionByIndexDelegate?.Invoke(optionIndex);
		}
	}

	private void ResetCountdown(bool hideBar)
	{
		CountdownMode = EPlotOptionCountdownMode.None;
		OptionLimitTime = 0f;
		OptionLimitTimeDuration = 0f;
		CountdownOptionIndex = -1;
		if (hideBar)
		{
			HideCountdownBars();
		}
		RefreshImmersiveMousePause();
	}

	private UUISliderComponent? GetCurrentCountdownBar()
	{
		return GetCountdownBar(CountdownMode);
	}

	private UUISliderComponent? GetCountdownBar(EPlotOptionCountdownMode mode)
	{
		if (mode == EPlotOptionCountdownMode.AutoSelect)
		{
			return AutoSelectTimeBar ?? OptionLimitBar;
		}
		return OptionLimitBar;
	}

	private void HideCountdownBars()
	{
		UUISliderComponent? optionLimitBar = OptionLimitBar;
		if (optionLimitBar != null)
		{
			((ULGUIBehaviour)optionLimitBar).GetRootComponent().SetUIActive(false);
		}
		UUISliderComponent? autoSelectTimeBar = AutoSelectTimeBar;
		if (autoSelectTimeBar != null)
		{
			((ULGUIBehaviour)autoSelectTimeBar).GetRootComponent().SetUIActive(false);
		}
	}

	private void RefreshImmersiveMousePause()
	{
		bool flag = ShouldPauseImmersiveMouseForAutoOption();
		if (IsImmersiveMousePaused != flag)
		{
			IsImmersiveMousePaused = flag;
			if (flag)
			{
				InputManager.Instance.PauseImmersiveMouseMode(EImmersiveMouseModeReason.PlotAutoSelectOptionHover, bReset: true, bShowCursor: true, bWakeInputState: true);
			}
			else
			{
				InputManager.Instance.ResumeImmersiveMouseMode(EImmersiveMouseModeReason.PlotAutoSelectOptionHover);
			}
		}
	}

	private bool ShouldPauseImmersiveMouseForAutoOption()
	{
		if (IsOptionShowing && PlotModel.Instance.PlotConfig.AutoPlayState == EAutoPlayState.Auto && InputManager.Instance.GetImmersiveInputWakeState())
		{
			return HasVisibleOptionItem();
		}
		return false;
	}

	private bool HasVisibleOptionItem()
	{
		PlotOptionItem[] array = GetOptionItemsDelegate?.Invoke();
		if (array == null)
		{
			return false;
		}
		PlotOptionItem[] array2 = array;
		for (int i = 0; i < array2.Length; i++)
		{
			if (array2[i].GetActive())
			{
				return true;
			}
		}
		return false;
	}

	private int GetTotalDisplayCharLengthOfVisibleOptions()
	{
		PlotOptionItem[] array = GetOptionItemsDelegate?.Invoke();
		if (array == null || array.Length == 0)
		{
			return 0;
		}
		int num = 0;
		PlotOptionItem[] array2 = array;
		foreach (PlotOptionItem plotOptionItem in array2)
		{
			if (plotOptionItem.GetActive())
			{
				num += plotOptionItem.GetDisplayCharLength();
			}
		}
		return num;
	}

	private float GetAudioRemainingTime()
	{
		return Math.Max(0f, GetAudioRemainingTimeDelegate?.Invoke() ?? 0f);
	}

	private float GetAutoSelectExtraWaitTime()
	{
		return Math.Max(0f, GetAutoSelectExtraWaitTimeDelegate?.Invoke() ?? 0f);
	}

	private void RefreshAutoSelectCountdownByAudioRemaining()
	{
		if (CountdownMode != EPlotOptionCountdownMode.AutoSelect)
		{
			return;
		}
		float audioRemainingTime = GetAudioRemainingTime();
		if (!(audioRemainingTime <= 0f))
		{
			float num = OptionLimitTime - OptionLimitTimeDuration;
			float num2 = audioRemainingTime + GetAutoSelectExtraWaitTime();
			if (!(num2 <= num))
			{
				OptionLimitTime = OptionLimitTimeDuration + num2;
			}
		}
	}

	private PlotOptionItem? GetAutoSelectOptionItem(ITalkItem? content)
	{
		PlotOptionItem plotOptionItem = GetSelectedOptionDelegate?.Invoke();
		if (plotOptionItem != null && plotOptionItem.GetActive() && !plotOptionItem.CheckToggleGray())
		{
			return plotOptionItem;
		}
		return GetDefaultSelectedOptionItem(GetOptionItemsDelegate?.Invoke(), content);
	}

	private bool IsConfiguredOptionLocked(ITalkItem? content, int optionIndex)
	{
		if (((content != null) ? content.Options : null) == null || optionIndex < 0 || optionIndex >= content.Options.Count)
		{
			return false;
		}
		ITalkOption option = content.Options[optionIndex];
		return !PlotModel.Instance.CheckOptionCondition(option, optionIndex, content);
	}

	private void PauseAutoSelectByLockedOption(ITalkItem? content, int optionIndex)
	{
		PlotConfig plotConfig = PlotModel.Instance.PlotConfig;
		plotConfig.AutoPlayState = EAutoPlayState.Manual;
		plotConfig.AutoPlayStateCache = EAutoPlayState.Manual;
		ResetCountdown(hideBar: true);
		HideImportantTips();
		RefreshAutoPlayButtonDelegate?.Invoke();
		string text = "";
		ITalkOption val = null;
		if (((content != null) ? content.Options : null) != null && optionIndex >= 0 && optionIndex < content.Options.Count)
		{
			val = content.Options[optionIndex];
		}
		if (val != null)
		{
			IOptionLockTip optionLockTip = val.OptionLockTip;
			if (((optionLockTip != null) ? optionLockTip.TidHintText : null) != null)
			{
				text = PublicUtil.Instance.GetConfigTextByKey(val.OptionLockTip.TidHintText);
				goto IL_00ae;
			}
		}
		text = ConfigMultiTextLang.GetLocalTextNew("LockedOptionPauseAutoSelection", (string)null) ?? "LockedOptionPauseAutoSelection";
		goto IL_00ae;
		IL_00ae:
		ScrollingTipsController.Instance.ShowTipsByText(text);
	}

	private bool IsAutoSelectEnabled(ITalkItem content)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Invalid comparison between Unknown and I4
		if (PlotModel.Instance.PlotConfig.AutoPlayState == EAutoPlayState.Auto)
		{
			return (int)content.Type.GetValueOrDefault() != 3;
		}
		return false;
	}

	private ITalkItemDisableAutoSelectOptionGroup? GetDisableAutoSelectConfig(ITalkItem content)
	{
		ITalkItemDialog val = (ITalkItemDialog)(object)((content is ITalkItemDialog) ? content : null);
		if (val != null)
		{
			ITalkItemAutoPlayConfig autoPlayConfig = val.AutoPlayConfig;
			if (autoPlayConfig == null)
			{
				return null;
			}
			return autoPlayConfig.DisableAutoSelectOptionGroup;
		}
		ITalkItemOption val2 = (ITalkItemOption)(object)((content is ITalkItemOption) ? content : null);
		if (val2 != null)
		{
			ITalkItemAutoPlayConfig autoPlayConfig2 = val2.AutoPlayConfig;
			if (autoPlayConfig2 == null)
			{
				return null;
			}
			return autoPlayConfig2.DisableAutoSelectOptionGroup;
		}
		return null;
	}

	private void ShowImportantTips(ITalkItemDisableAutoSelectOptionGroup config)
	{
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		string text = (StringUtils.IsEmpty(config.TextKey) ? "ImportantSelectionDefault" : config.TextKey);
		UUIText? importantOptionTipsText = ImportantOptionTipsText;
		if (importantOptionTipsText != null)
		{
			importantOptionTipsText.SetText(ConfigMultiTextLang.GetLocalTextNew(text, (string)null) ?? text, true);
		}
		int? iconId = config.IconId;
		object obj;
		if (iconId.HasValue)
		{
			int valueOrDefault = iconId.GetValueOrDefault();
			if (valueOrDefault != 0)
			{
				Nullable config2 = ConfigTalkOptionIconById.GetConfig(valueOrDefault, true);
				if (!config2.HasValue)
				{
					obj = null;
				}
				else
				{
					TalkOptionIcon valueOrDefault2 = config2.GetValueOrDefault();
					obj = valueOrDefault2.Icon;
				}
				if (obj == null)
				{
					obj = "/Game/Aki/UI/UIResources/Common/Image/InteractionIcon/T_InteractionExclamation.T_InteractionExclamation";
				}
				goto IL_0089;
			}
		}
		obj = "/Game/Aki/UI/UIResources/Common/Image/InteractionIcon/T_InteractionExclamation.T_InteractionExclamation";
		goto IL_0089;
		IL_0089:
		string arg = (string)obj;
		if (ImportantOptionTipsIcon != null)
		{
			SetTextureByPathDelegate?.Invoke(arg, ImportantOptionTipsIcon);
		}
		UUIItem? importantList = ImportantList;
		if (importantList != null)
		{
			importantList.SetUIActive(true);
		}
	}

	private void HideImportantTips()
	{
		UUIItem? importantList = ImportantList;
		if (importantList != null)
		{
			importantList.SetUIActive(false);
		}
	}
}
