using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.DollGrabMachine.View;

public class DollPlayDescriptionItem : SyncGridProxyAbstract<IDollDescriptionItemData>
{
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

	public override void Refresh(IDollDescriptionItemData data)
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(0), data.TextTitle);
		LguiUtil.Instance.SetLocalTextNew(GetText(1), data.TextContent);
	}
}
