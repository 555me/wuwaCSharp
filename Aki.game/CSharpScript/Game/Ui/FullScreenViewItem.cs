using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnrealEngine;

namespace CSharpScript.Game.Ui;

public class FullScreenViewItem : CommonPopViewBase, ICommonPopView
{
	private class EComponents
	{
		public const int CaptionItem = 0;

		public const int ContentItem = 1;
	}

	private PopupCaptionItem PopupCaptionItem;

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		PopupCaptionItem = new PopupCaptionItem(GetItem(0));
		PopupCaptionItem.SetCloseCallBack(TryHideSelf);
	}

	public override UUIItem GetAttachParent()
	{
		return GetItem(1);
	}

	public void SetCaptionTitleIconVisible(bool bVisible)
	{
		PopupCaptionItem.SetTitleIconVisible(bVisible);
	}

	public void SetCaptionTitleVisible(bool bVisible)
	{
		PopupCaptionItem.SetTitleTextActive(bVisible);
	}

	public override void OnSetTitleByTextIdAndArg(string textId, params object[] args)
	{
		PopupCaptionItem.SetTitleByTextIdAndArg(textId, args);
	}

	public override void OnSetCloseBtnInteractive(bool state)
	{
	}

	public override void OnSetHelpButtonActive(bool state)
	{
	}

	public override void OnSetBackBtnShowState(bool state)
	{
	}

	public override void OnRefreshCost(CommonCurrencyItem[] commonCurrencyItemList)
	{
	}
}
