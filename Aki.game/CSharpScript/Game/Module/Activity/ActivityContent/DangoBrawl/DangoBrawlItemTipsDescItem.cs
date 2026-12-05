using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl;

public class DangoBrawlItemTipsDescItem : GridProxyAbstract<DangoBrawlItemTipsDescData>
{
	private enum EDescComponent
	{
		TxtDesc
	}

	protected override void OnRegisterComponent()
	{
		int num = 1;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int index = 0;
		span[index] = (0, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		ActivityDangoBrawlController.Instance.RegisterTermHyperlink(GetText(0));
	}

	protected override void OnBeforeDestroy()
	{
		ActivityDangoBrawlController.Instance.UnRegisterTermHyperlink(GetText(0));
	}

	public override void Refresh(DangoBrawlItemTipsDescData data, bool isSelected, int gridIndex)
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(0), data.Desc, data.DescParams);
	}
}
