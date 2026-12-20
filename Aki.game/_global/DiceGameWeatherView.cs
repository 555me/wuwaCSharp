using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

public sealed class DiceGameWeatherView : UiViewBase
{
	private enum EComponents
	{
		CloseButton,
		WeatherNameText,
		WeatherDescriptionText,
		WeatherIconTexture,
		TargetIconTexture,
		TargetDescriptionText,
		TargetRoot
	}

	private int WeatherId;

	protected override float? ViewSequencePlayRate => DiceGameMatchModel.Instance.PlaybackSpeed;

	public DiceGameWeatherView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 7;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUITexture));
		num2++;
		span[num2] = (4, typeof(UUITexture));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, (Action)(() =>
		{
			CloseMe();
		}));
		BtnBindInfo = list2;
	}

	protected override void OnBeforeShow()
	{
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		base.OnBeforeShow();
		WeatherId = ((OpenParam is int num) ? num : DiceGameMatchModel.Instance.WeatherId);
		UUIButtonComponent? button = GetButton(0);
		if (button != null)
		{
			((UUISelectableComponent)button).SetSelfInteractive(true);
		}
		UUIButtonComponent? button2 = GetButton(0);
		if (button2 != null)
		{
			UUIItem val = ((ULGUIBehaviour)button2).RootUIComp.Get();
			if (val != null)
			{
				val.SetRaycastTarget(true);
			}
		}
		RefreshRuntime();
	}

	internal void RefreshRuntime()
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		Nullable weather = DiceGameConfig.Instance.GetWeather(WeatherId);
		if (weather.HasValue)
		{
			DiceGameWeather valueOrDefault = weather.GetValueOrDefault();
			UUIText? text = GetText(1);
			if (text != null)
			{
				text.SetText(ConfigMultiTextLang.GetLocalTextNew(valueOrDefault.Name, (string)null) ?? string.Empty, true);
			}
			List<object> list = new List<object>();
			for (int i = 0; i < valueOrDefault.ProperValLength; i++)
			{
				list.Add(valueOrDefault.ProperVal(i));
			}
			LguiUtil.Instance.SetLocalTextNew(GetText(2), valueOrDefault.RuleDesc, list);
			SetWeatherTexture(EComponents.WeatherIconTexture, valueOrDefault.Icon);
			bool flag = SetWeatherTexture(EComponents.TargetIconTexture, valueOrDefault.TargetIcon);
			LguiUtil.Instance.SetLocalTextNew(GetText(5), valueOrDefault.TargetDesc);
			UUIItem? item = GetItem(6);
			if (item != null)
			{
				item.SetUIActive(flag || !string.IsNullOrEmpty(valueOrDefault.TargetDesc));
			}
		}
	}

	internal void RefreshCounter(DiceGameWeatherDataComponent data)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		if (data.ConfId != WeatherId)
		{
			return;
		}
		Nullable weather = DiceGameConfig.Instance.GetWeather(WeatherId);
		if (weather.HasValue)
		{
			DiceGameWeather valueOrDefault = weather.GetValueOrDefault();
			UUIText? text = GetText(1);
			if (text != null)
			{
				text.SetText(ConfigMultiTextLang.GetLocalTextNew(valueOrDefault.Name, (string)null) ?? string.Empty, true);
			}
		}
	}

	private bool SetWeatherTexture(EComponents component, string path)
	{
		UUITexture texture = GetTexture((int)component);
		bool flag = DiceGamePresentationConfig.IsValidAssetPath(path);
		if (texture != null)
		{
			((UUIItem)texture).SetUIActive(flag);
		}
		if (flag)
		{
			SetTextureByPath(path, texture);
		}
		return flag;
	}
}
