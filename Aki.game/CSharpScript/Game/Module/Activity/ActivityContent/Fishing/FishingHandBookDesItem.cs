using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Fishing;

public class FishingHandBookDesItem : GridProxyAbstract<IFishingHandBookDesData>
{
	private class EComponentDefine
	{
		public const int DesText = 0;

		public const int DataText = 1;

		public const int GoldenItem = 2;

		public const int SilverItem = 3;
	}

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	public override void Refresh(IFishingHandBookDesData data, bool isSelected, int gridIndex)
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(0), data.DesText);
		GetText(1).SetText(data.DataText, true);
		GetItem(2).SetUIActive(data.IsGolden == true);
		GetItem(3).SetUIActive(data.IsSliver == true);
	}
}
