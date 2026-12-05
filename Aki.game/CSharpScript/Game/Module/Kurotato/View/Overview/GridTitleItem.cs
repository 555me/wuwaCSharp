using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Kurotato.View.Overview;

internal class GridTitleItem : SyncGridProxyAbstract<GridTitleItemDataInner>
{
	private enum ETitleComp
	{
		TextTitle,
		TextNum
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

	public override void Refresh(GridTitleItemDataInner data)
	{
		GetText(0).ShowTextNew(data.Title);
		GetText(1).SetText(data.Num, true);
	}
}
