using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnrealEngine;

namespace Aki.Game.Module.MainLineProgress.View;

public class MainLineProgressMengZhouLightCatItem : MainLineProgressMengZhouChapterItem
{
	private enum EComponents
	{
		PnlNor,
		TxtProgress,
		TxtTitle,
		ItemRedDot,
		BtnItem,
		SprCatUnComplete,
		SprCatComplete,
		TexSelUnComplete,
		TexSelComplete
	}

	protected override void OnRegisterComponent()
	{
		int num = 9;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUISprite));
		num2++;
		span[num2] = (4, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (5, typeof(UUISprite));
		num2++;
		span[num2] = (6, typeof(UUISprite));
		num2++;
		span[num2] = (7, typeof(UUITexture));
		num2++;
		span[num2] = (8, typeof(UUITexture));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (4, new Action(OnClickChapter));
		BtnBindInfo = list2;
	}

	protected override void OnRefresh(MainLineProgressChapterItemData data)
	{
		RefreshText(2, 1, data);
		UUISprite? sprite = GetSprite(3);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(HasRedDot);
		}
		UUISprite? sprite2 = GetSprite(5);
		if (sprite2 != null)
		{
			((UUIItem)sprite2).SetUIActive(!data.IsCompleted);
		}
		UUISprite? sprite3 = GetSprite(6);
		if (sprite3 != null)
		{
			((UUIItem)sprite3).SetUIActive(data.IsCompleted);
		}
		UUITexture? texture = GetTexture(7);
		if (texture != null)
		{
			((UUIItem)texture).SetUIActive(!data.IsCompleted);
		}
		UUITexture? texture2 = GetTexture(8);
		if (texture2 != null)
		{
			((UUIItem)texture2).SetUIActive(data.IsCompleted);
		}
	}
}
