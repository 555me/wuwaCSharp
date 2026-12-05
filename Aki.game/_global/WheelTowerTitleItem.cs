using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class WheelTowerTitleItem : UiPanelBase
{
	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUITexture));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUITexture));
		num2++;
		span[num2] = (4, typeof(UUITexture));
		ComponentRegisterInfos = list;
	}

	protected override void OnBeforeShow()
	{
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		object openParam = OpenParam;
		bool flag = default;
		int num;
		if (openParam is bool)
		{
			flag = (bool)openParam;
			num = 1;
		}
		else
		{
			num = 0;
		}
		bool flag2 = (byte)((uint)num & (flag ? 1u : 0u)) != 0;
		UUITexture? texture = GetTexture(0);
		if (texture != null)
		{
			((UUIItem)texture).SetUIActive(flag2);
		}
		UUITexture? texture2 = GetTexture(1);
		if (texture2 != null)
		{
			((UUIItem)texture2).SetUIActive(!flag2);
		}
		string textStringId = (flag2 ? "WheelTowerModeTitle_Endless" : "WheelTowerModeTitle_Normal");
		UUIText text = GetText(2);
		LguiUtil.Instance.SetLocalTextNew(text, textStringId);
		if (text != null)
		{
			bool flag3 = flag2;
			Nullable val = ((UUIItem)text).changeColor;
			((UUIItem)text).SetChangeColor(flag3, ref val);
		}
		UUITexture? texture3 = GetTexture(3);
		if (texture3 != null)
		{
			((UUIItem)texture3).SetUIActive(flag2);
		}
		UUITexture? texture4 = GetTexture(4);
		if (texture4 != null)
		{
			((UUIItem)texture4).SetUIActive(!flag2);
		}
	}
}
