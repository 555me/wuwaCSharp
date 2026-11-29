using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class PayShopAccumulateItem : UiPanelBase
{
	private class EComponentDefine
	{
		public const int TxtNum = 0;

		public const int TexNumIcon = 1;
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
		span[num2] = (1, typeof(UUITexture));
		ComponentRegisterInfos = list;
	}

	public void RefreshCurrencyTex(int currencyId)
	{
		UUITexture texture = GetTexture(1);
		((UUIItem)texture).SetUIActive(false);
		SetItemIcon(GetTexture(1), currencyId, null, (bool _) =>
		{
			((UUIItem)texture).SetUIActive(true);
		});
	}

	public void RefreshTextById(string textId, IReadOnlyList<string> args)
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(0), textId, args);
	}
}
