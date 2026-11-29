using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.InstanceDungeon.InstanceDungeonSubComponent;

public class InstanceDungeonLockItem : UiPanelBase
{
	private enum EChildType
	{
		TextLock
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

	public void RefreshItem(TableTextArgNew args)
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(0), args.TextKey, args.Params);
	}

	public void SetLockText(string lockText)
	{
		GetText(0).SetText(lockText, true);
	}
}
