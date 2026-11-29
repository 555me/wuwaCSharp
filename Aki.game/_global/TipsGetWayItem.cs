using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class TipsGetWayItem : GridProxyAbstract<IGetWayItemData>
{
	private static class EGetWayItemNode
	{
		public const int BtnLink = 0;

		public const int BtnLocked = 1;

		public const int TxtLink = 2;

		public const int TxtLocked = 3;
	}

	private IGetWayItemData? Data;

	private Action? ButtonFunction;

	private UUIButtonComponent BtnLink => GetButton(0);

	private UUIButtonComponent BtnLocked => GetButton(1);

	private UUIText TxtLink => GetText(2);

	private UUIText TxtLocked => GetText(3);

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnButtonClicked));
		num++;
		span2[num] = (1, new Action(OnButtonClicked));
		BtnBindInfo = list2;
	}

	protected override void OnBeforeDestroy()
	{
		Data = null;
		ButtonFunction = null;
	}

	public override void Refresh(IGetWayItemData data, bool isSelected, int gridIndex)
	{
		Data = data;
		ButtonFunction = Data.Function;
		switch (Data.Type)
		{
		case EGetWayItemType.CanJump:
			((ULGUIBehaviour)BtnLink).GetRootComponent().SetUIActive(true);
			((ULGUIBehaviour)BtnLocked).GetRootComponent().SetUIActive(false);
			TxtLink.ShowTextNew(Data.Text);
			break;
		case EGetWayItemType.Locked:
			((ULGUIBehaviour)BtnLink).GetRootComponent().SetUIActive(false);
			((ULGUIBehaviour)BtnLocked).GetRootComponent().SetUIActive(true);
			TxtLocked.ShowTextNew(Data.Text);
			break;
		}
	}

	private void OnButtonClicked()
	{
		ButtonFunction?.Invoke();
	}
}
