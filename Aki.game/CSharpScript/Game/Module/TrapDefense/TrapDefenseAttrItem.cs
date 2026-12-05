using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.TrapDefense;

public class TrapDefenseAttrItem : GridProxyAbstract<ITrapDefenseAttrItemData>
{
	private class EChildType
	{
		public const int TextureIcon = 0;

		public const int TextName = 1;

		public const int TextValue = 2;
	}

	public ITrapDefenseAttrItemData ItemData;

	public Action<ITrapDefenseAttrItemData>? ClickCallBack;

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUITexture));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	public override void Refresh(ITrapDefenseAttrItemData data, bool isSelected, int gridIndex)
	{
		ItemData = data;
		UUITexture texture = GetTexture(0);
		UUIText text = GetText(1);
		UUIText text2 = GetText(2);
		text.ShowTextNew(data.NameKey);
		((UUIItem)text2).SetUIActive(!string.IsNullOrEmpty(data.Value));
		((UUIItem)texture).SetUIActive(!string.IsNullOrEmpty(data.IconPath));
		if (!string.IsNullOrEmpty(data.IconPath))
		{
			SetTextureByPath(data.IconPath, texture);
		}
		if (!string.IsNullOrEmpty(data.Value))
		{
			text2.SetText(data.Value, true);
		}
	}
}
