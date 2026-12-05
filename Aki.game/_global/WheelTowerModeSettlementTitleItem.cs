using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class WheelTowerModeSettlementTitleItem : UiPanelBase
{
	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUITexture));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUITexture));
		num2++;
		span[num2] = (3, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	public void Refresh(bool isEndless)
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		((UUIItem)GetTexture(0)).SetUIActive(!isEndless);
		((UUIItem)GetTexture(1)).SetUIActive(isEndless);
		UUITexture texture = GetTexture(2);
		UUIText text = GetText(3);
		string textStringId = (isEndless ? "WheelTowerModeTitle_Endless" : "WheelTowerModeTitle_Normal");
		if (texture != null)
		{
			bool flag = isEndless;
			Nullable val = ((UUIItem)texture).changeColor;
			((UUIItem)texture).SetChangeColor(flag, ref val);
		}
		if (text != null)
		{
			bool flag2 = isEndless;
			Nullable val = ((UUIItem)text).changeColor;
			((UUIItem)text).SetChangeColor(flag2, ref val);
		}
		LguiUtil.Instance.SetLocalTextNew(text, textStringId);
	}
}
