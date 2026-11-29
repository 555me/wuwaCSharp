using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.DreamLink;

public class DreamLinkWhiteCatSettleRecordItem : UiPanelBase
{
	private class EDreamLinkWhiteCatSettleRecordItemDefine
	{
		public const int TxtTitle = 0;

		public const int TxtContent = 1;

		public const int NewRecordItem = 2;
	}

	public IDreamLinkRecordData? Data;

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnBeforeShow()
	{
		if (Data != null)
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(0), Data.Title);
			GetText(1).SetText(Data.Score, true);
			GetItem(2).SetUIActive(Data.IsNew);
		}
	}
}
