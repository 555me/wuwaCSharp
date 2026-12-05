using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl;

internal class DangoBrawlBackpackShopRateItem : UiPanelBase
{
	private enum EComponents
	{
		TxtName,
		TxtRate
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

	public void Refresh(float rate, string title)
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(0), title);
		LguiUtil.Instance.SetLocalTextNew(GetText(1), "DangoBrawlBattleUIText_051", new _003C_003Ez__ReadOnlySingleElementList<object>(rate.ToString()));
	}
}
