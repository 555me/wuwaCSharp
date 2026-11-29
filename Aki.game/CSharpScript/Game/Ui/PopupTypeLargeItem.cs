using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnrealEngine;

namespace CSharpScript.Game.Ui;

public class PopupTypeLargeItem : CommonPopViewBase, ICommonPopView
{
	private class EComponents
	{
		public const int Mask = 0;

		public const int Content = 1;

		public const int CostContent = 2;

		public const int CaptionItem = 3;
	}

	private PopupCaptionItem PopupCaptionItem;

	public override UUIItem GetAttachParent()
	{
		return GetItem(1);
	}

	public override UUIItem GetCostParent()
	{
		return GetItem(2);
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
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnClickCloseBtn));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		PopupCaptionItem = new PopupCaptionItem(GetItem(3));
		PopupCaptionItem.SetCloseCallBack(TryHideSelf);
	}

	public override void OnSetHelpButtonActive(bool state)
	{
		PopupCaptionItem.SetHelpBtnActive(state);
	}

	public override void OnSetTitleByTextIdAndArg(string textId, params object[] args)
	{
		PopupCaptionItem.SetTitleByTextIdAndArg(textId, args);
	}

	public override void OnSetBackBtnShowState(bool state)
	{
		PopupCaptionItem.SetCloseBtnActive(state);
	}

	public override void OnSetCloseBtnInteractive(bool state)
	{
	}

	public override void OnRefreshCost(CommonCurrencyItem[] commonCurrencyItemList)
	{
		for (int i = 0; i < commonCurrencyItemList.Length; i++)
		{
			commonCurrencyItemList[i].GetRootItem().SetUIParent(GetItem(2), false);
		}
	}
}
