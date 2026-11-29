using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

internal class MapTravelExpComponent : UiPanelBase
{
	private class EExpComponents
	{
		public const int TxtLevel = 0;

		public const int ExpRing = 1;

		public const int ExpProgress = 2;
	}

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUISprite));
		num2++;
		span[num2] = (2, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	public void SetProgress(int current, int target, bool isMax)
	{
		if (isMax)
		{
			GetSprite(1).SetFillAmount(1f);
			LguiUtil.Instance.SetLocalTextNew(GetText(2), "MapTravelLevelMax_Text");
			return;
		}
		GetSprite(1).SetFillAmount(MathUtils.Instance.Clamp((float)current / (float)target, 0f, 1f));
		LguiUtil.Instance.SetLocalTextNew(GetText(2), "MapTravelExp_Text", new _003C_003Ez__ReadOnlyArray<object>(new object[2] { current, target }));
	}

	public void SetLevel(int level)
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(0), "MapTravelLv_Text", new _003C_003Ez__ReadOnlySingleElementList<object>(level));
	}
}
