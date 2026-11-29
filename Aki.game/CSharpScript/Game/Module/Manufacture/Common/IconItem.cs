using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Manufacture.Common;

public class IconItem : UiPanelBase
{
	private class EIconItemDefine
	{
		public const int IconTexture = 3;

		public const int QualitySprite = 4;
	}

	public IconItem(UUIItem uiItem)
	{
		CreateThenShowByActor(((UActorComponent)uiItem).GetOwner());
	}

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (3, typeof(UUITexture));
		num2++;
		span[num2] = (4, typeof(UUISprite));
		ComponentRegisterInfos = list;
	}

	public void SetIcon(int itemId)
	{
		SetItemIcon(GetTexture(3), itemId);
	}

	public void SetQuality(int itemId)
	{
		SetItemQualityIcon(GetSprite(4), itemId, null, (EQualityIconType)0);
	}
}
