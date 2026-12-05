using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Manufacture.Common;

public class StarItem : UiPanelBase
{
	private class EStarDefine
	{
		public const int SprStar = 0;
	}

	protected override void OnRegisterComponent()
	{
		int num = 1;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int index = 0;
		span[index] = (0, typeof(UUISprite));
		ComponentRegisterInfos = list;
		BtnBindInfo = new List<(int, Delegate)>();
	}

	public void SetState(bool isReached)
	{
		if (isReached)
		{
			((UUIItem)GetSprite(0)).SetUIActive(true);
		}
		else
		{
			((UUIItem)GetSprite(0)).SetUIActive(false);
		}
	}
}
