using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

internal class StrItem : GridProxyAbstract<WheelTowerStrItemData>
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

	public override void Refresh(WheelTowerStrItemData data, bool isSelected, int gridIndex)
	{
		string item = ConfigMultiTextLang.GetLocalTextNew(data.RoleName, (string)null) ?? string.Empty;
		LguiUtil.Instance.SetLocalTextNew(GetText(0), "WheelBattleRoleInfo_StrTips", new _003C_003Ez__ReadOnlySingleElementList<object>(item));
		UUIText? text = GetText(1);
		if (text != null)
		{
			text.SetText(string.Join("\n", data.DescList), true);
		}
	}
}
