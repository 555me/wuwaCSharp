using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnrealEngine;

namespace CSharpScript.Game.Ui;

public class PopupTypeRightItem : CommonPopViewBase, ICommonPopView
{
	private class EComponents
	{
		public const int BackBtn = 0;

		public const int Content = 1;

		public const int TexturePatternB = 2;

		public const int TextureWitheBgTop = 3;

		public const int TextureMoraleBgTop = 4;
	}

	public override UUIItem GetAttachParent()
	{
		return GetItem(1);
	}

	public override UUIItem GetCostParent()
	{
		return null;
	}

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (2, typeof(UUITexture));
		num2++;
		span[num2] = (3, typeof(UUITexture));
		num2++;
		span[num2] = (4, typeof(UUITexture));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnClickCloseBtn));
		BtnBindInfo = list2;
	}

	public override void OnSetBackBtnShowState(bool state)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		UUIItem val = ((ULGUIBehaviour)GetButton(0)).RootUIComp.Get();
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
	}

	public override void OnRefreshCost(CommonCurrencyItem[] commonCurrencyItemList)
	{
	}

	public void ShowMoraleBg(bool show)
	{
		SetMoraleBgActive(show);
		SetWhiteBgActive(!show);
	}

	private void SetMoraleBgActive(bool active)
	{
		UUITexture? texture = GetTexture(4);
		if (texture != null)
		{
			((UUIItem)texture).SetUIActive(active);
		}
	}

	private void SetWhiteBgActive(bool active)
	{
		UUITexture? texture = GetTexture(3);
		if (texture != null)
		{
			((UUIItem)texture).SetUIActive(active);
		}
	}
}
