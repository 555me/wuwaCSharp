using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Protocol;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class GachaDiscountTimesItem : UiPanelBase
{
	private enum EComponent
	{
		SpritePointDisable,
		SpritePointActive,
		TextDescription,
		TextValue
	}

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUISprite));
		num2++;
		span[num2] = (1, typeof(UUISprite));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	public void Refresh(GachaDiscountInfo info)
	{
		int usedTimes = info.UsedTimes;
		int limitTimes = info.LimitTimes;
		int num = Math.Max(0, limitTimes - usedTimes);
		bool flag = num > 0;
		int num2 = ((info.Times <= 0) ? 1 : info.Times);
		int num3 = num / num2;
		((UUIItem)GetSprite(1)).SetUIActive(flag);
		((UUIItem)GetSprite(0)).SetUIActive(!flag);
		UUIText text = GetText(2);
		UUIText text2 = GetText(3);
		((UUIItem)text).useChangeColor = flag;
		((UUIItem)text2).useChangeColor = flag;
		string text3;
		if (info.Times == 1)
		{
			text3 = "DiscountCount_1";
		}
		else
		{
			text3 = ((info.Times == 10) ? "DiscountCount_2" : "");
		}
		if (!string.IsNullOrEmpty(text3))
		{
			LguiUtil.Instance.SetLocalTextNew(text, text3);
		}
		else
		{
			text.SetText("", true);
		}
		LguiUtil.Instance.SetLocalTextNew(text2, "DiscountCount_Num", new _003C_003Ez__ReadOnlySingleElementList<object>(num3.ToString()));
	}
}
