using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnrealEngine;

namespace CSharpScript.Game.Ui;

public class PopupTypeMiddleItem : CommonPopViewBase, ICommonPopView
{
	private class EComponents
	{
		public const int Mask = 0;

		public const int Content = 1;

		public const int BackBtn = 2;

		public const int CostContent = 3;

		public const int TxtTitle = 4;
	}

	public override UUIItem GetAttachParent()
	{
		return GetItem(1);
	}

	public override UUIItem GetCostParent()
	{
		return GetItem(3);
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
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnClickMaskButton));
		num++;
		span2[num] = (2, new Action(OnClickCloseBtn));
		BtnBindInfo = list2;
	}

	public override void OnSetBackBtnShowState(bool state)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		UUIItem val = ((ULGUIBehaviour)GetButton(2)).RootUIComp.Get();
		if (val != null)
		{
			val.SetUIActive(state);
		}
	}

	public override void OnSetCloseBtnInteractive(bool state)
	{
	}

	public override void OnSetHelpButtonActive(bool state)
	{
	}

	public override void OnSetTitleByTextIdAndArg(string textId, params object[] args)
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(4), textId, args);
	}

	public override void OnRefreshCost(CommonCurrencyItem[] commonCurrencyItemList)
	{
		for (int i = 0; i < commonCurrencyItemList.Length; i++)
		{
			commonCurrencyItemList[i].GetRootItem().SetUIParent(GetItem(3), false);
		}
	}
}
