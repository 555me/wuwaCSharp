using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class BattleUiDescInfoItem : GridProxyAbstract<IBattleUiHoverTipsDescInfoC>
{
	private enum EDescChildType
	{
		TxtTitle,
		TxtDesc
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

	public override void Refresh(IBattleUiHoverTipsDescInfoC data, bool isSelected, int gridIndex)
	{
		UUIText text = GetText(1);
		UUIText text2 = GetText(0);
		LguiUtil.Instance.SetLocalTextNew(text, data.DescKey);
		if (text2 != null)
		{
			((UUIItem)text2).SetUIActive(!string.IsNullOrEmpty(data.TitleKey));
		}
		if (!string.IsNullOrEmpty(data.TitleKey))
		{
			LguiUtil.Instance.SetLocalTextNew(text2, data.TitleKey);
		}
	}
}
