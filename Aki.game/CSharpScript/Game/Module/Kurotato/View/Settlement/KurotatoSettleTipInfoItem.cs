using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Kurotato.View.Settlement;

public class KurotatoSettleTipInfoItem : UiPanelBase
{
	private class EComps
	{
		public const int TextTips = 0;

		public const int TextValue = 1;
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

	public void Refresh(string tipsText, string valueText)
	{
		GetText(0).ShowTextNew(tipsText);
		GetText(1).SetText(valueText, true);
	}
}
