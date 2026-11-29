using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Manufacture.Compose.View;

public class ComposeGroupTitleItem : SyncGridProxyAbstract<ComposeGroupTitleData_Data>
{
	private class ETitleComp
	{
		public const int TxtTitle = 0;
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

	public override void Refresh(ComposeGroupTitleData_Data data)
	{
		if (data.IsEmpty)
		{
			UUIText? text = GetText(0);
			if (text != null)
			{
				((UUIItem)text).SetUIActive(false);
			}
			return;
		}
		UUIText? text2 = GetText(0);
		if (text2 != null)
		{
			((UUIItem)text2).SetUIActive(true);
		}
		LguiUtil.Instance.SetLocalTextNew(GetText(0), data.TitleTextId, new _003C_003Ez__ReadOnlySingleElementList<object>(data.TitleParam));
	}
}
