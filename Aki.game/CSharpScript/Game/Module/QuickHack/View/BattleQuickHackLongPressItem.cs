using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.QuickHack.View;

public class BattleQuickHackLongPressItem : UiPanelBase
{
	private class EComponentType
	{
		public const int ProgressTextureA = 0;

		public const int FlagItemA = 1;

		public const int FlagItemB = 2;

		public const int FlagNumB = 3;

		public const int AniFlagSwitch = 4;

		public const int BarItemA = 5;

		public const int BarItemB = 6;

		public const int ProgressTextureB = 7;

		public const int FlagBg = 8;
	}

	public float CurrentPressTime;

	private float MaxLongPressTime;

	protected override void OnRegisterComponent()
	{
		int num = 9;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUITexture));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUITexture));
		num2++;
		span[num2] = (8, typeof(UUISprite));
		ComponentRegisterInfos = list;
	}

	protected override void OnBeforeShow()
	{
		UpdateProgress();
	}

	public void StartLongPress(float longPressTime)
	{
		CurrentPressTime = 0f;
		MaxLongPressTime = longPressTime;
		UpdateProgress();
	}

	public void StopLongPress()
	{
		CurrentPressTime = 0f;
		MaxLongPressTime = 0f;
		UpdateProgress();
	}

	public void Update(float delta)
	{
		if (MaxLongPressTime > 0f)
		{
			CurrentPressTime += delta;
			UpdateProgress();
		}
	}

	private void UpdateProgress()
	{
		float fillAmount;
		if (MaxLongPressTime <= 0f)
		{
			fillAmount = 0f;
		}
		else
		{
			fillAmount = ((CurrentPressTime >= MaxLongPressTime) ? 1f : (CurrentPressTime / MaxLongPressTime));
		}
		GetTexture(0).SetFillAmount(fillAmount);
	}
}
