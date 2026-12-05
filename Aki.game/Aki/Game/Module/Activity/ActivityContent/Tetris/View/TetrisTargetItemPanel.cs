using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace Aki.Game.Module.Activity.ActivityContent.Tetris.View;

public class TetrisTargetItemPanel : GridProxyAbstract<TetrisTargetData>
{
	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUISprite));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	public override void Refresh(TetrisTargetData data, bool isSelected, int gridIndex)
	{
		UUISprite sprite = GetSprite(0);
		if (data.Icon.Length != 0)
		{
			((UUIItem)sprite).SetUIActive(true);
			SetSpriteByPath(data.Icon, sprite, setSize: false);
		}
		else
		{
			((UUIItem)sprite).SetUIActive(false);
		}
		UUIText text = GetText(1);
		if (data.Num > 0)
		{
			((UUIItem)text).SetUIActive(true);
			text.SetText(data.Num.ToString(), true);
		}
		else
		{
			((UUIItem)text).SetUIActive(false);
		}
		LguiUtil.Instance.SetLocalTextNew(GetText(2), data.Tip);
	}
}
