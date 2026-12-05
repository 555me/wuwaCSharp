using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Fishing;

public class ListItem : GridProxyAbstract<int>
{
	private class EListItem
	{
		public const int BgSprite = 0;
	}

	protected bool IsActive;

	private UUISprite Sprite;

	protected override void OnRegisterComponent()
	{
		int num = 1;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int index = 0;
		span[index] = (0, typeof(UUISprite));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		Sprite = GetSprite(0);
	}

	public override void Refresh(int data, bool isSelected, int gridIndex)
	{
		IsActive = data == 1;
		((UUIItem)Sprite).SetAlpha((float)data);
	}

	public void SetSpriteByQuality(string gridColor)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		if (IsActive)
		{
			((UUIItem)Sprite).SetColor(FColor.FromHex(gridColor));
		}
	}
}
