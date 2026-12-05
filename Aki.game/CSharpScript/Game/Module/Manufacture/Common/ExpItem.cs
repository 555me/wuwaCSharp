using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Manufacture.Common;

public class ExpItem : UiPanelBase
{
	private class EExpItemDefine
	{
		public const int ExpSprite = 0;

		public const int AddText = 1;

		public const int LastText = 2;

		public const int SumText = 3;
	}

	public ExpItem(UUIItem uiItem)
	{
		CreateThenShowByActor(((UActorComponent)uiItem).GetOwner());
	}

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUISprite));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	public void SetExpSprite(int last, int sum)
	{
		double floatPointFloor = MathUtils.Instance.GetFloatPointFloor((double)last / (double)sum, 3);
		floatPointFloor = ((floatPointFloor > 1.0) ? 1.0 : floatPointFloor);
		GetSprite(0).SetFillAmount((float)floatPointFloor);
	}

	public void SetAddText(int add)
	{
		GetText(1).SetText(add.ToString(), true);
	}

	public void SetLastText(int last)
	{
		GetText(2).SetText(last.ToString(), true);
	}

	public void SetSumText(int sum)
	{
		GetText(3).SetText(sum.ToString(), true);
	}
}
