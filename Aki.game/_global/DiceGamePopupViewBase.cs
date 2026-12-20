using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

public abstract class DiceGamePopupViewBase : UiViewBase
{
	private enum EComponents
	{
		BlankCloseButton,
		ContentItem,
		CloseButton,
		UnusedTitleLayout,
		UnusedTitleText
	}

	protected virtual bool CloseOnBlank => true;

	protected DiceGamePopupViewBase(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected UUIItem? GetContentRoot()
	{
		return GetRootItem();
	}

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
		span[num2] = (2, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (3, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (4, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, (Action)(() =>
		{
			if (CloseOnBlank)
			{
				CloseMe();
			}
		}));
		num++;
		span2[num] = (2, (Action)(() =>
		{
			CloseMe();
		}));
		BtnBindInfo = list2;
	}

	protected override void OnBeforeShow()
	{
		base.OnBeforeShow();
		HideDialogDecoration();
	}

	protected override void OnAfterShow()
	{
		HideDialogDecoration();
	}

	private void HideDialogDecoration()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		UUIItem? item = GetItem(1);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		UUIButtonComponent? button = GetButton(2);
		if (button != null)
		{
			UUIItem val = ((ULGUIBehaviour)button).RootUIComp.Get();
			if (val != null)
			{
				val.SetUIActive(!CloseOnBlank);
			}
		}
		UUIHorizontalLayout? horizontalLayout = GetHorizontalLayout(3);
		if (horizontalLayout != null)
		{
			UUIItem val2 = ((ULGUIBehaviour)horizontalLayout).RootUIComp.Get();
			if (val2 != null)
			{
				val2.SetUIActive(false);
			}
		}
		UUIText? text = GetText(4);
		if (text != null)
		{
			((UUIItem)text).SetUIActive(false);
		}
		UUIItem? rootItem = GetRootItem();
		if (rootItem != null)
		{
			UUIItem attachUIChild = rootItem.GetAttachUIChild(1);
			if (attachUIChild != null)
			{
				UUIItem attachUIChild2 = attachUIChild.GetAttachUIChild(0);
				if (attachUIChild2 != null)
				{
					attachUIChild2.SetUIActive(false);
				}
			}
		}
		UUIItem? rootItem2 = GetRootItem();
		if (rootItem2 == null)
		{
			return;
		}
		UUIItem attachUIChild3 = rootItem2.GetAttachUIChild(0);
		if (attachUIChild3 != null)
		{
			UUIItem attachUIChild4 = attachUIChild3.GetAttachUIChild(0);
			if (attachUIChild4 != null)
			{
				attachUIChild4.SetUIActive(false);
			}
		}
	}
}
