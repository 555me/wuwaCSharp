using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.WorldMap.SubViews;

public class MapProgressItem : GridProxyAbstract<MapProgressItemData>
{
	public static class EComponent
	{
		public const int TxtTitle = 0;

		public const int TexState = 1;

		public const int PnlGift = 2;

		public const int TxtCount = 3;

		public const int SprIcon = 6;
	}

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUISprite));
		ComponentRegisterInfos = list;
	}

	public override void Refresh(MapProgressItemData data, bool isSelected, int gridIndex)
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(0), data.TitleTextId);
		string resourceId = (data.Completed ? "T_MapDifficultyTick" : "T_MapDifficultyEmpty");
		SetTextureByPath(UiResourceConfig.Instance.GetResourcePath(resourceId), GetTexture(1));
		UUIItem? item = GetItem(2);
		if (item != null)
		{
			item.SetUIActive(true);
		}
		UUIText? text = GetText(3);
		if (text != null)
		{
			text.SetText(data.CountText, true);
		}
		if (!string.IsNullOrEmpty(data.IconPath))
		{
			SetSpriteByPath(data.IconPath, GetSprite(6), setSize: false);
		}
	}
}
