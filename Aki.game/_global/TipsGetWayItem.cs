using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class TipsGetWayItem : UiPanelBase
{
	private class EGetWayItemNode
	{
		public const int BtnLink = 0;

		public const int BtnLocked = 1;

		public const int TxtLink = 2;

		public const int TxtLocked = 3;
	}

	private IGetWayItemData? Data;

	private Action? ButtonFunction;

	public TipsGetWayItem(UUIItem uiItem, IGetWayItemData data)
	{
		Data = data;
		CreateThenShowByActor(((UActorComponent)uiItem).GetOwner());
	}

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

	protected override void OnStart()
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		ButtonFunction = Data.Function;
		switch (Data.Type)
		{
		case EGetWayItemType.CanJump:
			((ULGUIBehaviour)GetButton(0)).RootUIComp.Get().SetUIActive(true);
			((ULGUIBehaviour)GetButton(1)).RootUIComp.Get().SetUIActive(false);
			GetText(2).ShowTextNew(Data.Text);
			break;
		case EGetWayItemType.Locked:
			((ULGUIBehaviour)GetButton(0)).RootUIComp.Get().SetUIActive(false);
			((ULGUIBehaviour)GetButton(1)).RootUIComp.Get().SetUIActive(true);
			GetText(3).ShowTextNew(Data.Text);
			break;
		}
	}

	protected override void OnBeforeDestroy()
	{
		Data = null;
		ButtonFunction = null;
	}

	private void OnButtonClicked()
	{
		if (ButtonFunction != null)
		{
			ButtonFunction();
		}
	}
}
