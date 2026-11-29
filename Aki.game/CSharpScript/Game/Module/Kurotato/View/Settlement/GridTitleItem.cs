using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Kurotato.View.Settlement;

internal class GridTitleItem : SyncGridProxyAbstract<GridTitleItemDataInner>
{
	private class ETitleComp
	{
		public const int TextTitle = 0;

		public const int TextNum = 1;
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
