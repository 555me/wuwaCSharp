using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class WheelTowerModeTitleItem : UiPanelBase
{
	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUITexture));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	public void Refresh(bool isEndless)
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		((UUIItem)GetTexture(0)).SetUIActive(!isEndless);
		((UUIItem)GetTexture(1)).SetUIActive(isEndless);
		UUIText text = GetText(2);
		string textStringId = (isEndless ? "WheelTowerModeTitle_Endless" : "WheelTowerModeTitle_Normal");
		if (text != null)
		{
			bool flag = isEndless;
			Nullable val = ((UUIItem)text).changeColor;
			((UUIItem)text).SetChangeColor(flag, ref val);
		}
		LguiUtil.Instance.SetLocalTextNew(text, textStringId);
	}
}
