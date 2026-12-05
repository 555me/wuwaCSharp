using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.FishingQte;

public class GridItem : GridProxyAbstract<int>
{
	private class EItemComponents
	{
		public const int SpriteBg = 0;

		public const int SpriteBan = 1;
	}

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUISprite));
		num2++;
		span[num2] = (1, typeof(UUISprite));
		ComponentRegisterInfos = list;
	}

	public override void Refresh(int dataId, bool isSelected, int gridIndex)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		bool flag = dataId == -1;
		bool flag2 = dataId > 0;
		UUISprite sprite = GetSprite(0);
		((UUIItem)sprite).SetUIActive(!flag);
		((UUIItem)GetSprite(1)).SetUIActive(flag);
		bool flag3 = flag2;
		Nullable val = ((UUIItem)sprite).changeColor;
		((UUIItem)sprite).SetChangeColor(flag3, ref val);
	}
}
