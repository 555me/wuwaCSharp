using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.MusicalInstrument;

public class GuqinQteItem : GridProxyAbstract<MusicalInstrumentQteItemData>
{
	private enum EGuqinQteItemComponent
	{
		SprIcon,
		SprFinished,
		PnlKey
	}

	public Func<int, int, GuqinKeyConfig?>? GetKeyConfigCallback;

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUISprite));
		num2++;
		span[num2] = (1, typeof(UUISprite));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	public override void Refresh(MusicalInstrumentQteItemData data, bool isSelected, int gridIndex)
	{
		UUISprite? sprite = GetSprite(1);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(data.Finished);
		}
		UUIItem? item = GetItem(2);
		if (item != null)
		{
			item.SetUIActive(!data.Finished);
		}
		UUISprite? sprite2 = GetSprite(0);
		if (sprite2 != null)
		{
			((UUIItem)sprite2).SetUIActive(false);
		}
	}
}
