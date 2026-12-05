using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using UnrealEngine;

public class SmallItemGridEchoStackComponent : SmallItemGridComponent
{
	private class EChildType
	{
		public const int SpriteStateIcon = 0;

		public const int TextNum = 1;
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
		span[num2] = (1, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	protected override string GetResourceId()
	{
		return "PnlEchoStackB";
	}

	public override EItemGridComponentLayoutLevel GetLayoutLevel()
	{
		return EItemGridComponentLayoutLevel.Bottom;
	}

	protected override void OnRefresh(object? data)
	{
		if (!(data is MediumItemGridEchoStack mediumItemGridEchoStack))
		{
			return;
		}
		if (mediumItemGridEchoStack.Count <= 0)
		{
			SetActive(visibility: false);
			return;
		}
		string echoStackBadgeSpritePath = PhantomStackUtil.GetEchoStackBadgeSpritePath(mediumItemGridEchoStack.Type);
		SetSpriteByPath(echoStackBadgeSpritePath, GetSprite(0), setSize: false);
		UUIText? text = GetText(1);
		if (text != null)
		{
			text.SetText(PhantomStackUtil.GetEchoStackBadgeCountText(mediumItemGridEchoStack.Count), true);
		}
		SetActive(visibility: true);
	}
}
