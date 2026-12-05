using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.Sheriff.View.Map;

public class SheriffMapSubTabItem : GridProxyAbstract<ISheriffSubTabItemData>
{
	private static class EComponent
	{
		public const int Button = 0;

		public const int Icon = 1;

		public const int Text = 2;

		public const int Arrow = 3;

		public const int Finished = 4;
	}

	private ISheriffSubTabItemData? Data;

	public Action<ISheriffSubTabItemData>? ClickCallBack;

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUISprite));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnClickItem));
		BtnBindInfo = list2;
	}

	private void OnClickItem()
	{
		if (Data != null)
		{
			ClickCallBack?.Invoke(Data);
		}
	}

	public override void Refresh(ISheriffSubTabItemData data, bool isSelected, int gridIndex)
	{
		Data = data;
		UUIText? text = GetText(2);
		if (text != null)
		{
			text.SetText(data.TabTxt, true);
		}
		TrySetSpriteByPath(data.TabIcon, GetSprite(1), setSize: false);
		GetItem(3).SetUIActive(!data.IsFinished);
		GetItem(4).SetUIActive(data.IsFinished);
	}
}
