using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl;

public class DangoBrawlItemTipsAttrItem : GridProxyAbstract<DangoBrawlItemTipsAttrData>
{
	private enum EAttrComponent
	{
		AttrIcon,
		AttrName,
		AttrValue
	}

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUITexture));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	public override void Refresh(DangoBrawlItemTipsAttrData data, bool isSelected, int gridIndex)
	{
		SetTextureByPath(data.AttrIcon, GetTexture(0));
		LguiUtil.Instance.SetLocalTextNew(GetText(1), data.AttrName);
		UUIText? text = GetText(2);
		if (text != null)
		{
			text.SetText(data.AttrValue, true);
		}
	}
}
