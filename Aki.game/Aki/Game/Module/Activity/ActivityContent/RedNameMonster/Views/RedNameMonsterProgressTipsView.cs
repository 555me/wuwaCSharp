using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace Aki.Game.Module.Activity.ActivityContent.RedNameMonster.Views;

public class RedNameMonsterProgressTipsView : UiTickViewBase
{
	private enum EComponents
	{
		BtnClick,
		TxtName,
		TxtValue,
		SldCountdown,
		TexMonsterIcon
	}

	private float DurationMs;

	private float RemainingTimeMs;

	private bool IsClosing;

	private UUISliderComponent? CountdownSlider;

	public RedNameMonsterProgressTipsView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 5;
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
		span[num2] = (3, typeof(UUISliderComponent));
		num2++;
		span[num2] = (4, typeof(UUITexture));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnClick));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		if (!(OpenParam is RedNameMonsterProgressTipsViewData redNameMonsterProgressTipsViewData))
		{
			CloseMe();
			return;
		}
		float num = ((redNameMonsterProgressTipsViewData.DurationSeconds > 0f) ? redNameMonsterProgressTipsViewData.DurationSeconds : 3f);
		DurationMs = num * 1000f;
		RemainingTimeMs = DurationMs;
		UUIText? text = GetText(2);
		if (text != null)
		{
			text.SetText($"{redNameMonsterProgressTipsViewData.FinishedCount} / {redNameMonsterProgressTipsViewData.TotalCount}", true);
		}
		CountdownSlider = GetSlider(3);
		UUISliderComponent? countdownSlider = CountdownSlider;
		if (countdownSlider != null)
		{
			countdownSlider.SetValue(1f, true);
		}
		if (!string.IsNullOrEmpty(redNameMonsterProgressTipsViewData.IconPath))
		{
			TrySetTextureByPath(redNameMonsterProgressTipsViewData.IconPath, GetTexture(4));
		}
	}

	protected override void OnTick(float delta)
	{
		if (!IsClosing)
		{
			RemainingTimeMs = Math.Max(0f, RemainingTimeMs - delta);
			UUISliderComponent? countdownSlider = CountdownSlider;
			if (countdownSlider != null)
			{
				countdownSlider.SetValue(RemainingTimeMs / DurationMs, true);
			}
			if (!(RemainingTimeMs > 0f))
			{
				IsClosing = true;
				CloseMe();
			}
		}
	}

	private void OnClick()
	{
		if (IsClosing)
		{
			return;
		}
		IsClosing = true;
		CloseMe((bool success) =>
		{
			if (success)
			{
				RedNameMonsterUtil.OpenActivityWorldMap(RedNameMonsterUtil.GetInitialMapMarkId());
			}
		});
	}
}
