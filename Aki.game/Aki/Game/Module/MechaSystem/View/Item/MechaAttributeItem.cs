using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Game.Module.MechaSystem.Data;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace Aki.Game.Module.MechaSystem.View.Item;

public class MechaAttributeItem : GridProxyAbstract<MechaAttrDisplayData>
{
	private static class EComponents
	{
		public const int SprBg = 0;

		public const int TexIcon = 1;

		public const int TxtAttributeTxt = 2;

		public const int TxtNumber = 3;

		public const int SprAdditionBg = 4;
	}

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUISprite));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUISprite));
		ComponentRegisterInfos = list;
	}

	public override void Refresh(MechaAttrDisplayData data, bool isSelected, int gridIndex)
	{
		(string, string, string) mechaAttributeItemInfo = data.GetMechaAttributeItemInfo();
		string item = mechaAttributeItemInfo.Item1;
		string item2 = mechaAttributeItemInfo.Item2;
		string item3 = mechaAttributeItemInfo.Item3;
		UUISprite? sprite = GetSprite(0);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(data.DisplayBg);
		}
		SetTextureByPath(item, GetTexture(1));
		LguiUtil.Instance.SetLocalTextNew(GetText(2), item2);
		UUIText? text = GetText(3);
		if (text != null)
		{
			text.SetText(item3, true);
		}
		UUISprite? sprite2 = GetSprite(4);
		if (sprite2 != null)
		{
			((UUIItem)sprite2).SetUIActive(false);
		}
	}
}
