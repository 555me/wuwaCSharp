using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.SolarSchool;

public sealed class SolarSchoolEndingSummaryItem : GridProxyAbstract<SolarSchoolEndingSummaryItemData>
{
	private class EComponents
	{
		public const int TitleText = 0;

		public const int ContentText = 1;
	}

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	public override void Refresh(SolarSchoolEndingSummaryItemData data, bool isSelected, int gridIndex)
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(0), data.TitleTextId);
		LguiUtil.Instance.SetLocalTextNew(GetText(1), data.ContentTextId, data.ContentParams);
	}

	public override object GetKey(SolarSchoolEndingSummaryItemData data, int displayIndex)
	{
		return displayIndex;
	}
}
