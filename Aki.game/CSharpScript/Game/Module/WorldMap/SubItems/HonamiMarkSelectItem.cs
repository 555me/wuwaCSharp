using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.WorldMap.SubItems;

public class HonamiMarkSelectItem : GridProxyAbstract<int>
{
	private int HonamiMarkId;

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUISprite));
		num2++;
		span[num2] = (1, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	public override void Refresh(int data, bool isSelected, int gridIndex)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		HonamiMarkId = data;
		Nullable honamiMapMarkById = HonamiStoryConfig.Instance.GetHonamiMapMarkById(HonamiMarkId);
		if (honamiMapMarkById.HasValue)
		{
			UUIText? text = GetText(1);
			HonamiStoryMapMark value = honamiMapMarkById.Value;
			text.ShowTextNew(value.Name);
			UiResourceConfig instance = UiResourceConfig.Instance;
			value = honamiMapMarkById.Value;
			SetSpriteByPath(instance.GetResourcePath(value.IconResourceId), GetSprite(0), setSize: true);
		}
	}
}
