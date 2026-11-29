using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

internal class FloroRanchTechLine : UiPanelBase
{
	private class EFloroRanchTechLineDefine
	{
		public const int SpriteLine = 0;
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
	}

	public void Refresh(bool isUnlock)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		UUISprite sprite = GetSprite(0);
		bool flag = !isUnlock;
		Nullable val = ((UUIItem)sprite).changeColor;
		((UUIItem)sprite).SetChangeColor(flag, ref val);
	}
}
