using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl;

internal class DangoBrawlCombineViewBtnItem : UiPanelBase
{
	private enum EBtnComponents
	{
		BtnItem,
		PnlNormal,
		PnlLock,
		TxtBtnName
	}

	public Action? OnClickOperationCombine;

	protected override void OnRegisterComponent()
	{
		int num = 4;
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
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnClickCombine));
		BtnBindInfo = list2;
	}

	public void SetLock(bool isLock)
	{
		UUIItem? item = GetItem(2);
		if (item != null)
		{
			item.SetUIActive(isLock);
		}
		UUIItem? item2 = GetItem(1);
		if (item2 != null)
		{
			item2.SetUIActive(!isLock);
		}
	}

	private void OnClickCombine()
	{
		OnClickOperationCombine?.Invoke();
	}
}
