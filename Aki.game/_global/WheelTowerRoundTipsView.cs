using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class WheelTowerRoundTipsView : UiTickViewBase
{
	private const float ShowTimeMs = 3000f;

	private float RemainTime;

	private bool IsTimerDone;

	public WheelTowerRoundTipsView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIArtText));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		int num = ((OpenParam is int num2) ? num2 : 0);
		UUIArtText? artText = GetArtText(0);
		if (artText != null)
		{
			artText.SetText(num.ToString());
		}
		UUIItem? item = GetItem(1);
		if (item != null)
		{
			item.SetUIActive(true);
		}
		UUIText? text = GetText(2);
		if (text != null)
		{
			text.ShowTextNew("WheelTower_NextRoundTips");
		}
		UUIText? text2 = GetText(3);
		if (text2 != null)
		{
			text2.ShowTextNew("WheelTower_NextRoundName");
		}
		RemainTime = 3000f;
	}

	protected override void OnTick(float delta)
	{
		if (!IsTimerDone)
		{
			RemainTime -= delta;
			if (RemainTime <= 0f)
			{
				IsTimerDone = true;
				CloseMe();
			}
		}
	}
}
