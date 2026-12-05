using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Spring25;

public class Spring25SharePanel : UiPanelBase
{
	private static class EComponents
	{
		public const int Texture = 0;

		public const int Name = 1;

		public const int Time = 2;

		public const int Desc = 3;

		public const int LineItem = 4;
	}

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUITexture));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		if (OpenParam is Spring25ShareData spring25ShareData)
		{
			UUIText? text = GetText(2);
			if (text != null)
			{
				((UUIItem)text).SetUIActive(false);
			}
			UUIText? text2 = GetText(1);
			if (text2 != null)
			{
				((UUIItem)text2).SetUIActive(false);
			}
			UUIText? text3 = GetText(3);
			if (text3 != null)
			{
				((UUIItem)text3).SetUIActive(false);
			}
			UUIItem? item = GetItem(4);
			if (item != null)
			{
				item.SetUIActive(false);
			}
			SetTextureByPath(spring25ShareData.PhotoPath, GetTexture(0));
		}
	}
}
