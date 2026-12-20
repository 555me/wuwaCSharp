using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnrealEngine;

internal sealed class DiceGameRuleTitlePanel : SyncGridProxyAbstract<DiceGameRuleTitle>
{
	private enum EComponents
	{
		TitleText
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

	public override void Refresh(DiceGameRuleTitle data)
	{
		UUIText text = GetText(0);
		if (!string.IsNullOrEmpty(data.TextKey))
		{
			LguiUtil.Instance.SetLocalTextNew(text, data.TextKey);
		}
		else if (data.DiceCount.HasValue && text != null)
		{
			text.SetText(data.DiceCount.Value.ToString(), true);
		}
	}
}
