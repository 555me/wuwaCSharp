using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.SkipInterface;
using CSharpScript.Game.Module.Weather;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class WeatherCentralBottomItem : UiPanelBase
{
	private int SelectedConfigId;

	private Action? ClickConfirmCallback;

	protected override void OnRegisterComponent()
	{
		int num = 9;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIArtText));
		num2++;
		span[num2] = (2, typeof(UUIArtText));
		num2++;
		span[num2] = (3, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (3, new Action(OnClickConfirm));
		num++;
		span2[num] = (6, new Action(OnClickSkip));
		BtnBindInfo = list2;
	}

	private void OnCooldownTimer(int remainTime)
	{
		if (remainTime <= 0)
		{
			RefreshButtonState();
		}
		else
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(8), "WeatherControl_Cooldown", new _003C_003Ez__ReadOnlySingleElementList<object>(remainTime));
		}
	}

	private void OnClickConfirm()
	{
		ClickConfirmCallback?.Invoke();
	}

	private void OnClickSkip()
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		Nullable weatherSwitchConfig = WeatherModuleConfig.Instance.GetWeatherSwitchConfig(SelectedConfigId);
		object[] array = new object[1];
		WeatherSwitch value = weatherSwitchConfig.Value;
		array[0] = value.QuestId;
		SkipTaskManager.Run(ESkipName.SkipToQuest, array);
	}

	public void SetClickConfirmCallback(Action callback)
	{
		ClickConfirmCallback = callback;
	}

	public void RefreshByConfigId(int configId)
	{
		SelectedConfigId = configId;
		RefreshTime();
		RefreshButtonState();
		RefreshLockText();
	}

	private void RefreshLockText()
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		Nullable weatherSwitchConfig = WeatherModuleConfig.Instance.GetWeatherSwitchConfig(SelectedConfigId);
		if (!weatherSwitchConfig.HasValue)
		{
			return;
		}
		WeatherSwitch value = weatherSwitchConfig.Value;
		if (value.UnlockCondition != 0)
		{
			ConditionConfig instance = ConditionConfig.Instance;
			value = weatherSwitchConfig.Value;
			Nullable conditionGroupConfig = instance.GetConditionGroupConfig(value.UnlockCondition);
			object obj;
			if (!conditionGroupConfig.HasValue)
			{
				obj = null;
			}
			else
			{
				ConditionGroup valueOrDefault = conditionGroupConfig.GetValueOrDefault();
				obj = valueOrDefault.HintText;
			}
			if (obj == null)
			{
				obj = "";
			}
			string text = (string)obj;
			UUIText? text2 = GetText(5);
			if (text2 != null)
			{
				text2.ShowTextNew(text);
			}
		}
	}

	private void RefreshButtonState()
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		bool flag = WeatherModel.Instance.IsWeatherSwitchConfigUnlocked(SelectedConfigId);
		UUIItem? item = GetItem(4);
		if (item != null)
		{
			item.SetUIActive(!flag);
		}
		UUIButtonComponent button = GetButton(3);
		if (button != null)
		{
			((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(flag);
		}
		if (!flag)
		{
			return;
		}
		bool flag2 = WeatherModel.Instance.GetCurrentWeatherSwitchConfigId() == SelectedConfigId;
		int remainCoolDownTime = WeatherModel.Instance.GetRemainCoolDownTime();
		if (button != null)
		{
			((UUISelectableComponent)button).SetSelfInteractive(!flag2 && remainCoolDownTime <= 0);
		}
		if (remainCoolDownTime > 0)
		{
			OnCooldownTimer(remainCoolDownTime);
			return;
		}
		UUIText? text = GetText(8);
		if (text != null)
		{
			text.ShowTextNew("WeatherControl_Confirm");
		}
	}

	private void RefreshTime()
	{
		bool flag = WeatherModel.Instance.IsCurrentTimeInValidTime(SelectedConfigId);
		UUIArtText artText = GetArtText(1);
		UUIArtText artText2 = GetArtText(2);
		if (!flag)
		{
			if (artText != null)
			{
				artText.SetText(GetCurrentTimeText());
			}
			if (artText2 != null)
			{
				artText2.SetText(GetTargetTimeText());
			}
		}
		else if (artText2 != null)
		{
			artText2.SetText(GetCurrentTimeText());
		}
		if (artText != null)
		{
			((UUIItem)artText).SetUIActive(!flag);
		}
		UUIItem? item = GetItem(7);
		if (item != null)
		{
			item.SetUIActive(!flag);
		}
	}

	private string GetCurrentTimeText()
	{
		return TimeOfDayModel.Instance.GameTime.HourMinuteString;
	}

	private string GetTargetTimeText()
	{
		string text = "0" + GetTargetTimeByConfigId(SelectedConfigId);
		int startIndex = Math.Max(0, text.Length - 2);
		return text.Substring(startIndex) + ":00";
	}

	private int GetTargetTimeByConfigId(int configId)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		WeatherSwitch value = WeatherModuleConfig.Instance.GetWeatherSwitchConfig(configId).Value;
		return value.ValidTime()[0];
	}
}
