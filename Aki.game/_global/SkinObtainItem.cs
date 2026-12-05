using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Skin.Skip;
using CSharpScript.Game.Module.SkipInterface;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class SkinObtainItem : GridProxyAbstract<ISkinSkipData>
{
	private enum EComponentDefine
	{
		Button,
		UnlockItem,
		LockItem,
		Name,
		LockName
	}

	private ISkinSkipData Data;

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnClick));
		BtnBindInfo = list2;
	}

	private void OnClick()
	{
		if (Data.Type == ESkinSkipType.CanJump)
		{
			SkipTaskManager.RunByConfigId(Data.Id, Data.ConfigId);
		}
	}

	public override void Refresh(ISkinSkipData data, bool isSelected, int gridIndex)
	{
		Data = data;
		bool flag = Data.Type == ESkinSkipType.CanJump;
		UUIButtonComponent? button = GetButton(0);
		if (button != null)
		{
			((UUISelectableComponent)button).SetSelfInteractive(flag);
		}
		UUIItem? item = GetItem(1);
		if (item != null)
		{
			item.SetUIActive(flag);
		}
		UUIItem? item2 = GetItem(2);
		if (item2 != null)
		{
			item2.SetUIActive(!flag);
		}
		LguiUtil.Instance.SetLocalTextNew(GetText(3), Data.Text);
		LguiUtil.Instance.SetLocalTextNew(GetText(4), Data.Text);
	}
}
