using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.SpringManor;

public class SpringManorUnlockView(UiViewInfo viewInfo) : UiTickViewBase(viewInfo)
{
	private bool IsClosing;

	private float CloseTimer;

	private readonly int CloseTime = ConfigCommonParamById.GetIntConfig("SpringManorLevelDisplayTime").Value;

	private UUISprite? FillBar;

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUISprite));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnClickButton));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		CloseTimer = CloseTime;
		FillBar = GetSprite(1);
	}

	protected override void OnTick(float delta)
	{
		UUISprite? fillBar = FillBar;
		if (fillBar != null)
		{
			fillBar.SetFillAmount(CloseTimer / (float)CloseTime);
		}
		if (CloseTimer <= 0f)
		{
			if (!IsClosing)
			{
				CloseMe();
				IsClosing = true;
			}
		}
		else
		{
			CloseTimer -= delta;
		}
	}

	private void OnClickButton()
	{
		UiManager.Instance.OpenView(EUiViewName.SpringManorAtmosphereLevelView);
	}
}
